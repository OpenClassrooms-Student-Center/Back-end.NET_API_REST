using Microsoft.AspNetCore.Mvc;
using Projet_7.Web.Models;
using Projet_7.Core.Interfaces;

namespace Projet_7.Web.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly IAuthService _authService;
        public LoginController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var isValid = await _authService.ValidateCredentialsAsync(model.UserName, model.Password);
            if (!isValid)
                return Unauthorized();

            var user = await _authService.GetUserByUsernameAsync(model.UserName);
            if (user == null)
                return Unauthorized();

            var token = await _authService.GenerateJwtTokenAsync(user);
            return Ok(new { token });
        }
    }
}