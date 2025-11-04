using DatingApp.BLL.Interfaces;
using DatingApp.DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DatingApp.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ErrorController : ControllerBase
    {
        private readonly IUserService _userService;

        public ErrorController(IUserService userService)
        {
            _userService = userService;
        }

        [Authorize]
        [HttpGet("auth")]
        public ActionResult<string> GetAuth()
        {
            return "Secret text";
        }

        [HttpGet("not-found")]
        public async Task<ActionResult<User>> GetNotFound()
        {
            var thing = await _userService.GetUserByIdAsync(-1);
            if (thing == null)
                return NotFound();

            return thing;
        }

        [HttpGet("server-error")]
        public async Task<ActionResult<User>> GetServerError()
        {
            var thing = await _userService.GetUserByIdAsync(-1) ?? throw new Exception("A bad thing happened");

            return thing;
        }

        [HttpGet("bad-request")]
        public ActionResult<string> GetBadRequest()
        {
            return BadRequest("This is bad request");
        }
    }
}
