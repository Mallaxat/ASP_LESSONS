using System.ComponentModel.DataAnnotations;

namespace Lessons.DTO;

public record class CreateBook(
    [MaxLength(64)]
    [Required]
    string Title, 
    [MaxLength(128)]
    [Required]
    string Author);
