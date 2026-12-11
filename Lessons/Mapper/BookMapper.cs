using Lessons.DTO;
using Lessons.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;

namespace Lessons.Mapper;

public static class BookMapper
{
    public static DtoBook ToDtoBook(this Book book) => new(book.Id, book.Title, book.Author);

    public static List<DtoBook> ToDtoBooks(this List<Book> books) => [..books.Select(ToDtoBook)];
    
    public static Book ToModel(this DtoBook dtoBook) => new()
    {
        Id = dtoBook.Id,
        Title = dtoBook.Title,
        Author = dtoBook.Author
    };

    public static Book ToModel(this CreateBook dtoBook)=> new()
    {
        Title = dtoBook.Title,
        Author = dtoBook.Author
    };
}