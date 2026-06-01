using Microsoft.AspNetCore.Mvc;

namespace asp_net_api_key_demo.Controller;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAllUsers()
    {
        return Ok(new { message = "Yey! mock users retrieval success!" });
    }

    [HttpPost]
    public IActionResult CreateUser()
    {
        // This needs mock API Key which is handled by a middleware
        return Ok(new { message = "Yey! mock user successfully created!" });
    }
}