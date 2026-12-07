using System.ComponentModel.DataAnnotations;

namespace Lessons.Models;

public class Book
{

    public int Id { get; set; }
    
    [MaxLength(64)]
    [Required]
    public string Title { get; set; } = String.Empty;
    
    [MaxLength(128)]
    [Required]
    public string Author { get; set; } = String.Empty;
    
}