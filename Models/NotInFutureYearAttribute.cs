using System.ComponentModel.DataAnnotations;

namespace ArtGallery.Models;

// Власний атрибут: рік створення картини не може бути пізнішим за поточний рік
[AttributeUsage(AttributeTargets.Property)]
public class NotInFutureYearAttribute : ValidationAttribute
{
    public NotInFutureYearAttribute()
        : base("Поле «{0}» не може бути пізнішим за {1} рік.") { }

    public override string FormatErrorMessage(string name) =>
        string.Format(ErrorMessageString, name, DateTime.Today.Year);

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is int year && year > DateTime.Today.Year)
            return new ValidationResult(FormatErrorMessage(context.DisplayName),
                new[] { context.MemberName! });
        return ValidationResult.Success;
    }
}
