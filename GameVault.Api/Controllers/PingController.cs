using GameVault.Models;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.Api.Controllers;

/// <summary>
/// Health-check endpoint used to verify that clients can reach the API.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PingController : ControllerBase
{
    [HttpGet]
    public ActionResult<PingResponse> Get() =>
        new PingResponse("GameVault API is running", DateTime.UtcNow);
}