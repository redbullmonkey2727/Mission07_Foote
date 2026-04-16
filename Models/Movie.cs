using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Mission07_Foote.Models;

/// <summary>
/// Represents a single movie in Joel's collection.
/// Schema matches the provided SQLite database.
/// </summary>
public class Movie
{
    [Key]
    public int MovieId { get; set; }

    // Category is still normalized into its own table.
    // Required per business rules (every movie must be categorized).
    [Required(ErrorMessage = "Please select a category.")]
    [Display(Name = "Category")]
    public int? CategoryId { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    // Year must be >= 1888 (the year the first movie was made).
    // Upper bound is a little in the future to allow upcoming releases.
    [Required(ErrorMessage = "Year is required.")]
    [Range(1888, 2100, ErrorMessage = "Year must be 1888 or later.")]
    public int Year { get; set; }

    [StringLength(200)]
    public string? Director { get; set; }

    [StringLength(20)]
    public string? Rating { get; set; }

    [Required(ErrorMessage = "Please indicate whether the movie is edited.")]
    public bool Edited { get; set; }

    [StringLength(100)]
    [Display(Name = "Lent To")]
    public string? LentTo { get; set; }

    [Required(ErrorMessage = "Please indicate whether the movie is copied to Plex.")]
    [Display(Name = "Copied to Plex")]
    public bool CopiedToPlex { get; set; }

    [StringLength(25, ErrorMessage = "Notes cannot exceed 25 characters.")]
    public string? Notes { get; set; }

    // Navigation property for the normalized Category.
    // ValidateNever so MVC doesn't try to validate the nav object itself on form post.
    [ForeignKey(nameof(CategoryId))]
    [ValidateNever]
    public Category? Category { get; set; }
}
