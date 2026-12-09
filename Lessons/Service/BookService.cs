using Lessons.DTO;
using Lessons.Mapper;
using Lessons.Models;
using Lessons.Repositories;

namespace Lessons.Service;

public class BookService(IBookRepository repository):IBookService
{
    public async Task<List<DtoBook>> ListBooks(CancellationToken ct)
    {
        var books = await repository.FindAll(ct);
        return books.ToDtoBooks();
    }

    public async Task<DtoBook> GetBookById(int id, CancellationToken ct)
    {
        var book = await repository.FindById(id, ct);
        if (book is null) throw new KeyNotFoundException($"Книга {id} не найдена");
        return book.ToDtoBook();
    }

    public async Task<List<DtoBook>> ListAuthorBooks(string author, CancellationToken ct)
    {
        var books =await repository.FindByAutor(author, ct);
        return books.ToDtoBooks();
    }

    public async Task<DtoBook> CreateBook(CreateBook dto, CancellationToken ct)
    {
        var result = await repository.Insert(dto.ToModel(), ct);
        return result.ToDtoBook();
    }

    public async Task<DtoBook> UpdateBook(DtoBook dto, CancellationToken ct)
    {
        var result = await repository.Update(dto.ToModel(), ct);
        return result.ToDtoBook()??throw new KeyNotFoundException($"Книга {dto.Id} не найдена ");
    }

    public async Task DeleteBook(int id, CancellationToken ct)
    {
        await repository.DeleteById(id, ct);
    }
}