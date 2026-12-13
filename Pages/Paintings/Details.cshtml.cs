using System.ComponentModel.DataAnnotations;
using ArtGallery.Data;
using ArtGallery.Models;
using ArtGallery.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArtGallery.Pages.Paintings;

public class DetailsModel : PageModel
{
    private readonly IPaintingService _paintings;
    private readonly IPurchaseRequestService _requests;

    public DetailsModel(IPaintingService paintings, IPurchaseRequestService requests)
    {
        _paintings = paintings;
        _requests = requests;
    }

    public Painting Painting { get; private set; } = default!;
    public bool AlreadyRequested { get; private set; }
    public List<PurchaseRequest> Requests { get; private set; } = new();

    // Поля форми заявки (прив'язуються лише для POST)
    [BindProperty]
    [Display(Name = "Телефон")]
    [Required(ErrorMessage = "Вкажіть контактний телефон.")]
    [RegularExpression(@"^\+?[0-9\s\-()]{10,18}$", ErrorMessage = "Телефон у форматі +380 67 123 45 67.")]
    public string Phone { get; set; } = "";

    [BindProperty]
    [Display(Name = "Коментар")]
    [StringLength(500, ErrorMessage = "Коментар – не більше {1} символів.")]
    public string? Comment { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        if (!await LoadAsync(id)) return NotFound();               // /Paintings/Details/999 -> 404
        return Page();
    }

    // Іменований обробник варіанта (лише Admin): POST /Paintings/Details/5?handler=Reserve
    // (атрибути [Authorize] на обробниках Razor Pages не діють, тому роль перевіряється в коді)
    public async Task<IActionResult> OnPostReserveAsync(int id, bool reserve = true)
    {
        if (!User.IsInRole(IdentitySeeder.AdminRole)) return Forbid();
        switch (await _paintings.ReserveAsync(id, reserve))
        {
            case ReserveResult.NotFound: return NotFound();
            case ReserveResult.Ok:
                TempData["Message"] = reserve ? "Картину позначено як «Зарезервовано»." : "Резерв знято.";
                break;
            case ReserveResult.AlreadyReserved: TempData["Error"] = "Картина вже зарезервована."; break;
            case ReserveResult.NotReserved: TempData["Error"] = "Картина не зарезервована."; break;
            case ReserveResult.Sold: TempData["Error"] = "Картину вже продано – резерв неможливий."; break;
        }
        return RedirectToPage(new { id });                         // Post-Redirect-Get
    }

    // Подання заявки на придбання (будь-який автентифікований користувач)
    public async Task<IActionResult> OnPostRequestAsync(int id)
    {
        if (User.Identity?.IsAuthenticated != true)
            return Challenge();                                    // -> /Account/Login
        if (!ModelState.IsValid)
        {
            if (!await LoadAsync(id)) return NotFound();
            return Page();
        }
        var result = await _requests.SubmitAsync(id, User.GetUserId()!, User.Identity!.Name ?? "", Phone, Comment);
        switch (result)
        {
            case SubmitResult.PaintingNotFound: return NotFound();
            case SubmitResult.Ok:
                TempData["Message"] = "Заявку подано. Адміністратор галереї зв'яжеться з вами.";
                break;
            case SubmitResult.Duplicate:
                TempData["Error"] = "Ви вже подавали заявку на цю картину. Повторна заявка заборонена.";
                break;
            case SubmitResult.NotAvailable:
                TempData["Error"] = "Картину вже продано.";
                break;
            case SubmitResult.TooMany:
                TempData["Error"] = "Забагато заявок на розгляді. Дочекайтеся відповіді на попередні.";
                break;
        }
        return RedirectToPage(new { id });
    }

    private async Task<bool> LoadAsync(int id)
    {
        var painting = await _paintings.GetByIdAsync(id);
        if (painting == null) return false;
        Painting = painting;
        var userId = User.GetUserId();
        if (userId != null) AlreadyRequested = await _requests.HasRequestAsync(id, userId);
        if (User.IsInRole(IdentitySeeder.AdminRole)) Requests = await _requests.GetForPaintingAsync(id);
        return true;
    }
}
