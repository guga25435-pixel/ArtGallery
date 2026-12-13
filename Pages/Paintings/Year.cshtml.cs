using ArtGallery.Models;
using ArtGallery.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArtGallery.Pages.Paintings;

public class YearModel : PageModel
{
    private readonly IPaintingService _paintings;
    public YearModel(IPaintingService paintings) => _paintings = paintings;

    public int Year { get; private set; }
    public List<Painting> Paintings { get; private set; } = new();

    public async Task OnGetAsync(int year)
    {
        Year = year;
        Paintings = await _paintings.GetByYearAsync(year);
    }
}
