using ArtGallery.Models;
using ArtGallery.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArtGallery.Pages.Painters;

// Сторінка з параметром маршруту {name}: /Painters/Info/Айвазовський
public class InfoModel : PageModel
{
    private readonly IPainterService _painters;
    public InfoModel(IPainterService painters) => _painters = painters;

    public string? Name { get; private set; }
    public Painter? Painter { get; private set; }

    public async Task OnGetAsync(string? name)
    {
        Name = name;
        if (!string.IsNullOrWhiteSpace(name))
            Painter = await _painters.FindByNameAsync(name);
    }
}
