using Lessons.Dtos;
using Lessons.Models;

namespace Lessons.Mappers;

//Для этого класса не нужно DI регистрация контейнера так как он статический
//Служит для преобразования дто
public static class ProductMapper
{
    public static ProductDto ToDto(this Product product) => new(product.Id, product.Name, product.Price);
    
    public static List<ProductDto> ToDto(this List<Product> products) => [.. products.Select(ToDto)];

    public static Product ToModel(this ProductCreateDto dto) => new()
    {
        Name = dto.Name,
        Price = dto.Price
    };
}