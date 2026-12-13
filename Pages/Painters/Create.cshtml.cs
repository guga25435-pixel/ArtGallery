using ArtGallery.Models;
using ArtGallery.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArtGallery.Pages.Painters;

public class CreateModel : PageModel
{
    private readonly IPainterService _painters;
    public CreateModel(IPainterService painters) => _painters = painters;

    [BindProperty]
    public Painter Painter { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (ModelState.IsValid && await _painters.NameExistsAsync(Painter.Name))
            ModelState.AddModelError("Painter.Name", "Художник з таким ім'ям уже є в каталозі.");
        if (!ModelState.IsValid) return Page();

        var painter = new Painter
        {
            Name = Painter.Name, Country = Painter.Country,
            BirthYear = Painter.BirthYear, DeathYear = Painter.DeathYear,
            Movement = Painter.Movement, Biography = Painter.Biography
        };
        await _painters.CreateAsync(painter);
        TempData["Message"] = $"Художника «{painter.Name}» додано.";
        return RedirectToPage("Details", new { id = painter.Id });
    }
}
