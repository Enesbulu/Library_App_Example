using Entity.Modals;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Services.Concrats;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;

        public AuthorsController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        [HttpGet]
        public IActionResult GetAllAuthors()
        {
            try
            {
                var author = _serviceManager.AuthorService.GetAllAuthors(trackChanges: false);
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
                var author = _serviceManager.AuthorService.GetOneAuthorById(id, false);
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
                _serviceManager.AuthorService.CreateOneAuthor(author);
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
                var entity = _serviceManager.AuthorService.GetOneAuthorById(id, true);
                _serviceManager.AuthorService.UpdateOneAuthor(id, author, true);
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
                var author = _serviceManager.AuthorService.GetOneAuthorById(id, true);
                _serviceManager.AuthorService.DeleteOneAuthor(id: id, trackChanges: true);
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
                var entity = _serviceManager.AuthorService.GetOneAuthorById(id, true);
                if (entity is null) return NotFound();
                authorPatch.ApplyTo(entity);
                _serviceManager.AuthorService.UpdateOneAuthor(id: id, author: entity, trackChanges: true);
                return NoContent();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
