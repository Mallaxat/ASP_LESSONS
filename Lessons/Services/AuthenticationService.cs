using System.IdentityModel.Tokens.Jwt;
using System.Security.Authentication;
using System.Security.Claims;
using asp_lesson_introduction.Config;
using asp_lesson_introduction.Dtos;
using asp_lesson_introduction.Exceptions;
using asp_lesson_introduction.Mappers;
using asp_lesson_introduction.Repositories;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Tokens.Experimental;

namespace asp_lesson_introduction.Services;

public class AuthenticationService(IUserRepository userRepository, IOptions<JwtConfiguration> jwtConfigurationOptions):IAuthenticationService
{
    private readonly JwtConfiguration _jwtConfiguration = jwtConfigurationOptions.Value;
    
    public async Task<UserDto> RegisterUser(UserRegisterDto dto, CancellationToken ct)
    {
       //Если юзера нет
       if(await userRepository.ExistsByUsername(dto.Username,ct))
       {
           throw new ConflictExceptoin("User est");
       }
       var user = await userRepository.InsertUser(dto.ToModel(), ct);

       return user.ToDto();
    }

    public async Task<TokenDto> LoginUser(UserLoginDto dto, CancellationToken ct)
    {
        var user = await userRepository.GetUserByUsername(dto.Username, ct);
        if(user==null||user.Username!=dto.Username) throw new AuthenticationException("Invalid user or password");
        //Нужно сгенерировать двт  токен
        //Клеймы -параметры
        List<Claim> claims =
        [
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Role,Enum.GetName(user.Role)!)
        ];
        //Сам токен
        //Нужно указать кто выдал, кто использует и время
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwtConfiguration.LifeTimeMinutes);
        var token = new JwtSecurityToken
        (
            claims : claims,
            issuer : _jwtConfiguration.Issuer,
            audience:_jwtConfiguration.Audience,
            expires:expiresAt,
            signingCredentials:new SigningCredentials(_jwtConfiguration.SecurityKey,SecurityAlgorithms.HmacSha256)
        );
        var encodedToken = new JwtSecurityTokenHandler().WriteToken(token);
        return new TokenDto(encodedToken,expiresAt);

    }
}