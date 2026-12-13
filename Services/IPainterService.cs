using ArtGallery.Models;

namespace ArtGallery.Services;

public interface IPainterService
{
    Task<List<PainterRow>> GetAllWithCountsAsync(string? search);
    Task<List<Painter>> GetLookupAsync();
    Task<Painter?> GetByIdAsync(int id, bool withPaintings = false);
    Task<Painter?> FindByNameAsync(string name);
    Task<bool> NameExistsAsync(string name, int exceptId = 0);
    Task CreateAsync(Painter painter);
    Task<SaveResult> UpdateAsync(Painter painter);
    Task<DeletePainterResult> DeleteAsync(int id);
}

// Рядок списку художників з агрегатами (проєкція Select)
public record PainterRow(int Id, string Name, string? Country, string LifeYears, string? Movement,
    int PaintingCount, int RareCount, decimal? MinPrice);

public enum DeletePainterResult { Ok, NotFound, HasPaintings }
