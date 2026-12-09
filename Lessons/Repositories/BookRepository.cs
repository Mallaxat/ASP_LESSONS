using Lessons.DB;
using Lessons.DTO;
using Lessons.Models;
using Microsoft.EntityFrameworkCore;

namespace Lessons.Repositories;

public class BookRepository(AppDbContext context):IBookRepository
{
    public async Task<List<Book>> FindAll(CancellationToken ct)
    {
        return await context.Books.ToListAsync(ct);
    }

    public async Task<Book>? FindById(int id, CancellationToken ct)
    {
        var book = await context.Books.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        return book;
    }

    public async Task<List<Book>> FindByAutor(string autor, CancellationToken ct)
    {
        var book = await context.Books.AsNoTracking()
            .Where(x => x.Author == autor)
            .ToListAsync(ct);
        return book;
    }
    
    public async Task<Book> Insert(Book book, CancellationToken ct)
    {
        await context.Books.AddAsync(book);
        await context.SaveChangesAsync(ct);
        return book;
    }
    public async Task<Book> Update(Book book, CancellationToken ct)
    {
        try
        {
            context.Books.Update(book);
            await context.SaveChangesAsync(ct);
            return book;
        }
        catch (Exception e)
        {
            return null;
        }

    }
    public async Task DeleteById(int id, CancellationToken ct)
    {
        var book = await context.Books .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (book is null)return;
        context.Books.Remove(book);
        await context.SaveChangesAsync(ct);
    }
}