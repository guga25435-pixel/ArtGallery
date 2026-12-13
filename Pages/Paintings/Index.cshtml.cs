using System.Text;
using ArtGallery.Models;
using ArtGallery.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ArtGallery.Pages.Paintings;

public class IndexModel : PageModel
{
    private readonly IPaintingService _paintings;
    private readonly IPainterService _painters;

    public IndexModel(IPaintingService paintings, IPainterService painters)
    {
        _paintings = paintings;
        _painters = painters;
    }

    // Параметри рядка запиту: ?search=...&painterId=...&technique=...&maxPrice=...&rareOnly=true&sort=...&pageIndex=...
    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    [BindProperty(SupportsGet = true)] public int? PainterId { get; set; }
    [BindProperty(SupportsGet = true)] public string? Technique { get; set; }
    [BindProperty(SupportsGet = true)] public decimal? MaxPrice { get; set; }
    [BindProperty(SupportsGet = true)] public bool RareOnly { get; set; }
    [BindProperty(SupportsGet = true)] public string? Sort { get; set; }
    [BindProperty(SupportsGet = true)] public int PageIndex { get; set; } = 1;
    [BindProperty(SupportsGet = true)] public string? View { get; set; }

    public PaginatedList<Painting> Paintings { get; private set; } = new(new(), 0, 1, 1);
    public SelectList PainterOptions { get; private set; } = default!;

    public PaintingQuery Query => new()
    {
        Search = Search, PainterId = PainterId, Technique = Technique, MaxPrice = MaxPrice, RareOnly = RareOnly,
        Sort = Sort, PageIndex = PageIndex
    };

    // Наступний напрям сортування для заголовка стовпця
    public string SortFor(string column) => Sort == column ? column + "_desc" : column;
    public string SortIcon(string column) => Sort == column ? " ▲" : Sort == column + "_desc" ? " ▼" : "";

    public Dictionary<string, string> Route(string? sort = null, int? page = null)
    {
        var d = Query.ToRouteData(sort, page);
        if (View == "cards") d["view"] = "cards";
        return d;
    }

    public async Task OnGetAsync()
    {
        Paintings = await _paintings.GetPageAsync(Query);
        PainterOptions = new SelectList(await _painters.GetLookupAsync(), "Id", "Name", PainterId);
    }

    // Експорт поточної вибірки (з урахуванням пошуку і фільтрів) у CSV: /Paintings?handler=Export
    public async Task<IActionResult> OnGetExportAsync()
    {
        var list = await _paintings.GetFilteredAsync(Query);
        var sb = new StringBuilder();
        sb.AppendLine("Id;Назва;Художник;Рік;Техніка;Ціна, грн;Розмір;Раритет;Стан");
        foreach (var p in list)
            sb.AppendLine(string.Join(";", p.Id, Csv(p.Title), Csv(p.PainterName), p.Year, Csv(p.Technique),
                p.Price.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture),
                Csv(p.Size), p.IsRare ? "так" : "ні", p.StatusText));
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv", "paintings.csv");               // UTF-8 з BOM, розділювач «;»
    }

    // Екранування поля CSV: лапки навколо значень з «;», лапками або переведенням рядка
    private static string Csv(string? value)
    {
        value ??= "";
        if (value.Length > 0 && "=+-@".Contains(value[0])) value = "'" + value; // захист від CSV-ін'єкцій
        return value.IndexOfAny(new[] { ';', '"', '\n', '\r' }) >= 0
            ? "\"" + value.Replace("\"", "\"\"") + "\""
            : value;
    }
}
