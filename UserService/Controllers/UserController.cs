using Microsoft.AspNetCore.Mvc;

namespace UserService.Controllers;

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{

    [HttpGet]
    public IActionResult GetUsers()
    {
        return Ok(new
        {
            service = "User Service",
            users = new[] { "Nikhil", "Rahul", "Amit" }
        });
    }

}