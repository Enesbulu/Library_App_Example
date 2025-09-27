using Entity.Modals;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Repositories.Contracts;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MemberController : ControllerBase
    {
        private readonly IRepositoryManager _repositoryManager;

        public MemberController(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }

        [HttpGet]
        public IActionResult GetAllMember()
        {
            try
            {
                var members = _repositoryManager.Member.GetAllMembers(trackChanges: false).ToList();
                return Ok(members);
            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpGet("{id:int}")]
        public IActionResult GetOneMember([FromRoute(Name = "id")] int id)
        {
            try
            {
                var member = _repositoryManager.Member.GetOneMemberById(id, false);
                if (member is null) return NotFound(); //404

                return Ok(member);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateOneMember([FromBody] Member member)
        {
            try
            {
                if (member is null) return BadRequest("Member object is null"); //400
                _repositoryManager.Member.CreateOneMember(member);
                _repositoryManager.Save();
                return StatusCode(201, member); //201
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateOneMember([FromRoute(Name = "id")] int id, [FromBody] Member member)
        {
            try
            {
                if (member is null) return BadRequest("Member object is null"); //400
                var entity = _repositoryManager.Member.GetOneMemberById(id, false);
                if (entity is null) return NotFound(); //404
                if (id != member.Id) return BadRequest("Id does not match"); //400

                entity.FirstName = member.FirstName;
                entity.LastName = member.LastName;
                entity.Email = member.Email;
                entity.PhoneNumber = member.PhoneNumber;

                _repositoryManager.Save();
                return Ok();
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpDelete("{id:int}")]
        public IActionResult DeleteOneMember([FromRoute(Name = "id")] int id)
        {
            try
            {
                Member member = _repositoryManager.Member.GetOneMemberById(id, false);
                if (member is null) return NotFound(); //404

                _repositoryManager.Member.DeleteOneMember(member);
                _repositoryManager.Save();
                return NoContent(); //204
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPatch("id:int")]
        public IActionResult PartialUpdateOneBook([FromRoute(Name = "id")] int id, [FromBody] JsonPatchDocument<Member> memberPatch)
        {
            try
            {
                Member member = _repositoryManager.Member.GetOneMemberById(id, true);
                if (member is null) return NotFound();
                if (id != member.Id) BadRequest();
                memberPatch.ApplyTo(member);
                _repositoryManager.Member.UpdateOneMember(member);
                return NoContent();
            }
            catch (Exception)
            {

                throw;
            }
        }

    }
}
