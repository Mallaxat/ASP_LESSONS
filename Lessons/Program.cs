using System.Security.Claims;
using System.Text;
using asp_lesson_introduction;
using asp_lesson_introduction.Config;
using asp_lesson_introduction.Db;
using asp_lesson_introduction.Repositories;
using asp_lesson_introduction.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
//Конфигурации достаем
builder.Services.Configure<JwtConfiguration>(builder.Configuration.GetSection("Jwt"));


builder.Services.AddDbContext<AppDbContext>(options => options.UseMySQL(
    builder.Configuration.GetConnectionString("MySQL")!
));

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "BookService";
});
builder.Services.AddHybridCache(options =>
{
    options.DefaultEntryOptions = new HybridCacheEntryOptions
    {
        LocalCacheExpiration = TimeSpan.FromMinutes(2),
        Expiration = TimeSpan.FromMinutes(10)
    };
});

builder.Services.AddScoped<IBookRepository, EfBookRepository>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<UserService>();

builder.Services.AddOutputCache(options =>
{
    options.AddPolicy(Keys.BookListHtmlPolicy, policy =>
    {
        policy
            .Expire(TimeSpan.FromMinutes(1))
            .SetVaryByQuery("author")
            .Tag(Keys.BookListPolicyTag, Keys.HtmlPolicyTag);
    });
    options.AddPolicy(Keys.BookListApiPolicy, policy =>
    {
        policy
            .Expire(TimeSpan.FromSeconds(30))
            .SetVaryByQuery("author")
            .Tag(Keys.BookListPolicyTag, Keys.ApiPolicyTag);
    });
    options.AddPolicy(Keys.BookHtmlPolicy, policy =>
    {
        policy
            .Expire(TimeSpan.FromMinutes(1))
            .SetVaryByRouteValue("id")
            .Tag(Keys.HtmlPolicyTag);
    });
    options.AddPolicy(Keys.BookApiPolicy, policy =>
    {
        policy
            .Expire(TimeSpan.FromSeconds(30))
            .SetVaryByRouteValue("id")
            .Tag(Keys.ApiPolicyTag);
    });
});

builder.Services.AddControllersWithViews();

//Блок работы с токенами
// Создаем обработку входящего токена и его параметры
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    //Создаем параметры для валидации обработчика токенов
    options.TokenValidationParameters = new TokenValidationParameters
    {
        // явное включение валидации издателя токена
        ValidateIssuer = true,
        // установка корректного издателя токена
        ValidIssuer = builder.Configuration["JWT:Issuer"]!,
        // явное включение валидации пользователя токена
        ValidateAudience = true,
        // явное включение валидации пользователя токена
        ValidAudience = builder.Configuration["JWT:Audience"]!,
        // явно включение валидации времени жизни токена
        ValidateLifetime = true,
        // явно включение валидации подписи токена
        ValidateIssuerSigningKey = true,
        // установка ключа шифрования для формирования подписи токена
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]!)),
        
    };

});

//Авторизация и ограничение по ролям
builder.Services.AddAuthorization( option=>
    {
        //Добавить политику
        option.AddPolicy("Admin", policy =>
        {
            //Проверяем, что пользователь прошел аутентификацию и требуем определенную роль в клам параметре
            policy.RequireAuthenticatedUser().RequireClaim(ClaimTypes.Role, "ADMIN");
        });
});


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();
}
app.UseAuthentication();
app.UseAuthorization();

app.UseOutputCache();
app.MapStaticAssets();
app.MapControllers();

app.Run();

