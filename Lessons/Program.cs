using Lessons.Caching;
using Lessons.Db;
using Lessons.Mappers;
using Lessons.Repository;
using Lessons.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//подключение ef и настройуи
var mysqlConnectionString = builder.Configuration.GetConnectionString("MySQL");
builder.Services.AddDbContext<AppDbContext>(options => options.UseMySQL(mysqlConnectionString));
//ЕF не потокобезопасен и тут нам нужна жизнь
//в рамках запроса так как бд работает через запросы

builder.Services.AddScoped<IProductRepository, EfProductRepository>();
builder.Services.AddSingleton<ICacheStrategy, MemoryCacheStrategy>();
builder.Services.AddScoped<ProductService>();

//включаем кеширование локальное
builder.Services.AddMemoryCache();

var app = builder.Build();

app.Run();
