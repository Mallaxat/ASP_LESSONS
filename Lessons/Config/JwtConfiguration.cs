using System.Runtime.InteropServices;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace asp_lesson_introduction.Config;

public record JwtConfiguration(string Issuer, string Audience, string SecretKey, int LifeTimeMinutes)
{
    //Переводим строку в байты
    public SymmetricSecurityKey SecurityKey => new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
}
