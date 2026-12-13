using ArtGallery.Models;
using ArtGallery.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArtGallery.Pages.Requests;

// Керування заявками: уся сторінка (GET і POST) доступна лише ролі Admin – політика AdminOnly в Program.cs.
// Тест-кейс варіанта «підтвердити може лише Admin»: користувач User отримує 403 / AccessDenied.
public class IndexModel : PageModel
{
    private readonly IPurchaseRequestService _requests;
    public IndexModel(IPurchaseRequestService requests) => _requests = requests;

    [BindProperty(SupportsGet = true)]
    public RequestStatus? Status { get; set; }

    public List<PurchaseRequest> Requests { get; private set; } = new();

    public async Task OnGetAsync() => Requests = await _requests.GetAllAsync(Status);

    public async Task<IActionResult> OnPostConfirmAsync(int id)
    {
        var result = await _requests.ConfirmAsync(id, User.Identity!.Name!);
        TempData[result == ProcessResult.Ok ? "Message" : "Error"] = result switch
        {
            ProcessResult.Ok => $"Заявку № {id} підтверджено. Картину позначено як продану.",
            ProcessResult.AlreadyProcessed => $"Заявку № {id} вже розглянуто.",
            ProcessResult.PaintingSold => "Картину вже продано за іншою заявкою.",
            _ => $"Заявку № {id} не знайдено."
        };
        return RedirectToPage(new { Status });
    }

    public async Task<IActionResult> OnPostRejectAsync(int id)
    {
        var result = await _requests.RejectAsync(id, User.Identity!.Name!);
        TempData[result == ProcessResult.Ok ? "Message" : "Error"] = result switch
        {
            ProcessResult.Ok => $"Заявку № {id} відхилено.",
            ProcessResult.AlreadyProcessed => $"Заявку № {id} вже розглянуто.",
            _ => $"Заявку № {id} не знайдено."
        };
        return RedirectToPage(new { Status });
    }
}
