using Entity.Modals;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Repositories.Contracts;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IRepositoryManager _repositoryManager;

        public BooksController(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }

        [HttpGet]
        public IActionResult GetAllBooks()
        {
            try
            {
                var books = _repositoryManager.Book.GetAllBooks(trackChanges: false).ToList();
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
                var book = _repositoryManager.Book.GetOneBookById(id, false);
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
                _repositoryManager.Book.CreateOneBook(book);
                _repositoryManager.Save();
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
                var entity = _repositoryManager.Book.GetOneBookById(id, true);
                if (entity is null) return NotFound();
                if (id != book.Id) return BadRequest();
                entity.Title = book.Title;
                entity.Stok = book.Stok;
                entity.Author = book.Author;
                entity.AuthorId = book.AuthorId;
                entity.Stok = book.Stok;
                entity.AvabilableStock = book.AvabilableStock;
                entity.Isbn = book.Isbn;

                _repositoryManager.Save();
                return Ok();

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
                var entity = _repositoryManager.Book.GetOneBookById(id, false);
                if (entity is null) return NotFound();
                _repositoryManager.Book.Delete(entity);
                _repositoryManager.Save();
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
                var entity = _repositoryManager.Book.GetOneBookById(id, true);
                if (entity is null) { return NotFound(); }
                bookPatch.ApplyTo(entity);
                _repositoryManager.Book.Update(entity);
                return NoContent();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }
}
