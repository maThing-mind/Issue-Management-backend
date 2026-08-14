using Microsoft.AspNetCore.Mvc;
using WexaGraphApi.Services;

namespace WexaGraphApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CognoDbController : ControllerBase
{
    private readonly CognoDbService _cognoDbService;

    public CognoDbController(CognoDbService cognoDbService)
    {
        _cognoDbService = cognoDbService;
    }

    [HttpGet("test")]
    public async Task<IActionResult> TestConnection()
    {
        var result = await _cognoDbService.TestConnectionAsync();

        return Ok(new
        {
            message = result
        });
    }
}