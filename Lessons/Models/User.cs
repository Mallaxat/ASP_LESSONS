using Microsoft.EntityFrameworkCore;

namespace asp_lesson_introduction.Models;

[Index(nameof(Username),IsUnique=true)]
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.User;
}