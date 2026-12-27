using asp_lesson_introduction.Dtos;
using asp_lesson_introduction.Models;

namespace asp_lesson_introduction.Services;

public interface IUserService
{
    Task<User> FindUserByUsername(string username, CancellationToken ct);
    
    Task<UserDto> FindUserById(int id, CancellationToken ct);
    

}