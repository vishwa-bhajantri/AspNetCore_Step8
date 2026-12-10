using Microsoft.AspNetCore.Mvc;

namespace Project_Step8.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BankingController : ControllerBase
    {
        [HttpGet("GetAccountBalance")]
        public IActionResult GetAccountBalance()
        {
            var isAuthention = HttpContext.User.Identity.IsAuthenticated;

            if (isAuthention)
            {
                return Ok(new
                {
                    AccountHolder = User.Identity.Name,
                    AccountNumber = "123456789",
                    Balance = 1000.00
                });
            }
            else
            {
                return Unauthorized("User is not authenticated.");
            }
        }

        [HttpGet("GetTransactionHistory")]
        public IActionResult GetTransactionHistory()
        {
            if (HttpContext.User.Identity.IsAuthenticated != true)
            {
                return Unauthorized("User is not authenticated.");
            }

            return Ok(new[]
            {
                    new { TrasactionId = 101, Type = "Credit", Amount = 500.00 },
                    new { TrasactionId = 102, Type = "Debit", Amount = -200.00 },
                    new { TrasactionId = 103, Type = "Credit", Amount = 300.00 }
            });
        }

        [HttpGet("GetBankInformation")]
        public IActionResult GetBankInformation()
        {
            return Ok(new
            {
                BankName = "ABC Bank",
                Branch = "Main Street",
                IFSC = "ABC123456"
            });
        }

        [HttpGet("GetUserClaims")]
        public IActionResult GetUserClaims()
        {
            if (HttpContext.User.Identity.IsAuthenticated != true)
            {
                return Unauthorized("User is not authenticated.");
            }

            var claims = HttpContext.User.Claims.Select(c => new { c.Type, c.Value }).ToList();
            return Ok(claims);
        }
    }
}
