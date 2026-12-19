using Microsoft.AspNetCore.Mvc;
namespace backend.Controllers;

// create a hello world controller as API controller
[ApiController]
[Route("api/[controller]")]         
public class HelloWorldController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Hello, World!");
    }
}