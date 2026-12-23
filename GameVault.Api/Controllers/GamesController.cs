using GameVault.Api.Services;
using GameVault.Api.Services.Rawg;
using GameVault.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.Api.Controllers
{
    /// <summary>
    /// Game search and game details
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class GamesController(GameService gameService): ControllerBase
    {
        // GET api/games?search=x
        [HttpGet]
        public async Task<ActionResult<PagedResult<GameDto>>> Search(
            [FromQuery] GameSearchRequest request, 
            CancellationToken cancellationToken)
        {
            try
            {
                return await gameService.SearchAsync(request, cancellationToken);
            }
            catch (RawgUnavailableException)
            {
                return RawgUnavailable();
            }
        }

        // GET api/games/5
        [HttpGet("{id:int:min(1)}")]
        public async Task<ActionResult<GameDto>> Get(int id, CancellationToken cancellationToken)
        {
            try
            {
                var game = await gameService.GetGameAsync(id, cancellationToken);

                if(game is null)
                {
                    return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Game not found",
                        detail: $"No game with id {id} exists on RAWG.");
                }

                return game;
            }
            catch (RawgUnavailableException)
            {
                return RawgUnavailable();
            }
        }

        private ObjectResult RawgUnavailable() => Problem(
            statusCode: StatusCodes.Status503ServiceUnavailable,
            title: "Game catalogue unavailable",
            detail: "RAWG could not be reached. Please try again later.");


        // GET api/games/5/dlcs
        [HttpGet("{id:int:min(1)}/dlcs")]
        public async Task<ActionResult<List<DlcDto>>> GetDlcs(int id, CancellationToken cancellationToken)
        {
            try
            {
                var dlcs = await gameService.GetDlcsAsync(id, cancellationToken);

                if (dlcs is null)
                {
                    return Problem(
                    statusCode: StatusCodes.Status404NotFound,
                     title: "Game not found",
                    detail: $"No game with id {id} exists on RAWG.");
                }

                return dlcs;
  
            }
            catch (RawgUnavailableException)
            {
                return RawgUnavailable();
            }

            
        }
    }

}
