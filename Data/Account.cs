using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VaultCore.Models
{
    public class Account
    {
        public int Id { get; set; }

        [Required, StringLength(20)]
        public string AccountNumber { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Balance { get; set; }

        // ربط الحساب باليوزر
        public int UserId { get; set; }
        public User? User { get; set; }
    }
}