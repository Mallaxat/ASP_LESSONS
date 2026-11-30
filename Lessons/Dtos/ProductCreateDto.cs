namespace Lessons.Dtos;
//Будет присылать нам пользователя с запросом создать товар
public record ProductCreateDto(string Name, decimal Price);
