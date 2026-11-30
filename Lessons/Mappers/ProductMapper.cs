using Lessons.Dtos;
using Lessons.Models;

namespace Lessons.Mappers;

//Для этого класса не нужно DI регистрация контейнера так как он статический
//Служит для преобразования дто
public static class ProductMapper
{ 
    //Тут мы для Product расширили метод
    public static ProductDto toDto(this Product prosuct) =>
        new ProductDto(prosuct.id, prosuct.Name, prosuct.Price);
    
    //Тут мы для ProductCreateDto расширили метод
    public static Product toModel(this ProductCreateDto dto) =>
        new()
        {
            Name = dto.Name,
            Price = dto.Price
        };

    public static List<ProductDto> ToDto(this List<Product> products)
        => [.. products.Select(toDto)];

}