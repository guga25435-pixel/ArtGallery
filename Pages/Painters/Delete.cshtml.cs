using ArtGallery.Models;
using ArtGallery.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArtGallery.Pages.Painters;

public class DeleteModel : PageModel
{
    private readonly IPainterService _painters;
    public DeleteModel(IPainterService painters) => _painters = painters;

    public Painter Painter { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var painter = await _painters.GetByIdAsync(id, withPaintings: true);
        if (painter == null) return NotFound();
        Painter = painter;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        switch (await _painters.DeleteAsync(id))
        {
            case DeletePainterResult.Ok:
                TempData["Message"] = "Художника видалено.";
                return RedirectToPage("Index");
            case DeletePainterResult.HasPaintings:
                TempData["Error"] = "Неможливо видалити художника, який має картини в галереї.";
                return RedirectToPage(new { id });
            default:
                return NotFound();
        }
    }
}
