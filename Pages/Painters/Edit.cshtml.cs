using ArtGallery.Models;
using ArtGallery.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArtGallery.Pages.Painters;

public class EditModel : PageModel
{
    private readonly IPainterService _painters;
    public EditModel(IPainterService painters) => _painters = painters;

    [BindProperty]
    public Painter Painter { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var painter = await _painters.GetByIdAsync(id);
        if (painter == null) return NotFound();
        Painter = painter;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        Painter.Id = id;
        if (ModelState.IsValid && await _painters.NameExistsAsync(Painter.Name, exceptId: id))
            ModelState.AddModelError("Painter.Name", "Художник з таким ім'ям уже є в каталозі.");
        if (!ModelState.IsValid) return Page();

        if (await _painters.UpdateAsync(Painter) == SaveResult.NotFound) return NotFound();
        TempData["Message"] = $"Дані художника «{Painter.Name}» оновлено.";
        return RedirectToPage("Details", new { id });
    }
}
