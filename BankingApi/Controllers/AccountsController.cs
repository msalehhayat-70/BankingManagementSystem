using BankingApi.Models;
using BankingApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BankingApi.Controllers
{
    /// <summary>
    /// Admin account management endpoints:
    ///   GET    /api/accounts          — get all accounts
    ///   GET    /api/accounts/{number} — get single account
    ///   POST   /api/accounts          — create new account
    ///   DELETE /api/accounts/{number} — delete account
    ///   GET    /api/accounts/balance/total — total bank balance
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AccountsController : ControllerBase
    {
        private readonly BankingService _svc;
        public AccountsController(BankingService svc) => _svc = svc;

        /// <summary>Return all user accounts ordered by name.</summary>
        [HttpGet]
        public IActionResult GetAll() => Ok(_svc.GetAllAccounts());

        /// <summary>Return a single account by account number.</summary>
        [HttpGet("{accountNumber}")]
        public IActionResult GetByNumber(string accountNumber)
        {
            var acc = _svc.GetAccountByNumber(accountNumber);
            return acc == null ? NotFound(new ApiResult(false, "Account not found.")) : Ok(acc);
        }

        /// <summary>Create a new bank account.</summary>
        [HttpPost]
        public IActionResult Create([FromBody] CreateAccountRequest req)
        {
            var result = _svc.CreateAccount(req.Name, req.InitialDeposit, req.PIN);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>Delete an account and all its transactions (cascade).</summary>
        [HttpDelete("{accountNumber}")]
        public IActionResult Delete(string accountNumber)
        {
            var result = _svc.DeleteAccount(accountNumber);
            return result.Success ? Ok(result) : NotFound(result);
        }

        /// <summary>Get total balance across all accounts.</summary>
        [HttpGet("balance/total")]
        public IActionResult TotalBalance() => Ok(_svc.GetTotalBalance());
    }
}
