using ArtGallery.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArtGallery.Pages.Painters;

public class IndexModel : PageModel
{
    private readonly IPainterService _painters;
    public IndexModel(IPainterService painters) => _painters = painters;

    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    public List<PainterRow> Painters { get; private set; } = new();

    public async Task OnGetAsync() => Painters = await _painters.GetAllWithCountsAsync(Search);
}
