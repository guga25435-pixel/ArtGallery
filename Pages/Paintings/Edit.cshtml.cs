using ArtGallery.Models;
using ArtGallery.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ArtGallery.Pages.Paintings;

public class EditModel : PageModel
{
    private readonly IPaintingService _paintings;
    private readonly IPainterService _painters;

    public EditModel(IPaintingService paintings, IPainterService painters)
    {
        _paintings = paintings;
        _painters = painters;
    }

    [BindProperty]
    public Painting Painting { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var painting = await _paintings.GetByIdAsync(id, withPainter: false);
        if (painting == null) return NotFound();
        Painting = painting;
        await LoadPaintersAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        Painting.Id = id;                                               // Id береться з маршруту, а не з форми
        if (ModelState.IsValid && await _paintings.TitleExistsAsync(Painting.PainterId, Painting.Title, exceptId: id))
            ModelState.AddModelError(string.Empty, CreateModel.DuplicateTitle);

        if (!ModelState.IsValid)
        {
            await LoadPaintersAsync();
            return Page();
        }

        switch (await _paintings.UpdateAsync(Painting, Painting.RowVersion))
        {
            case SaveResult.NotFound:
                return NotFound();
            case SaveResult.Duplicate:
                ModelState.AddModelError(string.Empty, CreateModel.DuplicateTitle);
                await LoadPaintersAsync();
                return Page();
            case SaveResult.Concurrency:
                // Показуємо актуальні дані з бази та нове значення RowVersion
                var current = await _paintings.GetByIdAsync(id, withPainter: false);
                ModelState.Clear();
                if (current != null) Painting = current;
                ModelState.AddModelError(string.Empty,
                    "Запис змінив інший користувач. Нижче показано актуальні дані – внесіть зміни повторно та збережіть.");
                await LoadPaintersAsync();
                return Page();
        }
        TempData["Message"] = $"Картину «{Painting.Title}» ({Painting.Year}) оновлено.";
        return RedirectToPage("Details", new { id });
    }

    private async Task LoadPaintersAsync() =>
        ViewData["Painters"] = new SelectList(await _painters.GetLookupAsync(), "Id", "Name");
}
