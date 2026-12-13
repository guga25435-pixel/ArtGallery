using System.ComponentModel.DataAnnotations;

namespace ArtGallery.Models;

// Параметри галереї із секції "Gallery" файлу appsettings.json (шаблон Options)
public class GalleryOptions
{
    public const string SectionName = "Gallery";

    [Required]
    public string SiteName { get; set; } = "ArtGallery";

    [Range(2, 50)]
    public int PageSize { get; set; } = 6;

    [Range(1, 20)]
    public int MaxPendingRequestsPerUser { get; set; } = 5;   // ліміт активних заявок одного користувача
}
