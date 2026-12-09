using Lessons.Models;
using Microsoft.EntityFrameworkCore;

namespace Lessons.DB;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>().HasData(
            new Book
            {
                Id = 1,
                Author = "Av1",
                Title = "Title1"
            },
            new Book
            {
                Id = 2,
                Author = "Av2",
                Title = "Title2"
            },
            new Book
            {
                Id = 3,
                Author = "Av3",
                Title = "Title3"
            }
        );
    }
}
