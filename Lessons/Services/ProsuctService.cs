using Lessons.Dtos;
using Lessons.Mappers;
using Lessons.Models;
using Lessons.Repository;

namespace Lessons.Services;

public class ProsuctService(IProductRepository repository)
{
    //Возвращает список товаров для пользователя дто
    public async Task<List<ProductDto>> ListProducts()
    {
       var product=await repository.FindAll();
       return product.ToDto();
    }

    public async Task<ProductDto> GetProductById(int id)
    {
        var product = await repository.FindByIF(id);
        if (product is null) throw new KeyNotFoundException("Product not find");
        return product.ToDto();
    }

    public async Task<ProductDto> CreateProduct(ProductCreateDto dto)
    {
        var product = await repository.ADd(dto.toModel());
        return product.ToDto();
    }
    
}