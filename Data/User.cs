using System.ComponentModel.DataAnnotations;

namespace VaultCore.Models
{
    public class User
    {
        public int Id { get; set; }
        
        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, Phone]
        public string PhoneNumber { get; set; } = string.Empty; // ده اللي هنحول بيه (Instapay style)

        [Required, StringLength(14)]
        public string NationalId { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // علاقة 1 لـ كتير (اليوزر ممكن يفتح كذا حساب)
        public List<Account> Accounts { get; set; } = new();
    }
}