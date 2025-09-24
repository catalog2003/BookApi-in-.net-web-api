using BookApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BookApi.Models;

namespace BookApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly BookService _bookservice;

        public BookController(BookService bookService)
        {
            _bookservice = bookService;
        }

        [HttpGet]
        public ActionResult<List<Book>> GetAll()
        { 
        return Ok(_bookservice.GetAll());
        
        }

        [HttpGet("{id}")]
        public ActionResult<Book> GetById(int id)
        { 
        var book = _bookservice.GetById(id);
        if(book == null) return NotFound();
            return Ok(book);
        }

        [HttpPost]
        public ActionResult<Book> Create (Book book)
        {
            _bookservice.Add(book);
            return CreatedAtAction(nameof(GetById), new {id = book.Id}, book);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Book updatedbook)
        {
            var success = _bookservice.Update(id, updatedbook);
            if (!success) return NotFound();
            return NoContent();

        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _bookservice.Delete(id);
            if(!success) return NotFound();
            return NoContent();

        }

 }
}
