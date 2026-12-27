using System.ComponentModel.DataAnnotations;

namespace asp_lesson_introduction.Dtos;

public record UserRegisterDto(
    [Required]
    string Username,
    [Required]
    string Password
);