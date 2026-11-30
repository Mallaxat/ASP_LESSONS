using Lessons.Db;
using Lessons.Models;
using Microsoft.EntityFrameworkCore;

namespace Lessons.Repository;

//Репозиторий осуществляет работу с
//базой данных удобный фасад для работы с базой данных
//По сути реализуем интерфейс и остальное в ди
public class EfProductRepository(AppDbContext context) : IProductRepository
{
    public async Task<List<Product>> FindAll()
    {
        return await context.Products.ToListAsync();
    }

    public async Task<Product?> FindByIF(int id)
    {
        return await context.Products.Where(product => product.id == id).FirstOrDefaultAsync();
    }

    public async Task<Product> ADd(Product product)
    {
        await context.Products.AddAsync(product);
        await context.SaveChangesAsync();
        
        return product;
    }
}