using ArtGallery.Models;

namespace ArtGallery.Services;

// Заявки на придбання картин (додаткова функція варіанта 31)
public interface IPurchaseRequestService
{
    Task<SubmitResult> SubmitAsync(int paintingId, string userId, string userEmail, string phone, string? comment);
    Task<bool> HasRequestAsync(int paintingId, string userId);
    Task<List<PurchaseRequest>> GetForUserAsync(string userId);
    Task<List<PurchaseRequest>> GetAllAsync(RequestStatus? status);
    Task<List<PurchaseRequest>> GetForPaintingAsync(int paintingId);
    Task<ProcessResult> ConfirmAsync(int requestId, string adminEmail);
    Task<ProcessResult> RejectAsync(int requestId, string adminEmail);
}

public enum SubmitResult { Ok, PaintingNotFound, Duplicate, NotAvailable, TooMany }

public enum ProcessResult { Ok, NotFound, AlreadyProcessed, PaintingSold }
