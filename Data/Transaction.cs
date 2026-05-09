using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace VaultCore.Data
{
    public class Transaction
    {
        [Key]
        public int id{get;set;}
        [StringLength(20)]
        public required string FromAccountNumber {get; set;}
        [StringLength(20)]
        public required string ToAccountNumber {get;set;}
        [Range(0.1, double.MaxValue)]
        public decimal Amount{get;set;}
        public DateTime TransferDate{get;set;} = DateTime.Now;
        [StringLength(50)]
        public string Status {get;set;} = "Success";
    }
}