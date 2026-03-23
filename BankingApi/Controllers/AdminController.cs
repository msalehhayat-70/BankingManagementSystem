using BankingApi.Models;
using BankingApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BankingApi.Controllers
{
    /// <summary>
    /// Admin self-management endpoints:
    ///   POST /api/admin/register           — register a new admin
    ///   PUT  /api/admin/username           — update admin username
    ///   PUT  /api/admin/password           — update admin password
    ///   PUT  /api/admin/user/name          — update user display name
    ///   PUT  /api/admin/user/pin           — change user PIN
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly BankingService _svc;
        public AdminController(BankingService svc) => _svc = svc;

        /// <summary>Register a brand-new admin account.</summary>
        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterAdminRequest req)
        {
            var r = _svc.RegisterAdmin(req.Username, req.Password, req.FullName);
            return r.Success ? Ok(r) : BadRequest(r);
        }

        /// <summary>Update an admin's username.</summary>
        [HttpPut("username")]
        public IActionResult UpdateUsername([FromBody] UpdateUsernameRequest req)
        {
            var r = _svc.UpdateAdminUsername(req.AdminId, req.NewUsername);
            return r.Success ? Ok(r) : BadRequest(r);
        }

        /// <summary>Update an admin's password (requires current password).</summary>
        [HttpPut("password")]
        public IActionResult UpdatePassword([FromBody] UpdateAdminPasswordRequest req)
        {
            var r = _svc.UpdateAdminPassword(req.AdminId, req.CurrentPassword, req.NewPassword);
            return r.Success ? Ok(r) : BadRequest(r);
        }

        /// <summary>Update a user's display name.</summary>
        [HttpPut("user/name")]
        public IActionResult UpdateUserName([FromBody] UpdateUserNameRequest req)
        {
            var r = _svc.UpdateUserName(req.AccountNumber, req.NewName);
            return r.Success ? Ok(r) : BadRequest(r);
        }

        /// <summary>Change a user's PIN (requires current PIN).</summary>
        [HttpPut("user/pin")]
        public IActionResult UpdateUserPIN([FromBody] UpdateUserPINRequest req)
        {
            var r = _svc.UpdateUserPIN(req.AccountNumber, req.CurrentPIN, req.NewPIN);
            return r.Success ? Ok(r) : BadRequest(r);
        }
    }
}
