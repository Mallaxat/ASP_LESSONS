using Lessons.DTO;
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
    //Доступ к форме и страницы для поста ("Create")
    [HttpGet("Create")]
    public IActionResult CreatePage()
    {
        return View("BookCreateView", new CreateBook(string.Empty,string.Empty));
    }
    //Создаем книгу
    [HttpPost("Create")]
    //[FromForm]-запрос должен быть собран из формы
    public async Task<IActionResult> Create([FromForm] CreateBook dto, CancellationToken ct)
    {
        //валиадция данных
        //ModelState.IsValid-свойство в котором автоматически обработаются атрибуты у класса
        //и если не совпадут будет фолс
        if (!ModelState.IsValid)
        {
            //RedirectToAction() позволяет перенаправвить пользователя на другой энд поинт
            //Te указываем метод, на который нужно перенаправить 
            //nameof-???
            return View("BookCreateView",dto);
        }
        
        var _book = await service.CreateBook(dto, ct);
        return RedirectToAction(nameof(Index),ct);
    }
    //Редактирование
    //Доступ к форме и страницы для поста ("Create")
    [HttpGet("{id:int}/Edit")]
    public async Task<IActionResult> EditPage([FromRoute] int id,CancellationToken ct)
    {
        try
        {
            var book = await service.GetBookById(id, ct);
            return View("BookEditView", book);
        }
        catch (Exception e)
        {
            return NotFound();
        }
    }
    [HttpPost("{id:int}/Edit")]
    //[FromForm]-запрос должен быть собран из формы
    public async Task<IActionResult> Edit([FromRoute] int id,DtoBook dto, CancellationToken ct)
    {
        if(id!=dto.Id) return BadRequest();
        
        if (!ModelState.IsValid ) return View("BookEditView", dto);
        try
        {
            await service.UpdateBook(dto, ct);
            return RedirectToAction(nameof(Index),ct);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
    [HttpPost("{id:int}/Delete")]
    //[FromForm]-запрос должен быть собран из формы
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
    {
            await service.DeleteBook(id, ct);
            return RedirectToAction(nameof(Index),ct);
            
    }
}
