using Microsoft.AspNetCore.Mvc;

namespace ExceptionHandlingDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet("divide")]
        public IActionResult DivideByZero()
        {
            int x = 10;
            int y = 0;
            int result = x / y; // Throws an exception
            return Ok(result);
        }
    }
}
