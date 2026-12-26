using GameVault.Api.Services;
using GameVault.Api.Services.Rawg;
using GameVault.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GameVault.Api.Controllers
{
    /// <summary>
    /// The wishlist of the logged-in user
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class WishlistController(WishlistService wishlistService) : ControllerBase
    {
        // the "sub" claim of the token
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("The token has no user id.");

        private ObjectResult ItemNotFound() => Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Wishlist item not found",
            detail: "This item does not exist on your wishlist.");

        // GET api/wishlist
        [HttpGet]
        public async Task<ActionResult<List<WishlistItemDto>>> GetAll(CancellationToken cancellationToken)
        {
            var items = await wishlistService.GetWishlistAsync(UserId, cancellationToken);
            return items;
        }

        // GET api/wishlist/5
        [HttpGet("{id:int:min(1)}")]
        public async Task<ActionResult<WishlistItemDto>> Get(int id, CancellationToken cancellationToken)
        {
            var item = await wishlistService.GetItemAsync(UserId, id, cancellationToken);

            if(item is null)
            {
                return ItemNotFound();
            }

            return item;
        }

        // POST api/wishlist
        [HttpPost]
        public async Task<ActionResult<WishlistItemDto>> Add(AddWishlistItemRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var item = await wishlistService.AddAsync(UserId, request, cancellationToken);

                if(item is null)
                {
                    return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Game not found",
                        detail: $"No game with id {request.GameId} exists on RAWG");
                }

                return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
            }
            catch (DuplicateWishlistItemException)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Game already on wishlist",
                    detail: $"Game with id {request.GameId} is already on your wishlist.");
            }
            catch (DuplicateLibraryItemException)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Game already in library",
                    detail: $"You already have the game with id {request.GameId} in your library.");
            }
            catch (RawgUnavailableException)
            {
                return Problem(
                    statusCode: StatusCodes.Status503ServiceUnavailable,
                    title: "Game catalogue unavailable",
                    detail: "RAWG Service unreachable.");
            }
        }

        // DELETE api/wishlist/5
        [HttpDelete("{id:int:min(1)}")]
        public async Task<IActionResult> Remove(int id, CancellationToken cancellationToken)
        {
            var removed = await wishlistService.RemoveAsync(UserId, id, cancellationToken);

            if (!removed)
            {
                return ItemNotFound();
            }

            return NoContent();
        }
    }
}
