using ArtGallery.Models;
using ArtGallery.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArtGallery.Pages;

public class IndexModel : PageModel
{
    private readonly IPaintingService _paintings;
    public IndexModel(IPaintingService paintings) => _paintings = paintings;

    public GalleryStats Stats { get; private set; } = new(0, 0, 0, 0, 0);
    public List<Painting> Rare { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Stats = await _paintings.GetStatsAsync();
        Rare = await _paintings.GetRareAsync(3);
    }
}
