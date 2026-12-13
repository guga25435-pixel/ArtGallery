using ArtGallery.Models;
using ArtGallery.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArtGallery.Pages.Painters;

public class DetailsModel : PageModel
{
    private readonly IPainterService _painters;
    public DetailsModel(IPainterService painters) => _painters = painters;

    public Painter Painter { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var painter = await _painters.GetByIdAsync(id, withPaintings: true);   // Include(d => d.Paintings)
        if (painter == null) return NotFound();
        Painter = painter;
        return Page();
    }
}
