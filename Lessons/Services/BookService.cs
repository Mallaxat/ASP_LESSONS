using asp_lesson_introduction.Dtos;
using asp_lesson_introduction.Mappers;
using asp_lesson_introduction.Repositories;
using Microsoft.Extensions.Caching.Hybrid;

namespace asp_lesson_introduction.Services;

public class BookService(IBookRepository repository, HybridCache cache) : IBookService
{
    private const string BookListKey = "book:list";
    private const string BookListAuthorKey = "book:listAuthor";

    public async Task<List<BookDto>> ListBooks(CancellationToken ct)
    {
        return await cache.GetOrCreateAsync(BookListKey, async fabric =>
        {
            var books = await repository.FindAll(fabric);
            return books.ToDto();
        }, cancellationToken: ct);
    }

    public async Task<BookDto> GetBookById(int id, CancellationToken ct)
    {
        return await cache.GetOrCreateAsync($"book:{id}", async fabric =>
        {
            var book = await repository.FindById(id, fabric);
            return book is null ? throw new KeyNotFoundException($"Book with id '{id}' not found") : book.ToDto();
        }, cancellationToken: ct);

    }

    public async Task<List<BookDto>> ListAuthorBooks(string author, CancellationToken ct)
    {
        //Попробовать вариант с фильтром из кеша
        var searchAuthor = author.Trim().ToLowerInvariant();
        return await cache.GetOrCreateAsync($"author:{BookListAuthorKey}:{searchAuthor}", async fabric =>
        {
            var books = await repository.FindByAuthor(searchAuthor, fabric);
            return books.ToDto();
        }, tags: [BookListAuthorKey], cancellationToken: ct);
    }

    public async Task<BookDto> CreateBook(BookCreateDto dto, CancellationToken ct)
    {
        var book = await repository.Insert(dto.ToModel(), ct);
        await cache.RemoveAsync(BookListKey);
        await cache.RemoveByTagAsync(BookListAuthorKey);
        return book.ToDto();
    }

    public async Task<BookDto> UpdateBook(BookDto dto, CancellationToken ct)
    {
        var book = await repository.Update(dto.ToModel(), ct);
        if (book is null)
            throw new KeyNotFoundException($"Book with id '{dto.Id}' not found");

        await cache.RemoveAsync(BookListKey);
        await cache.RemoveAsync($"book:{dto.Id}");
        await cache.RemoveByTagAsync(BookListAuthorKey);

        return book.ToDto();
    }

    public async Task DeleteBook(int id, CancellationToken ct)
    {
        await repository.DeleteById(id, ct);

        await cache.RemoveAsync(BookListKey);
        await cache.RemoveAsync($"book:{id}");
        await cache.RemoveByTagAsync(BookListAuthorKey);
    }
}