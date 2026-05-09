using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VaultCore.Data;
using VaultCore.Models;
using VaultCore.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace VaultCore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class UserController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly INotificationService _notificationService; // أضفنا الـ Service هنا

        public UserController(ApplicationDbContext context, INotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult> GetUsers()
        {
            var users = _context.Set<User>().ToListAsync();
            return Ok(users);
        }
        [HttpPost("Register")]
        public async Task<ActionResult> CreateUser(User user)
        {
            if(await _context.Users.AnyAsync(u=> u.Email == user.Email ||  u.PhoneNumber == user.PhoneNumber ))
            {
                return BadRequest("User with this phone or email already exists.");
            }

            user.Id = 0;
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            

            var newAccount = new Account
            {
                AccountNumber = "ACC-" + new Random().Next(100000, 999999).ToString(),
                Balance = 1000,
                UserId = user.Id
            };


            _context.Accounts.Add(newAccount);
            await _context.SaveChangesAsync();



            string welcomeBody = $@"
            <h1>Welcome to VaultCore, {user.FullName}!</h1>
            <p>Thank you for choosing our platform. We are thrilled to have you with us.</p>
            <p>Your new account number is: <b>{newAccount.AccountNumber}</b></p>
            <p>We have added a <b>1000 EGP</b> welcome bonus to your balance. Enjoy!</p>
            <br>
            <p>Best Regards,<br>VaultCore Team</p>";


            await _notificationService.SendEmailAsync(user.Email, "Welcome to the Family!", welcomeBody);


            return Ok(new { 
                Message = "Registration successful! Check your email for your account details.",
                AccountNum = newAccount.AccountNumber 
            });

        }
    }
}