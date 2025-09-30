using Entity.Modals;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Repositories.Contracts;
using Services.Concrats;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;

        public BooksController(IServiceManager manager)
        {
            _serviceManager = manager;
        }

        [HttpGet]
        public IActionResult GetAllBooks()
        {
            try
            {
                var books = _serviceManager.BookService.GetAllBooks(trackChanges: false);
                return Ok(books);
            }
            catch (Exception ex)
            {
                // Log the exception (not shown here for brevity)
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error -- " + ex.Message);
            }
        }

        [HttpGet("{id:int}")]
        public IActionResult GetOneBook([FromRoute(Name = "id")] int id)
        {
            try
            {
                var book = _serviceManager.BookService.GetOneBookById(id, false);
                if (book is null) return NotFound(); //404
                return Ok(book);
            }
            catch (Exception ex)
            {

                throw new Exception("Internal server error -- " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateOneBook([FromBody] Book book)
        {
            try
            {
                if (book is null) return BadRequest("Book object is null"); //400   

                _serviceManager.BookService.CreateOneBook(book);

                //return CreatedAtAction("GetOneBook", new { id = book.Id }, book); //201
                return StatusCode(201, book); //201
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateOneBook([FromRoute(Name = "id")] int id, [FromBody] Book book)
        {
            try
            {
                //check book ?
                var entity = _serviceManager.BookService.GetOneBookById(id, true);

                if (entity is null) return NotFound();
                if (id != book.Id) return BadRequest();

                _serviceManager.BookService.UpdateOneBook(id: id, trackChanges: true, book: book);
                return NoContent();
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteOneBook([FromRoute(Name = "id")] int id)
        {
            try
            {
                var entity = _serviceManager.BookService.GetOneBookById(id, false);
                _serviceManager.BookService.DeleteOneBook(id: id, trackChanges: false);
                return NoContent();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPatch("{id:int}")]
        public IActionResult PartiallyUpdateOneBook([FromRoute(Name = "id")] int id, [FromBody] JsonPatchDocument<Book> bookPatch)
        {
            try
            {
                var entity = _serviceManager.BookService.GetOneBookById(id, true);
                bookPatch.ApplyTo(entity);
                _serviceManager.BookService.UpdateOneBook(id: id, book: entity, trackChanges: true);
                return NoContent();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }
}
