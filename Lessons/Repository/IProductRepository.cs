using Lessons.Models;

namespace Lessons.Repository;

//Интерфейс Слой который хранит работу с базой данных
public interface IProductRepository
{
    Task<List<Product>> FindAll();
    
    Task<Product?> FindById(int id);
    
    Task<Product> Add(Product product);
}