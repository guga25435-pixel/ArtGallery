using ArtGallery.Models;
using ArtGallery.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ArtGallery.Pages.Requests;

// Заявки поточного користувача (доступ – лише автентифікованим, див. Program.cs)
public class MyModel : PageModel
{
    private readonly IPurchaseRequestService _requests;
    public MyModel(IPurchaseRequestService requests) => _requests = requests;

    public List<PurchaseRequest> Requests { get; private set; } = new();

    public async Task OnGetAsync() => Requests = await _requests.GetForUserAsync(User.GetUserId()!);
}
