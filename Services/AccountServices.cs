using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using VaultCore.Data;
using VaultCore.Interfaces;
using VaultCore.Models;

namespace VaultCore.Services
{
    public record TransferSession(string FromAcc, string ToPhone, decimal Amount, string OTP);

    public class AccountService : IAccountService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly INotificationService _notificationService;

        public AccountService(ApplicationDbContext context, INotificationService notificationService, IMemoryCache cache)
        {
            _context = context;
            _notificationService = notificationService;
            _cache = cache;
        }

        // --- الخطوة 1: طلب التحويل (إرسال الـ OTP) ---
        public async Task<string> RequestTransferAsync(string fromAccNumber, string toPhone, decimal amount)
        {
            var fromAcc = await _context.Accounts.Include(a => a.User)
                .FirstOrDefaultAsync(a => a.AccountNumber == fromAccNumber);
            
            if (fromAcc == null) return "Account not found.";
            if (fromAcc.Balance < amount) return "Insufficient funds.";

            var otp = await _notificationService.GenerateOTPAsync();

            var session = new TransferSession(fromAccNumber, toPhone, amount, otp);
            _cache.Set(fromAccNumber, session, TimeSpan.FromMinutes(5));

            await _notificationService.SendEmailAsync(fromAcc.User.Email, "Transfer OTP", $"Your code: {otp}");

            return "OTP_Sent";
        }

        // --- الخطوة 2: تأكيد الكود وإتمام التحويل ---
        public async Task<string> ConfirmTransferAsync(string fromAccNumber, string userOtp)
        {
            if (!_cache.TryGetValue(fromAccNumber, out TransferSession session)) 
                return "Session expired.";

            if (session.OTP != userOtp) 
                return "Invalid OTP.";

            return await ExecuteTransferAsync(session.FromAcc, session.ToPhone, session.Amount);
        }



        // --- ميثود داخلية (Private) لمنع تكرار الكود (DRY Principle) ---
        private async Task<string> ExecuteTransferAsync(string fromAccNumber, string toPhone, decimal amount)
        {
            using var dbTransaction = await _context.Database.BeginTransactionAsync();
            try 
            {
                var fromAcc = await _context.Accounts.Include(a => a.User)
                    .FirstOrDefaultAsync(a => a.AccountNumber == fromAccNumber);
                
                var toAcc = await _context.Accounts.Include(a => a.User)
                    .FirstOrDefaultAsync(u => u.User.PhoneNumber == toPhone);

                var transaction = new Transaction
                {
                    FromAccountNumber = fromAccNumber,
                    ToAccountNumber = toAcc.AccountNumber,
                    Amount = amount,
                    TransferDate = DateTime.Now,
                    Status = "Success"
                };

                _context.Transactions.Add(transaction);

                if (fromAcc == null || toAcc == null) return "Error in account details.";
                if (fromAcc.Balance < amount) return "Insufficient funds.";

                fromAcc.Balance -= amount;
                toAcc.Balance += amount;

                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                _cache.Remove(fromAccNumber);

                await _notificationService.SendEmailAsync(fromAcc.User.Email, "Success", $"Sent {amount} EGP to {toAcc.User.FullName}");
                await _notificationService.SendEmailAsync(toAcc.User.Email, "Received", $"Received {amount} EGP from {fromAcc.User.FullName}");
                
                return "Success";
            }
            catch (Exception ex)
            {
                await dbTransaction.RollbackAsync();
                return $"Error: {ex.Message}";
            }
        }

        public async Task<IEnumerable<Transaction>> GetTransactionHistoryAsync(string accountNumber)
        {
            return await _context.Transactions.Where(t=> t.FromAccountNumber == accountNumber || t.ToAccountNumber == accountNumber).OrderByDescending(t=> t.TransferDate).ToListAsync();
        }


        public async Task<IEnumerable<Account>> GetUserAccountsAsync(int userId)
        {
            return await _context.Accounts.Where(a => a.UserId == userId).ToListAsync();
        }

        
    }
}