using GameVault.Api.Data;
using GameVault.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.Api.Controllers
{
    /// <summary>
    /// Gives the logged-in user access to their own profile.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProfileController(UserManager<ApplicationUser> userManager) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ProfileResponse>> Get()
        {
            var user = await userManager.GetUserAsync(User);

            // The token can still be valid, but the user might have been deleted in the meantime
            if(user is null)
            {
                return Unauthorized();
            }

            return new ProfileResponse(user.FirstName, user.LastName, user.Email!);
        }
    }
}
