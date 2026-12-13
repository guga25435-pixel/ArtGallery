using ArtGallery.Models;
using ArtGallery.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArtGallery.Pages.Paintings;

public class DeleteModel : PageModel
{
    private readonly IPaintingService _paintings;
    public DeleteModel(IPaintingService paintings) => _paintings = paintings;

    public Painting Painting { get; private set; } = default!;

    [BindProperty]
    public byte[]? RowVersion { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var painting = await _paintings.GetByIdAsync(id);
        if (painting == null) return NotFound();
        Painting = painting;
        RowVersion = painting.RowVersion;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var result = await _paintings.DeleteAsync(id, RowVersion);
        switch (result)
        {
            case SaveResult.Ok:
                TempData["Message"] = "Картину видалено.";
                return RedirectToPage("Index");
            case SaveResult.Concurrency:
                TempData["Error"] = "Запис змінив інший користувач після відкриття сторінки. Перевірте дані й повторіть видалення.";
                return RedirectToPage(new { id });
            default:
                TempData["Error"] = "Запис не знайдено – можливо, його вже видалено.";
                return RedirectToPage("Index");
        }
    }
}
