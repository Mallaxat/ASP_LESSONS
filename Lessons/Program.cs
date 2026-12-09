using Lessons.DB;
using Lessons.Repositories;
using Lessons.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IBookService, BookService>();

//Надо с этим разобрааааться
var mysqlConnectionString = builder.Configuration.GetConnectionString("MySQL")
    ?? throw new InvalidOperationException("ConnectionStrings:MySQL is required.");
builder.Services.AddDbContext<AppDbContext>(options => options.UseMySQL(mysqlConnectionString));

var app = builder.Build();
app.MapControllers();

await using (var scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();
}

app.Run();


