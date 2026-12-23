using GameVault.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using GameVault.Models;
using GameVault.Api.Services.Rawg;

namespace GameVault.Api.Controllers
{
    /// <summary>
    /// The library of the logged-in user: games, status and progress log
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class LibraryController(LibraryService libraryService) : ControllerBase
    {
        // The "sub" claim of the token
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new InvalidOperationException("The token has no user id.");

        private ObjectResult ItemNotFound() => Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Library item not found",
            detail: "This item does not exist in your library.");

        private ObjectResult EntryNotFound() => Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Progress entry not found",
            detail: "This entry does not exist in the progress log of this game.");

        // GET api/library
        [HttpGet]
        public async Task<ActionResult<List<LibraryItemDto>>> GetAll(CancellationToken cancellationToken)
        {
            var items = await libraryService.GetLibraryAsync(UserId, cancellationToken);

            return items;
        }

        // GET api/library/5
        [HttpGet("{id:int:min(1)}")]
        public async Task<ActionResult<LibraryItemDto>> Get (int id, CancellationToken cancellationToken)
        {
            var item = await libraryService.GetItemAsync(UserId, id, cancellationToken);

            if(item is null)
            {
                return ItemNotFound();
            }

            return item;
        }

        // POST api/library
        [HttpPost]
        public async Task<ActionResult<LibraryItemDto>> Add(AddLibraryItemRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var item = await libraryService.AddAsync(UserId, request, cancellationToken);

                if(item is null)
                {
                    return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Game not found",
                        detail: $"No game with id {request.GameId} exists on RAWG."
                        );
                }

                return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
            }
            catch(DuplicateLibraryItemException)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Game already in library",
                    detail: $"Game with id {request.GameId} already exists in the library."
                    );
            }
            catch(RawgUnavailableException)
            {
                return Problem(
                    statusCode: StatusCodes.Status503ServiceUnavailable,
                    title: "Game catalogue unavailable",
                    detail: "RAWG Service unreachable.");
            }
        }

        // PUT api/libray/5
        [HttpPut("{id:int:min(1)}")]
        public async Task<ActionResult<LibraryItemDto>> UpdateStatus(int id, UpdateLibraryItemRequest request, CancellationToken cancellationToken)
        {
            var item = await libraryService.UpdateStatusAsync(UserId, id, request, cancellationToken);

            if(item is null)
            {
                return ItemNotFound();
            }

            return item;
        }

        // DELETE api/library/5
        [HttpDelete("{id:int:min(1)}")]
        public async Task<IActionResult> Remove (int id, CancellationToken cancellationToken)
        {
            var removed = await libraryService.RemoveAsync(UserId, id, cancellationToken);

            if (!removed)
            {
                return ItemNotFound();
            }

            return NoContent();
        }

        // GET api/library/5/entries
        [HttpGet("{id:int:min(1)}/entries")]
        public async Task<ActionResult<List<ProgressEntryDto>>> GetEntries(int id, CancellationToken cancellationToken)
        {
            var entries = await libraryService.GetEntriesAsync(UserId, id, cancellationToken);

            if (entries is null)
            {
                return ItemNotFound();
            }

            return entries;
        }

        // POST api/library/5/entries
        [HttpPost("{id:int:min(1)}/entries")]
        public async Task<ActionResult<ProgressEntryDto>> AddEntry(int id, ProgressEntryRequest request, CancellationToken cancellationToken)
        {
            var entry = await libraryService.AddEntryAsync(UserId, id, request, cancellationToken);

            if (entry is null)
            {
                return ItemNotFound();
            }

            // There is no GET for a single entry, so the Location header points to the list
            return CreatedAtAction(nameof(GetEntries), new { id }, entry);
        }

        // PUT api/library/5/entries/8
        [HttpPut("{id:int:min(1)}/entries/{entryId:int:min(1)}")]
        public async Task<ActionResult<ProgressEntryDto>> UpdateEntry(int id, int entryId, ProgressEntryRequest request, CancellationToken cancellationToken)
        {
            var entry = await libraryService.UpdateEntryAsync(UserId, id, entryId, request, cancellationToken);

            if (entry is null)
            {
                return EntryNotFound();
            }

            return entry;
        }

        // DELETE api/library/5/entries/8
        [HttpDelete("{id:int:min(1)}/entries/{entryId:int:min(1)}")]
        public async Task<IActionResult> RemoveEntry(int id, int entryId, CancellationToken cancellationToken)
        {
            var removed = await libraryService.RemoveEntryAsync(UserId, id, entryId, cancellationToken);

            if (!removed)
            {
                return EntryNotFound();
            }

            return NoContent();
        }





    }
}
