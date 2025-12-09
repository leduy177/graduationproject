using AutoMapper;
using Business.DTOs.Club;
using Business.IServices;
using Business.Page;
using Business.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Model.Models;

namespace SEP490_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClubController : ControllerBase
    {
        private readonly IClubServices _services;
        private readonly UserManager<UserAccount> _userManager;
        public ClubController(IClubServices services, UserManager<UserAccount> userManager)
        {
            _services = services;
            _userManager = userManager;
        }
        [HttpGet("GetAllClub")]

        public async Task<IActionResult> GetAllClub(string? keyword, [FromQuery] Pagination pagination)
        {
            return Ok(await _services.GetAllPaging(keyword,  pagination));
        }
        [HttpGet("GetAllClubIsActive")]

        public async Task<IActionResult> GetAllClubIsActive(string? keyword, [FromQuery] Pagination pagination)
        {
            return Ok(await _services.GetAllActiveClubPaging( keyword, pagination));
        }
        [HttpGet("GetInformationOfClub/{id}")]

        public async Task<IActionResult> GetInformation([FromRoute] int id)
        {
            return Ok(await _services.GetClubInformationById(id));
        }

        [HttpGet("GetCountIsActiveClubOfUser")]
        [Authorize]
        public async Task<IActionResult> GetCountIsActiveClubOfUser()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized("Không xác định được người dùng hiện tại");
            }

            var result = await _services.CountOfActiveClubsByUserId(user);
            return Ok(new { message = result });
        }
        //DUYLV
        [HttpGet("GetMyClubs")]
        [Authorize]
        public async Task<IActionResult> GetMyClubs([FromServices] IMapper mapper)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized(new { message = "Không xác định được người dùng hiện tại." });

            var clubsWithRoles = await _services.GetClubsByUserWithRole(user);

            var clubDtos = clubsWithRoles.Select(cr =>
            {
                var dto = mapper.Map<ClubMemberDTO>(cr.Club);
                dto.RoleInClub = cr.Role;
                return dto;
            });

            return Ok(clubDtos);
        }

    }
}

