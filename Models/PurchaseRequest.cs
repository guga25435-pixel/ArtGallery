using System.ComponentModel.DataAnnotations;

namespace ArtGallery.Models;

public enum RequestStatus
{
    [Display(Name = "На розгляді")] Pending = 0,
    [Display(Name = "Підтверджено")] Confirmed = 1,
    [Display(Name = "Відхилено")] Rejected = 2
}

// Додаткова функція варіанта: заявка на придбання картини
public class PurchaseRequest
{
    public int Id { get; set; }

    public int PaintingId { get; set; }
    public Painting? Painting { get; set; }

    // Автор заявки – користувач Identity (Id та e-mail на момент подання)
    [Required, StringLength(450)]
    public string UserId { get; set; } = "";

    [Display(Name = "E-mail")]
    [StringLength(256)]
    public string UserEmail { get; set; } = "";

    [Display(Name = "Телефон")]
    [Required(ErrorMessage = "Вкажіть контактний телефон.")]
    [RegularExpression(@"^\+?[0-9\s\-()]{10,18}$", ErrorMessage = "Телефон у форматі +380 67 123 45 67.")]
    public string Phone { get; set; } = "";

    [Display(Name = "Коментар")]
    [StringLength(500, ErrorMessage = "Коментар – не більше {1} символів.")]
    public string? Comment { get; set; }

    [Display(Name = "Подано")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Display(Name = "Стан")]
    public RequestStatus Status { get; set; } = RequestStatus.Pending;

    [Display(Name = "Розглянуто")]
    public DateTime? ProcessedAt { get; set; }

    [StringLength(256)]
    public string? ProcessedBy { get; set; }

    public string StatusText => Status switch
    {
        RequestStatus.Confirmed => "Підтверджено",
        RequestStatus.Rejected => "Відхилено",
        _ => "На розгляді"
    };

    public string StatusCss => Status switch
    {
        RequestStatus.Confirmed => "text-bg-success",
        RequestStatus.Rejected => "text-bg-secondary",
        _ => "text-bg-warning"
    };
}
