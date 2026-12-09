using Lessons.DTO;

namespace Lessons.Service;

public interface IBookService
{
    Task<List<DtoBook>> ListBooks(CancellationToken ct);
    Task<DtoBook> GetBookById(int id,CancellationToken ct);
    Task<List<DtoBook>> ListAuthorBooks(string author,CancellationToken ct);
    Task<DtoBook> CreateBook(CreateBook dto,CancellationToken ct);
    Task<DtoBook> UpdateBook(DtoBook dto,CancellationToken ct);
    Task DeleteBook(int id,CancellationToken ct);
}