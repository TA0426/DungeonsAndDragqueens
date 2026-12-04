using TerminallyOnlineRpg.Core;
using TerminallyOnlineRpg.WebApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TerminallyOnlineRpg.WebApi.Controllers;

[ApiController]
[Route("/[controller]")]
[Authorize]
public class StoreArmorsController(CharacterService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<StoreArmor>>> Get() => Ok(await service.GetArmorsAsync());
}
