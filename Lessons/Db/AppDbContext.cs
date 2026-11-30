using Lessons.Models;
using Microsoft.EntityFrameworkCore;

namespace Lessons.Db;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
}
