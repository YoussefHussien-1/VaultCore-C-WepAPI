using VaultCore.Data;
using FluentValidation;

namespace VaultCore.Validator
{
    public class TransactionValidator : AbstractValidator<Transaction>
    {

        private readonly ApplicationDbContext _context;
        public TransactionValidator(ApplicationDbContext context)
        {
            _context = context;
        }

        private void AmoutValidation()
        {
            RuleFor(am=>am.Amount)
            .NotEmpty().WithMessage("Amount is required.")
            .GreaterThanOrEqualTo(0).WithMessage("negatives numbers is not valid.");
        }

        private void AccountValidator()
        {
            RuleFor(acc=> acc.FromAccountNumber).NotEqual(acc=> acc.ToAccountNumber).WithMessage("You cannot transfer money to the same account.")
            .NotEmpty().WithMessage("transfer account is required");
            RuleFor(acc=> acc.ToAccountNumber).NotEmpty().WithMessage("Receint Account is required ");
        }


    }
}