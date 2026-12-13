using ArtGallery.Models;
using ArtGallery.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ArtGallery.Pages.Paintings;

public class CreateModel : PageModel
{
    internal const string DuplicateTitle = "У цього художника вже є картина з такою назвою.";
    private readonly IPaintingService _paintings;
    private readonly IPainterService _painters;

    public CreateModel(IPaintingService paintings, IPainterService painters)
    {
        _paintings = paintings;
        _painters = painters;
    }

    [BindProperty]
    public Painting Painting { get; set; } = new();

    public async Task OnGetAsync() => await LoadPaintersAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        // Додаткова перевірка унікальності назви в межах художника (повідомлення в asp-validation-summary)
        if (ModelState.IsValid && await _paintings.TitleExistsAsync(Painting.PainterId, Painting.Title))
            ModelState.AddModelError(string.Empty, DuplicateTitle);

        if (!ModelState.IsValid)
        {
            await LoadPaintersAsync();
            return Page();                                         // повторний показ форми з помилками
        }

        // Створюємо новий об'єкт лише з полів форми (Id, RowVersion і ознаки стану з форми не беруться)
        var painting = new Painting
        {
            Title = Painting.Title, PainterId = Painting.PainterId, Year = Painting.Year,
            Technique = Painting.Technique, Price = Painting.Price, Size = Painting.Size,
            Description = Painting.Description
        };
        if (await _paintings.CreateAsync(painting) == SaveResult.Duplicate)
        {
            ModelState.AddModelError(string.Empty, DuplicateTitle);
            await LoadPaintersAsync();
            return Page();
        }
        TempData["Message"] = $"Картину «{painting.Title}» ({painting.Year}) додано.";
        return RedirectToPage("Details", new { id = painting.Id });   // Post-Redirect-Get
    }

    private async Task LoadPaintersAsync() =>
        ViewData["Painters"] = new SelectList(await _painters.GetLookupAsync(), "Id", "Name");
}
