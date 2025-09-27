using Entity.Modals;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Repositories.Contracts;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly IRepositoryManager _repositoryManager;

        public AuthorsController(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }

        [HttpGet]
        public IActionResult GetAllAuthors()
        {
            try
            {
                var author = _repositoryManager.Author.GetAllAuthors(trackChanges: false).ToList();
                return Ok(author);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpGet("{id:int}")]
        public IActionResult GetOneAuthor([FromRoute(Name = "id")] int id)
        {
            try
            {
                var author = _repositoryManager.Author.GetOneAuthorById(id, false);
                if (author is null) return NotFound(); //404
                return Ok(author);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateOneAuthor([FromBody] Author author)
        {
            try
            {
                if (author is null) return BadRequest("Author object is null"); //400
                _repositoryManager.Author.CreateOneAuthor(author);
                _repositoryManager.Save();
                return StatusCode(201, author); //201
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateOneAuthor([FromRoute(Name = "id")] int id, [FromBody] Author author)
        {
            try
            {
                var entity = _repositoryManager.Author.GetOneAuthorById(id, true);
                if (entity is null) return NotFound();
                if (id != author.Id) return BadRequest();

                entity.FirstName = author.FirstName;
                entity.LastName = author.LastName;
                entity.Biography = author.Biography;
                entity.BirthDate = author.BirthDate;
                entity.Books = author.Books;
                _repositoryManager.Save();
                return Ok();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteOneAuthor([FromRoute(Name = "id")] int id)
        {
            try
            {
                var author = _repositoryManager.Author.GetOneAuthorById(id, true);
                if (author is null) return NotFound();
                _repositoryManager.Author.DeleteOneAuthor(author);
                _repositoryManager.Save();
                return NoContent();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPatch("{id:int}")]
        public IActionResult PartialUpdateOneAuthor([FromRoute(Name = "id")] int id, [FromBody] JsonPatchDocument<Author> authorPatch)
        {
            try
            {
                var entity = _repositoryManager.Author.GetOneAuthorById(id, true);
                if (entity is null) return NotFound();
                authorPatch.ApplyTo(entity);
                _repositoryManager.Author.Update(entity);
                return NoContent();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
