using Lessons.Models;
using Microsoft.EntityFrameworkCore;

namespace Lessons.DB;

public class AppDBContext(DbContextOptions options):DbContext(options)
{
    public DbSet<Book> Books { get; set; }
}