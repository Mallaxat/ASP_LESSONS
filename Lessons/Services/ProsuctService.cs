using Lessons.Caching;
using Lessons.Dtos;
using Lessons.Mappers;
using Lessons.Models;
using Lessons.Repository;

namespace Lessons.Services;

public class ProductService(IProductRepository repository, ICacheStrategy cacheStrategy)
{
    private const string ProductListCacheKey = "ProductList";
    
    public async Task<List<ProductDto>> ListProducts()
    {
        return await cacheStrategy.GetOrCreatAsync(ProductListCacheKey, async () =>
        {
            var products = await repository.FindAll();

            return products.ToDto();
        });
    }

    public async Task<ProductDto> GetProductById(int id)
    {
        var product = await repository.FindById(id);

        return product is null ? throw new KeyNotFoundException("Product not found") : product.ToDto();
    }

    public async Task<ProductDto> CreateProduct(ProductCreateDto dto)
    {
        var product = await repository.Add(dto.ToModel());
        
        await cacheStrategy.InvalidateAsync(ProductListCacheKey);
        
        return product.ToDto();
    }
}