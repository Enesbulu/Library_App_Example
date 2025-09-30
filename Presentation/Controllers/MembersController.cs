using Entity.Modals;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Services.Concrats;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;

        public MembersController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        [HttpGet]
        public IActionResult GetAllMember()
        {
            try
            {
                var members = _serviceManager.MemberService.GetAllMembers(trackChanges: false);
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
                var member = _serviceManager.MemberService.GetOneMemberById(id, false);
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
                _serviceManager.MemberService.CreateOneMember(member);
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
                var entity = _serviceManager.MemberService.GetOneMemberById(id, false);
                _serviceManager.MemberService.UpdateOneMember(id, member, true);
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
                Member member = _serviceManager.MemberService.GetOneMemberById(id, false);

                _serviceManager.MemberService.DeleteOneMember(id,true);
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
                Member member = _serviceManager.MemberService.GetOneMemberById(id, true);
                if (member is null) return NotFound();
                if (id != member.Id) BadRequest();
                memberPatch.ApplyTo(member);
                _serviceManager.MemberService.UpdateOneMember(id,member,true);
                return NoContent();
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
