using Lessons.Models;

namespace Lessons.Repository;

//Интерфейс Слой который хранит работу с базой данных
public interface IProductRepository
{
    Task<List<Product>> FindAll();
    Task<Product?> FindByIF(int id);
    Task<Product> ADd(Product product);
}