using Microsoft.AspNetCore.Mvc;

namespace Project_Step8.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        [HttpPost("SignIn")]
        public IActionResult SignIn([FromHeader] string userName)
        {
            if(userName != "Vishwa")
            {
                return Unauthorized("Invalid user.");
            }

            string cookie = HttpContext.Request.Cookies[".AspNetCore.Cookies"];

            return Ok(cookie);

            //HttpContext.Request.Headers["CompanyName"] = "Misard";
            //return Ok("Pass the Header as Company Name Misard");
        }
    }
    
}
