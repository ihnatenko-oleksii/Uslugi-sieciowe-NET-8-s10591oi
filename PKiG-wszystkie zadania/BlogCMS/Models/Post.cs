using System.ComponentModel.DataAnnotations;

namespace BlogCMS.Models;

public class Post
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    [Url]
    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public DateTime Published { get; set; } = DateTime.UtcNow;
}
