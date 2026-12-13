using System.ComponentModel.DataAnnotations;

namespace ArtGallery.Models;

// Пов'язана (довідкова) сутність «Художник» – сторона «один»
public class Painter : IValidatableObject
{
    public int Id { get; set; }

    [Display(Name = "Ім'я художника")]
    [Required(ErrorMessage = "Вкажіть ім'я художника.")]
    [StringLength(80, ErrorMessage = "Ім'я – не більше {1} символів.")]
    public string Name { get; set; } = "";

    [Display(Name = "Країна")]
    [StringLength(60, ErrorMessage = "Назва країни – не більше {1} символів.")]
    public string? Country { get; set; }

    [Display(Name = "Рік народження")]
    [Range(1200, 2100, ErrorMessage = "Рік народження має бути від {1} до {2}.")]
    public int? BirthYear { get; set; }

    [Display(Name = "Рік смерті")]
    [Range(1200, 2100, ErrorMessage = "Рік смерті має бути від {1} до {2}.")]
    public int? DeathYear { get; set; }

    [Display(Name = "Напрям")]
    [StringLength(60, ErrorMessage = "Напрям – не більше {1} символів.")]
    public string? Movement { get; set; }

    [Display(Name = "Біографія")]
    [StringLength(1500, ErrorMessage = "Біографія – не більше {1} символів.")]
    public string? Biography { get; set; }

    // Навігаційна властивість: «багато» картин одного художника
    public List<Painting> Paintings { get; set; } = new();

    public string LifeYears => (BirthYear, DeathYear) switch
    {
        (null, null) => "",
        (int b, null) => $"нар. {b}",
        (int b, int d) => $"{b}–{d}",
        (null, int d) => $"пом. {d}"
    };

    // Перевірки, що залежать від кількох полів і поточної дати (IValidatableObject)
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (BirthYear > DateTime.Today.Year)
            yield return new ValidationResult("Рік народження не може бути більшим за поточний.", new[] { nameof(BirthYear) });
        if (DeathYear > DateTime.Today.Year)
            yield return new ValidationResult("Рік смерті не може бути більшим за поточний.", new[] { nameof(DeathYear) });
        if (BirthYear != null && DeathYear != null && DeathYear < BirthYear)
            yield return new ValidationResult("Рік смерті не може бути меншим за рік народження.", new[] { nameof(DeathYear) });
    }
}
