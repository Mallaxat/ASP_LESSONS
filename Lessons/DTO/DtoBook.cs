using System.ComponentModel.DataAnnotations;

namespace Lessons.DTO;

public record class DtoBook(
    [Required]
    [Range(1,int.MaxValue)]
    int Id,  
    
    [MaxLength(64)]
    [Required]
    string Title,
    
    [MaxLength(128)]
    [Required]
    string Author
    );
