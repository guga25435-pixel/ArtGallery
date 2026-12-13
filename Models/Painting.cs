using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArtGallery.Models;

// Основна сутність «Картина» (сторона «багато»)
public class Painting
{
    public int Id { get; set; }

    [Display(Name = "Назва")]
    [Required(ErrorMessage = "Вкажіть назву картини.")]
    [StringLength(100, ErrorMessage = "Назва – не більше {1} символів.")]
    public string Title { get; set; } = "";

    // Зовнішній ключ і навігаційна властивість: художник обирається зі списку
    [Display(Name = "Художник")]
    [Required(ErrorMessage = "Оберіть художника.")]
    [Range(1, int.MaxValue, ErrorMessage = "Оберіть художника.")]
    public int PainterId { get; set; }

    [Display(Name = "Художник")]
    public Painter? Painter { get; set; }

    [Display(Name = "Рік створення")]
    [Required(ErrorMessage = "Вкажіть рік створення.")]
    [Range(1300, 2100, ErrorMessage = "Рік створення має бути від {1} до {2}.")]
    [NotInFutureYear]
    public int Year { get; set; } = DateTime.Today.Year;

    [Display(Name = "Техніка")]
    [Required(ErrorMessage = "Оберіть техніку виконання.")]
    [StringLength(40, ErrorMessage = "Техніка – не більше {1} символів.")]
    public string Technique { get; set; } = "Олія на полотні";

    // Перевірка варіанта: Price > 0
    [Display(Name = "Ціна, грн")]
    [Required(ErrorMessage = "Вкажіть ціну.")]
    [Range(typeof(decimal), "0.01", "1000000000", ErrorMessage = "Ціна має бути більшою за 0 і не перевищувати 1 000 000 000 грн.")]
    [Column(TypeName = "decimal(14,2)")]
    public decimal Price { get; set; }

    [Display(Name = "Розмір, см")]
    [StringLength(30, ErrorMessage = "Розмір – не більше {1} символів.")]
    [RegularExpression(@"^\d{1,4}\s*[×xх]\s*\d{1,4}$", ErrorMessage = "Розмір у форматі «60×80».")]
    public string? Size { get; set; }

    [Display(Name = "Опис")]
    [StringLength(1000, ErrorMessage = "Опис – не більше {1} символів.")]
    public string? Description { get; set; }

    // Обробник OnPostReserve встановлює ознаку «Зарезервовано»
    [Display(Name = "Зарезервовано")]
    public bool IsReserved { get; set; }

    [Display(Name = "Продано")]
    public bool IsSold { get; set; }

    // Маркер паралельності (rowversion) – оптимістичне блокування
    [Timestamp]
    public byte[]? RowVersion { get; set; }

    // Правило варіанта: рік створення < 1950 – значок «Раритет» (не зберігається в БД)
    public const int RareBeforeYear = 1950;

    [NotMapped]
    public bool IsRare => Year < RareBeforeYear;

    [NotMapped]
    [Display(Name = "Художник")]
    public string PainterName => Painter?.Name ?? "";

    [NotMapped]
    public string StatusText => IsSold ? "Продано" : IsReserved ? "Зарезервовано" : "У продажу";

    // Перелік технік виконання для списку вибору
    public static readonly string[] Techniques =
    {
        "Олія на полотні", "Олія на дереві", "Акварель", "Акрил", "Гуаш",
        "Темпера", "Пастель", "Графіка", "Змішана техніка"
    };
}
