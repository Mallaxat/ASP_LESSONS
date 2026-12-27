using System.ComponentModel.DataAnnotations;

namespace asp_lesson_introduction.Dtos;

public record UserLoginDto(
    [Required]
    string Username,
    [Required]
    string Password,
    string? ErrorMessage
);