using GameVault.Api.Data;
using GameVault.Api.Services;
using GameVault.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.Api.Controllers
{
    /// <summary>
    /// Handles account creation and login.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(UserManager<ApplicationUser> userManager, TokenService tokenService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName
            };

            var result = await userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                foreach(var error in result.Errors)
                {
                    ModelState.AddModelError(error.Code, error.Description);
                }

                return ValidationProblem(ModelState);
            }

            return Created();
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
        {
            var user = await userManager.FindByEmailAsync(request.Email);

            //Same response for an unknowm email and a wrong password, so callers cannot find out which emails exists
            if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
            {
                return Unauthorized();
            }

            return await tokenService.CreateTokenAsync(user);
        }
    }
}
