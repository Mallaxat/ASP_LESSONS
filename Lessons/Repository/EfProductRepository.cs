using Lessons.Db;
using Lessons.Models;
using Microsoft.EntityFrameworkCore;

namespace Lessons.Repository;

//Репозиторий осуществляет работу с
//базой данных удобный фасад для работы с базой данных
//По сути реализуем интерфейс и остальное в ди
public class EfProductRepository(AppDbContext context) : IProductRepository
{
    public async Task<List<Product>> FindAll() => await context.Products.ToListAsync();

    public async Task<Product?> FindById(int id)
    {
        return await context.Products.Where(product => product.Id == id).FirstOrDefaultAsync();
    }

    public async Task<Product> Add(Product product)
    {
        await context.Products.AddAsync(product);
        await context.SaveChangesAsync();
        
        return product;
    }
}