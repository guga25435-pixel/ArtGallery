using ArtGallery.Models;

namespace ArtGallery.Services;

// Сервіс доступу до даних картин: сторінки працюють через інтерфейс, а не через DbContext
public interface IPaintingService
{
    Task<PaginatedList<Painting>> GetPageAsync(PaintingQuery query);
    Task<List<Painting>> GetFilteredAsync(PaintingQuery query);   // для експорту CSV
    Task<Painting?> GetByIdAsync(int id, bool withPainter = true);
    Task<List<Painting>> GetByYearAsync(int year);
    Task<List<Painting>> GetRareAsync(int count);
    Task<GalleryStats> GetStatsAsync();
    Task<bool> TitleExistsAsync(int painterId, string title, int exceptId = 0);
    Task<SaveResult> CreateAsync(Painting painting);
    Task<SaveResult> UpdateAsync(Painting painting, byte[]? originalRowVersion);
    Task<SaveResult> DeleteAsync(int id, byte[]? originalRowVersion);
    Task<ReserveResult> ReserveAsync(int id, bool reserve);
}

public record GalleryStats(int PaintingCount, int PainterCount, decimal AveragePrice, int RareCount, int PendingRequests);

public enum SaveResult { Ok, NotFound, Concurrency, Duplicate }

public enum ReserveResult { Ok, NotFound, AlreadyReserved, NotReserved, Sold }
