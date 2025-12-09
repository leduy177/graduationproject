using Business.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SEP490_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GroupController : ControllerBase
    {
        private readonly IGroupServices _services;
        public GroupController(IGroupServices services)
        {
            _services = services;
        }
        [HttpGet("GetAllGroupIsActiveOfClub/{id}")]

        public async Task<IActionResult> GetAllGroupIsActiveOfClub([FromRoute] int id)
        {
            return Ok(await _services.GetAllGroupActiveOfClub(id));
        }
    }
}
