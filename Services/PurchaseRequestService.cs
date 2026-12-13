using ArtGallery.Data;
using ArtGallery.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ArtGallery.Services;

public class PurchaseRequestService : IPurchaseRequestService
{
    private readonly AppDbContext _db;
    private readonly GalleryOptions _options;
    private readonly ILogger<PurchaseRequestService> _logger;

    public PurchaseRequestService(AppDbContext db, IOptions<GalleryOptions> options, ILogger<PurchaseRequestService> logger)
    {
        _db = db;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<SubmitResult> SubmitAsync(int paintingId, string userId, string userEmail, string phone, string? comment)
    {
        var painting = await _db.Paintings.AsNoTracking().FirstOrDefaultAsync(p => p.Id == paintingId);
        if (painting == null) return SubmitResult.PaintingNotFound;
        if (painting.IsSold) return SubmitResult.NotAvailable;

        // Тест-кейс варіанта: повторна заявка на ту саму картину заборонена (перевірка до INSERT)
        if (await HasRequestAsync(paintingId, userId)) return SubmitResult.Duplicate;

        int pending = await _db.PurchaseRequests.CountAsync(r => r.UserId == userId && r.Status == RequestStatus.Pending);
        if (pending >= _options.MaxPendingRequestsPerUser) return SubmitResult.TooMany;

        var request = new PurchaseRequest
        {
            PaintingId = paintingId, UserId = userId, UserEmail = userEmail,
            Phone = phone.Trim(), Comment = comment?.Trim(), CreatedAt = DateTime.Now
        };
        _db.PurchaseRequests.Add(request);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)                                  // гонка: унікальний індекс (UserId, PaintingId)
        {
            _db.Entry(request).State = EntityState.Detached;
            return SubmitResult.Duplicate;
        }
        _logger.LogInformation("Заявка {Id}: {Email} на картину {PaintingId}", request.Id, userEmail, paintingId);
        return SubmitResult.Ok;
    }

    public Task<bool> HasRequestAsync(int paintingId, string userId) =>
        _db.PurchaseRequests.AnyAsync(r => r.PaintingId == paintingId && r.UserId == userId);

    public Task<List<PurchaseRequest>> GetForUserAsync(string userId) =>
        _db.PurchaseRequests.AsNoTracking()
            .Include(r => r.Painting).ThenInclude(p => p!.Painter)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt).ToListAsync();

    public Task<List<PurchaseRequest>> GetAllAsync(RequestStatus? status)
    {
        var q = _db.PurchaseRequests.AsNoTracking()
            .Include(r => r.Painting).ThenInclude(p => p!.Painter).AsQueryable();
        if (status != null) q = q.Where(r => r.Status == status);
        return q.OrderBy(r => r.Status).ThenByDescending(r => r.CreatedAt).ToListAsync();
    }

    public Task<List<PurchaseRequest>> GetForPaintingAsync(int paintingId) =>
        _db.PurchaseRequests.AsNoTracking()
            .Where(r => r.PaintingId == paintingId)
            .OrderBy(r => r.CreatedAt).ToListAsync();

    // Підтвердження (лише Admin – перевіряється політикою сторінки): картина продається,
    // інші заявки на неї автоматично відхиляються
    public async Task<ProcessResult> ConfirmAsync(int requestId, string adminEmail)
    {
        var request = await _db.PurchaseRequests.Include(r => r.Painting).FirstOrDefaultAsync(r => r.Id == requestId);
        if (request == null || request.Painting == null) return ProcessResult.NotFound;
        if (request.Status != RequestStatus.Pending) return ProcessResult.AlreadyProcessed;
        if (request.Painting.IsSold) return ProcessResult.PaintingSold;

        var now = DateTime.Now;
        request.Status = RequestStatus.Confirmed;
        request.ProcessedAt = now;
        request.ProcessedBy = adminEmail;
        request.Painting.IsSold = true;
        request.Painting.IsReserved = false;

        var others = await _db.PurchaseRequests
            .Where(r => r.PaintingId == request.PaintingId && r.Id != requestId && r.Status == RequestStatus.Pending)
            .ToListAsync();
        foreach (var o in others)
        {
            o.Status = RequestStatus.Rejected;
            o.ProcessedAt = now;
            o.ProcessedBy = adminEmail;
        }
        await _db.SaveChangesAsync();                              // одна транзакція
        _logger.LogInformation("Заявку {Id} підтвердив {Admin}; автоматично відхилено {Count}", requestId, adminEmail, others.Count);
        return ProcessResult.Ok;
    }

    public async Task<ProcessResult> RejectAsync(int requestId, string adminEmail)
    {
        var request = await _db.PurchaseRequests.FindAsync(requestId);
        if (request == null) return ProcessResult.NotFound;
        if (request.Status != RequestStatus.Pending) return ProcessResult.AlreadyProcessed;
        request.Status = RequestStatus.Rejected;
        request.ProcessedAt = DateTime.Now;
        request.ProcessedBy = adminEmail;
        await _db.SaveChangesAsync();
        _logger.LogInformation("Заявку {Id} відхилив {Admin}", requestId, adminEmail);
        return ProcessResult.Ok;
    }
}
