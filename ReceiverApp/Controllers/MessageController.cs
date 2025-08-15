using Microsoft.AspNetCore.Mvc;

namespace ReceiverApp.Controllers;

[ApiController]
[Route("[controller]")]
public class MessageController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        Console.WriteLine("--> HTTP request received.");
        return Ok("Success using HTTP");
    }
}