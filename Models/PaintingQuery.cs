namespace ArtGallery.Models;

// Параметри пошуку, фільтрації, сортування і пагінації списку картин
public class PaintingQuery
{
    public string? Search { get; set; }
    public int? PainterId { get; set; }
    public string? Technique { get; set; }
    public decimal? MaxPrice { get; set; }
    public bool RareOnly { get; set; }
    public string? Sort { get; set; }
    public int PageIndex { get; set; } = 1;

    // Параметри для тег-хелпера asp-all-route-data: зберігають стан під час переходів
    public Dictionary<string, string> ToRouteData(string? sort = null, int? page = null)
    {
        var d = new Dictionary<string, string>();
        if (!string.IsNullOrWhiteSpace(Search)) d["search"] = Search;
        if (PainterId is > 0) d["painterId"] = PainterId.Value.ToString();
        if (!string.IsNullOrWhiteSpace(Technique)) d["technique"] = Technique;
        if (MaxPrice is > 0) d["maxPrice"] = MaxPrice.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        if (RareOnly) d["rareOnly"] = "true";
        var s = sort ?? Sort;
        if (!string.IsNullOrWhiteSpace(s)) d["sort"] = s;
        if (page is > 1) d["pageIndex"] = page.Value.ToString();
        return d;
    }
}
