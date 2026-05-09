using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using VaultCore.Data;
using VaultCore.Models;

namespace VaultCore.Validator
{
    
    public class AccountValidator : AbstractValidator<Account>
    {
        private readonly ApplicationDbContext _context;
        public AccountValidator(ApplicationDbContext context)
        {
            _context = context;
            BalanceValidator();
            AccountNumberValidator();
            UserIdCheckIsNotEmpty();
        }
        private void BalanceValidator()
        {
            RuleFor(balance=> balance.Balance)
            .GreaterThanOrEqualTo(0);
        }

        private void AccountNumberValidator()
        {
            RuleFor(accNo=> accNo.AccountNumber)
            .NotEmpty().WithMessage("Account Number is required")
            .MustAsync(BeUniqueAccountNumber).WithMessage("Account number is already exist.")
            .Must(BeDigiteAccountNumber).WithMessage("Account number must be 20 digits only.");
        }

        private void UserIdCheckIsNotEmpty()
        {
            RuleFor(acc=> acc.UserId).NotEqual(0);
        }

        private bool BeDigiteAccountNumber(string accno)
        {
            return !(string.IsNullOrWhiteSpace(accno) || accno.Length < 20 || !accno.All(char.IsDigit));
        }

        private async Task<bool> BeUniqueAccountNumber(string accountnumber, CancellationToken ct)
        {
            return !await _context.Accounts.AnyAsync(accNo=> accNo.AccountNumber == accountnumber, ct);
        }
    }

}