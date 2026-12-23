using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("info")]
public class InfoController : ControllerBase
{
    private readonly IAppInfoService _appInfoService;

    public InfoController(IAppInfoService appInfoService)
    {
        _appInfoService = appInfoService;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_appInfoService.GetInfo());
    }
}