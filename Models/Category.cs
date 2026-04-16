using System.ComponentModel.DataAnnotations;

namespace Mission07_Foote.Models;

/// <summary>
/// Normalized lookup table for movie categories (genres).
/// </summary>
public class Category
{
    [Key]
    public int CategoryId { get; set; }

    [Required]
    [StringLength(50)]
    public string CategoryName { get; set; } = string.Empty;

    // Navigation: all movies in this category
    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
