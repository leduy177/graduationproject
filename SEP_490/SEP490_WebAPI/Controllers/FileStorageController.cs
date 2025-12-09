using Business.IServices;
using Business.Page;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Model.Models;

namespace SEP490_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileStorageController : ControllerBase
    {
        private readonly IFileStorageServices _services;
        private readonly UserManager<UserAccount> _userManager;
        public FileStorageController(IFileStorageServices services, UserManager<UserAccount> userManager)
        {
            _services = services;
            _userManager = userManager;
        }
        [HttpGet("GetAllDocumentByActivity")]
        [Authorize]
        public async Task<IActionResult> GetAllDocumentByActivity(string? keyword, [FromQuery] Pagination pagination,int id)
        {
            return Ok(await _services.GetAllDoccumentByActivityId(keyword, pagination,id));
        }
        [HttpGet("GetAllDocumentByActivityDetail")]
        [Authorize]
        public async Task<IActionResult> GetAllDocumentByActivityDetail(string? keyword, [FromQuery] Pagination pagination,int id)
        {
            return Ok(await _services.GetAllDoccumentByActivityDetalId(keyword, pagination, id));
        }
    }
}
