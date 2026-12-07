using Lessons.Models;

namespace Lessons.Repositories;

public interface IBookRepository
{
    public Task<List<Book>> FindAll(CancellationToken ct);
    public Task<Book>? FindById(int id,CancellationToken ct);
    public Task<List<Book>> FindByAutor(string autor,CancellationToken ct);
    public Task<Book> Insert(Book book,CancellationToken ct);
    public Task<Book> Update(Book book,CancellationToken ct);
    public Task DeleteById(int id,CancellationToken ct);

}