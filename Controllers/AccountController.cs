using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VaultCore.Data;
using VaultCore.Interfaces;
using VaultCore.Services;

namespace VaultCore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class AccountsController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountsController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpPost("request-transfer")]
        public async Task<IActionResult> RequestTransfer(string fromAcc, string toPhone, decimal amount)
        {
            var result = await _accountService.RequestTransferAsync(fromAcc, toPhone, amount);
            if (result == "OTP_Sent") return Ok("OTP has been sent to your email.");
            return BadRequest(result);
        }

        [HttpPost("confirm-transfer")]
        public async Task<IActionResult> ConfirmTransfer(string fromAcc, string otp)
        {
            var result = await _accountService.ConfirmTransferAsync(fromAcc, otp);
            if (result == "Success") return Ok("Transfer complete!");
            return BadRequest(result);
        }

        [HttpGet("Transaction Details")]

        public async Task<IActionResult> GetTransaction(string accountNumber)
        {
            var history = await _accountService.GetTransactionHistoryAsync(accountNumber);
            return Ok(history);
        }
    }
}