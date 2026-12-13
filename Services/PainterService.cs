using ArtGallery.Data;
using ArtGallery.Models;
using Microsoft.EntityFrameworkCore;

namespace ArtGallery.Services;

public class PainterService : IPainterService
{
    private readonly AppDbContext _db;
    private readonly ILogger<PainterService> _logger;

    public PainterService(AppDbContext db, ILogger<PainterService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<List<PainterRow>> GetAllWithCountsAsync(string? search)
    {
        var q = _db.Painters.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            q = q.Where(p => p.Name.ToLower().Contains(s)
                          || (p.Country != null && p.Country.ToLower().Contains(s))
                          || (p.Movement != null && p.Movement.ToLower().Contains(s)));
        }
        // Проєкція: COUNT і MIN обчислюються сервером БД у підзапитах, картини не завантажуються
        var rows = await q.OrderBy(p => p.Name)
            .Select(p => new
            {
                p.Id, p.Name, p.Country, p.BirthYear, p.DeathYear, p.Movement,
                Count = p.Paintings.Count,
                Rare = p.Paintings.Count(x => x.Year < Painting.RareBeforeYear),
                Min = p.Paintings.Min(x => (decimal?)x.Price)
            })
            .ToListAsync();
        return rows.Select(r => new PainterRow(r.Id, r.Name, r.Country,
                new Painter { BirthYear = r.BirthYear, DeathYear = r.DeathYear }.LifeYears,
                r.Movement, r.Count, r.Rare, r.Min))
            .ToList();
    }

    public Task<List<Painter>> GetLookupAsync() =>
        _db.Painters.AsNoTracking().OrderBy(p => p.Name).ToListAsync();

    public Task<Painter?> GetByIdAsync(int id, bool withPaintings = false)
    {
        IQueryable<Painter> q = _db.Painters.AsNoTracking();
        if (withPaintings) q = q.Include(p => p.Paintings.OrderBy(x => x.Year)); // відфільтроване Include
        return q.FirstOrDefaultAsync(p => p.Id == id);
    }

    // Пошук для маршруту /Painters/Info/{name}: точний збіг імені або збіг з прізвищем / початком імені.
    // Художників небагато, тому порівняння виконується в пам'яті з урахуванням кирилиці (без залежності від колації БД).
    public async Task<Painter?> FindByNameAsync(string name)
    {
        var n = name.Trim().Replace('-', ' ');
        var all = await _db.Painters.AsNoTracking().OrderBy(p => p.Name).ToListAsync();
        var cmp = StringComparison.CurrentCultureIgnoreCase;
        var found = all.FirstOrDefault(p => p.Name.Equals(n, cmp))
                 ?? all.FirstOrDefault(p => p.Name.Split(' ').Any(part => part.Equals(n, cmp)))
                 ?? all.FirstOrDefault(p => p.Name.StartsWith(n, cmp));
        return found == null ? null : await GetByIdAsync(found.Id, withPaintings: true);
    }

    public Task<bool> NameExistsAsync(string name, int exceptId = 0)
    {
        var n = name.Trim().ToLower();
        return _db.Painters.AnyAsync(p => p.Id != exceptId && p.Name.ToLower() == n);
    }

    public async Task CreateAsync(Painter painter)
    {
        painter.Name = painter.Name.Trim();
        _db.Painters.Add(painter);
        await _db.SaveChangesAsync();
        _logger.LogInformation("Додано художника {Id} «{Name}»", painter.Id, painter.Name);
    }

    public async Task<SaveResult> UpdateAsync(Painter painter)
    {
        var entity = await _db.Painters.FindAsync(painter.Id);
        if (entity == null) return SaveResult.NotFound;
        entity.Name = painter.Name.Trim();
        entity.Country = painter.Country;
        entity.BirthYear = painter.BirthYear;
        entity.DeathYear = painter.DeathYear;
        entity.Movement = painter.Movement;
        entity.Biography = painter.Biography;
        await _db.SaveChangesAsync();
        _logger.LogInformation("Оновлено художника {Id} «{Name}»", entity.Id, entity.Name);
        return SaveResult.Ok;
    }

    public async Task<DeletePainterResult> DeleteAsync(int id)
    {
        var entity = await _db.Painters.FindAsync(id);
        if (entity == null) return DeletePainterResult.NotFound;
        if (await _db.Paintings.AnyAsync(p => p.PainterId == id))
            return DeletePainterResult.HasPaintings;               // DeleteBehavior.Restrict
        _db.Painters.Remove(entity);
        await _db.SaveChangesAsync();
        _logger.LogInformation("Видалено художника {Id} «{Name}»", id, entity.Name);
        return DeletePainterResult.Ok;
    }
}
