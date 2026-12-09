using Lessons.Service;
using Microsoft.AspNetCore.Mvc;

namespace Lessons.Controllers;

[Route("Books")]
public class BookController(IBookService service):Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var books = await service.ListBooks(ct);
        return View("BookListView", books);
    }
    [HttpGet("{id:int}")]
    //[FromRoute]-вытащить переменную из маршрута, т.е вытащить из book/8
    public async Task<IActionResult> GetBookbyId([FromRoute]int id,CancellationToken ct)
    {
        try
        {
            var book = await service.GetBookById(id, ct);
            return View("BookDetalisView",book);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

    }
    
}