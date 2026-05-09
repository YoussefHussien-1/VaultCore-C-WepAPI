using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using VaultCore.Data;
using VaultCore.Models;

namespace VaultCore.Validator
{
    public class UserValidator : AbstractValidator<User>
    {
        private readonly ApplicationDbContext _context;

        public UserValidator(ApplicationDbContext context)
        {
            _context = context;
            FullNameValidation();
            EmailValidation();
            PhoneNumberValidation();
        }

        private void FullNameValidation()
        {
            RuleFor(x=> x.FullName)
            .NotEmpty().WithMessage("You forget to write you full name.")
            .MinimumLength(10).WithMessage("Full name must be at least 10 characters long.")
            .Must(name => name.All(c=> char.IsLetter(c) || c == ' '))
            .WithMessage("Full name it must be only letters");
        }
        private void EmailValidation()
        {
            RuleFor(x=> x.Email)
            .EmailAddress().WithMessage("Invalid email format")
            .NotEmpty().WithMessage("Email must not be empty.")
            .MinimumLength(5).WithMessage("Email must be rat least 5 charachters long")
            .MustAsync(BeUniqueEmail)
            .WithMessage("This email already exists");
        }

        private void PhoneNumberValidation()
        {
            RuleFor(x=>x.PhoneNumber)
            .NotEmpty().WithMessage("Phone Number must not be empty.")
            .Length(11).WithMessage("Phone Number must be 11 digits")
            .Must(BeValidEgyptPhonePrefix).WithMessage("Phone number must start with 010, 011, 012, or 015.")
            .MustAsync(BeUniquePhoneNumber).WithMessage("This phone number already exists");
            
        }
        


        private static readonly HashSet<string> EgyptianPhonePrefix = new() {"010", "011", "012", "015"};
        private  bool BeValidEgyptPhonePrefix(string phone)
        {
            if(string.IsNullOrWhiteSpace(phone) || phone.Length < 11) return false;
            if(!phone.All(char.IsDigit)) return false;

            return EgyptianPhonePrefix.Contains(phone[..3]);
        }

        private async Task<bool> BeUniquePhoneNumber(string phone, CancellationToken ct)
        {
            return !await _context.Users.AnyAsync(p=> p.PhoneNumber == phone,ct);
        }

        private async Task<bool> BeUniqueEmail(string email, CancellationToken ct)
        {
            return !await _context.Users.AnyAsync(e=> e.Email == email,ct);
        }

        
    }
}