using VaultCore.Data;
using VaultCore.Models;

namespace VaultCore.Interfaces
{
    public interface IAccountService
{
    // الخطوة 1: طلب التحويل وإرسال الكود
    Task<string> RequestTransferAsync(string fromAccNumber, string toPhone, decimal amount);
    
    // الخطوة 2: تنفيذ التحويل بعد التأكد من الكود
    Task<string> ConfirmTransferAsync(string fromAccNumber, string otp);
    
    Task<IEnumerable<Account>> GetUserAccountsAsync(int userId);

    Task<IEnumerable<Transaction>> GetTransactionHistoryAsync(string accountNumber);
}
}