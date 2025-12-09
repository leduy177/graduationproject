using Business.IServices;
using Business.Page;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Model.Models;

namespace SEP490_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TypeOfActivityController : ControllerBase
    {

        private readonly ITypeActivityServices _services;
        private readonly UserManager<UserAccount> _userManager;
        public TypeOfActivityController(ITypeActivityServices services, UserManager<UserAccount> userManager)
        {
            _services = services;
            _userManager = userManager;
        }
        [HttpGet("GetAllTypeActivityNeedApprove")]

        public async Task<IActionResult> GetAllTypeActivityNeedApprove()
        {
            return Ok(await _services.GetAllTypeActivityNeedApprove());
        }
        [HttpGet("GetAllTypeActivityNotNeedApprove")]

        public async Task<IActionResult> GetAllTypeActivityNotNeedApprove()
        {
            return Ok(await _services.GetAllTypeActivityNotNeedApprove());
        }
        [HttpGet("GetAllTypeGroupActivityNeedApprove")]

        public async Task<IActionResult> GetAllTypeGroupActivityNeedApprove()
        {
            return Ok(await _services.GetAllTypeGroupActivityNeedApprove());
        }

        
    }
}
