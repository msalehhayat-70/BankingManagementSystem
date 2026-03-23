using BankingApi.Models;
using BankingApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BankingApi.Controllers
{
    /// <summary>
    /// POST /api/auth/admin  — verify admin credentials
    /// POST /api/auth/user   — verify user account number + PIN
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly BankingService _svc;
        public AuthController(BankingService svc) => _svc = svc;

        /// <summary>Admin login. Returns admin details on success.</summary>
        [HttpPost("admin")]
        public IActionResult AdminLogin([FromBody] LoginRequest req)
        {
            var admin = _svc.AuthenticateAdmin(req.Username, req.Password);
            if (admin == null)
                return Unauthorized(new ApiResult(false, "Invalid username or password."));
            return Ok(new { Success = true, Admin = new AdminDto(admin.Id, admin.Username, admin.FullName) });
        }

        /// <summary>User login. Returns user details on success.</summary>
        [HttpPost("user")]
        public IActionResult UserLogin([FromBody] UserLoginRequest req)
        {
            var user = _svc.AuthenticateUser(req.AccountNumber, req.PIN);
            if (user == null)
                return Unauthorized(new ApiResult(false, "Invalid account number or PIN."));
            return Ok(new { Success = true, User = new UserDto(user.Id, user.AccountNumber, user.Name, user.Balance, user.CreatedAt) });
        }
    }
}
