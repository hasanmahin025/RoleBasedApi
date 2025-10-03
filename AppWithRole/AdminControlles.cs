using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppWithRole;
[Authorize (Roles = "Admin")]
[Route("api/[controller]")]
[ApiController]
public class AdminControlles : ControllerBase
{
   [HttpGet]
   public IActionResult Get()
   {
      return new OkObjectResult("Admin controlled Successfully");
   }
}