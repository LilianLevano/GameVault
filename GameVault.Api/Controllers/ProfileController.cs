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
    public class ProfileController(UserManager<ApplicationUser> userManager, ILogger<ProfileController> logger) : ControllerBase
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

        [HttpPut]
        public async Task<ActionResult<ProfileResponse>> Update(UpdateProfileRequest request)
        {
            var user = await userManager.GetUserAsync(User);

            if(user is null)
            {
                return Unauthorized();
            }

            user.FirstName = request.FirstName;
            user.LastName = request.LastName;

            // The email is also the suer name used to log in, so both always change together
            user.Email = request.Email;
            user.UserName = request.Email;

            //UpdateAsync checks that the new email is not used by another account before saving
            var result = await userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                foreach(var error in result.Errors)
                {
                    if(error.Code == "DuplicateUserName")
                    {
                        continue;
                    }

                    ModelState.AddModelError(error.Code, error.Description);
                }

                return ValidationProblem(ModelState);
            }

            logger.LogInformation("User {UserId} updated their profile", user.Id);

            return new ProfileResponse(user.FirstName, user.LastName, user.Email);
        }
        [HttpPut("password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
        {
            var user = await userManager.GetUserAsync(User);

            if (user is null)
            {
                return Unauthorized();
            }

            // Checks the current password and the password rules, then saves the new password
            var result = await userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(error.Code, error.Description);
                }

                return ValidationProblem(ModelState);
            }

            logger.LogInformation("User {UserId} changed their password", user.Id);

            return NoContent();
        }

    }
}
