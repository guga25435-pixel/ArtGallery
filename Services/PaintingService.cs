using ArtGallery.Data;
using ArtGallery.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ArtGallery.Services;

public class PaintingService : IPaintingService
{
    private readonly AppDbContext _db;
    private readonly GalleryOptions _options;
    private readonly ILogger<PaintingService> _logger;

    public PaintingService(AppDbContext db, IOptions<GalleryOptions> options, ILogger<PaintingService> logger)
    {
        _db = db;
        _options = options.Value;
        _logger = logger;
    }

    // Пошук + фільтри + сортування формують один IQueryable; SQL виконується лише під час матеріалізації
    private IQueryable<Painting> BuildQuery(PaintingQuery q)
    {
        IQueryable<Painting> paintings = _db.Paintings
            .AsNoTracking()                       // лише читання – без відстеження змін
            .Include(p => p.Painter);             // жадібне завантаження художника (JOIN)

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim().ToLower();    // пошук без урахування регістру
            paintings = paintings.Where(p => p.Title.ToLower().Contains(s)
                                          || p.Painter!.Name.ToLower().Contains(s)
                                          || p.Technique.ToLower().Contains(s));
        }
        if (q.PainterId is > 0)
            paintings = paintings.Where(p => p.PainterId == q.PainterId);
        if (!string.IsNullOrWhiteSpace(q.Technique))
            paintings = paintings.Where(p => p.Technique == q.Technique);
        if (q.MaxPrice is > 0)
            paintings = paintings.Where(p => p.Price <= q.MaxPrice);
        if (q.RareOnly)
            paintings = paintings.Where(p => p.Year < Painting.RareBeforeYear);

        return q.Sort switch
        {
            "title_desc" => paintings.OrderByDescending(p => p.Title),
            "painter" => paintings.OrderBy(p => p.Painter!.Name).ThenBy(p => p.Title),
            "painter_desc" => paintings.OrderByDescending(p => p.Painter!.Name).ThenBy(p => p.Title),
            "year" => paintings.OrderBy(p => p.Year).ThenBy(p => p.Title),
            "year_desc" => paintings.OrderByDescending(p => p.Year).ThenBy(p => p.Title),
            "price" => paintings.OrderBy(p => p.Price).ThenBy(p => p.Title),
            "price_desc" => paintings.OrderByDescending(p => p.Price).ThenBy(p => p.Title),
            _ => paintings.OrderBy(p => p.Title)
        };
    }

    public Task<PaginatedList<Painting>> GetPageAsync(PaintingQuery query) =>
        PaginatedList<Painting>.CreateAsync(BuildQuery(query), query.PageIndex, _options.PageSize);

    public Task<List<Painting>> GetFilteredAsync(PaintingQuery query) => BuildQuery(query).ToListAsync();

    public Task<Painting?> GetByIdAsync(int id, bool withPainter = true)
    {
        IQueryable<Painting> q = _db.Paintings.AsNoTracking();
        if (withPainter) q = q.Include(p => p.Painter);
        return q.FirstOrDefaultAsync(p => p.Id == id);
    }

    public Task<List<Painting>> GetByYearAsync(int year) =>
        _db.Paintings.AsNoTracking().Include(p => p.Painter)
            .Where(p => p.Year == year).OrderBy(p => p.Painter!.Name).ThenBy(p => p.Title).ToListAsync();

    public Task<List<Painting>> GetRareAsync(int count) =>
        _db.Paintings.AsNoTracking().Include(p => p.Painter)
            .Where(p => p.Year < Painting.RareBeforeYear && !p.IsSold)   // правило «Раритет»
            .OrderBy(p => p.Year)
            .Take(count).ToListAsync();

    public async Task<GalleryStats> GetStatsAsync()
    {
        int paintings = await _db.Paintings.CountAsync();
        int painters = await _db.Painters.CountAsync();
        decimal avg = paintings == 0 ? 0 : await _db.Paintings.AverageAsync(p => p.Price);
        int rare = await _db.Paintings.CountAsync(p => p.Year < Painting.RareBeforeYear);
        int pending = await _db.PurchaseRequests.CountAsync(r => r.Status == RequestStatus.Pending);
        return new GalleryStats(paintings, painters, avg, rare, pending);
    }

    public Task<bool> TitleExistsAsync(int painterId, string title, int exceptId = 0)
    {
        var t = title.Trim().ToLower();
        return _db.Paintings.AnyAsync(p => p.Id != exceptId && p.PainterId == painterId && p.Title.ToLower() == t);
    }

    public async Task<SaveResult> CreateAsync(Painting painting)
    {
        painting.Title = painting.Title.Trim();
        _db.Paintings.Add(painting);
        try
        {
            await _db.SaveChangesAsync();                              // INSERT
        }
        catch (DbUpdateException ex)                                   // спрацював унікальний індекс (художник, назва)
        {
            _logger.LogWarning(ex, "Не вдалося додати картину «{Title}»: дублікат", painting.Title);
            _db.Entry(painting).State = EntityState.Detached;
            return SaveResult.Duplicate;
        }
        _logger.LogInformation("Додано картину {Id} «{Title}»", painting.Id, painting.Title);
        return SaveResult.Ok;
    }

    public async Task<SaveResult> UpdateAsync(Painting painting, byte[]? originalRowVersion)
    {
        var entity = await _db.Paintings.FindAsync(painting.Id);
        if (entity == null) return SaveResult.NotFound;

        // Оригінальне значення RowVersion з форми: EF Core додасть його в умову WHERE
        _db.Entry(entity).Property(e => e.RowVersion).OriginalValue = originalRowVersion;

        // Копіюємо лише дозволені поля (захист від overposting)
        entity.Title = painting.Title.Trim();
        entity.PainterId = painting.PainterId;
        entity.Year = painting.Year;
        entity.Technique = painting.Technique;
        entity.Price = painting.Price;
        entity.Size = painting.Size;
        entity.Description = painting.Description;
        entity.IsReserved = painting.IsReserved;
        entity.IsSold = painting.IsSold;
        try
        {
            await _db.SaveChangesAsync();                              // UPDATE ... WHERE Id AND RowVersion
            _logger.LogInformation("Оновлено картину {Id} «{Title}»", entity.Id, entity.Title);
            return SaveResult.Ok;
        }
        catch (DbUpdateConcurrencyException)
        {
            _logger.LogWarning("Конфлікт паралельних змін під час редагування картини {Id}", painting.Id);
            return await _db.Paintings.AnyAsync(p => p.Id == painting.Id) ? SaveResult.Concurrency : SaveResult.NotFound;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogWarning(ex, "Не вдалося оновити картину {Id}: дублікат", painting.Id);
            return SaveResult.Duplicate;
        }
    }

    public async Task<SaveResult> DeleteAsync(int id, byte[]? originalRowVersion)
    {
        var entity = await _db.Paintings.FindAsync(id);
        if (entity == null) return SaveResult.NotFound;
        if (originalRowVersion != null)
            _db.Entry(entity).Property(e => e.RowVersion).OriginalValue = originalRowVersion;
        _db.Paintings.Remove(entity);
        try
        {
            await _db.SaveChangesAsync();                              // DELETE (заявки – каскадно)
            _logger.LogInformation("Видалено картину {Id} «{Title}»", id, entity.Title);
            return SaveResult.Ok;
        }
        catch (DbUpdateConcurrencyException)
        {
            _logger.LogWarning("Конфлікт паралельних змін під час видалення картини {Id}", id);
            return SaveResult.Concurrency;
        }
    }

    // Обробник варіанта OnPostReserve: позначити картину «Зарезервовано» (або зняти резерв)
    public async Task<ReserveResult> ReserveAsync(int id, bool reserve)
    {
        var entity = await _db.Paintings.FindAsync(id);
        if (entity == null) return ReserveResult.NotFound;
        if (entity.IsSold) return ReserveResult.Sold;
        if (reserve && entity.IsReserved) return ReserveResult.AlreadyReserved;
        if (!reserve && !entity.IsReserved) return ReserveResult.NotReserved;
        entity.IsReserved = reserve;
        await _db.SaveChangesAsync();
        _logger.LogInformation("Картина {Id} «{Title}»: резерв = {Reserved}", id, entity.Title, reserve);
        return ReserveResult.Ok;
    }
}
