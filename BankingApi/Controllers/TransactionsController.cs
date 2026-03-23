using BankingApi.Models;
using BankingApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BankingApi.Controllers
{
    /// <summary>
    /// Banking operation endpoints:
    ///   GET  /api/transactions             — all transactions (admin view)
    ///   GET  /api/transactions/{account}   — history for one account
    ///   POST /api/transactions/deposit     — deposit money
    ///   POST /api/transactions/withdraw    — withdraw money
    ///   POST /api/transactions/transfer    — transfer between accounts
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly BankingService _svc;
        public TransactionsController(BankingService svc) => _svc = svc;

        /// <summary>All transactions across all accounts (admin use).</summary>
        [HttpGet]
        public IActionResult GetAll() => Ok(_svc.GetAllTransactions());

        /// <summary>Transaction history for a specific account.</summary>
        [HttpGet("{accountNumber}")]
        public IActionResult GetHistory(string accountNumber)
            => Ok(_svc.GetTransactionHistory(accountNumber));

        /// <summary>Deposit money into an account.</summary>
        [HttpPost("deposit")]
        public IActionResult Deposit([FromBody] DepositRequest req)
        {
            var r = _svc.Deposit(req.AccountNumber, req.Amount);
            return r.Success ? Ok(r) : BadRequest(r);
        }

        /// <summary>Withdraw money from an account.</summary>
        [HttpPost("withdraw")]
        public IActionResult Withdraw([FromBody] WithdrawRequest req)
        {
            var r = _svc.Withdraw(req.AccountNumber, req.Amount);
            return r.Success ? Ok(r) : BadRequest(r);
        }

        /// <summary>Transfer money between two accounts.</summary>
        [HttpPost("transfer")]
        public IActionResult Transfer([FromBody] TransferRequest req)
        {
            var r = _svc.Transfer(req.FromAccount, req.ToAccount, req.Amount);
            return r.Success ? Ok(r) : BadRequest(r);
        }
    }
}
