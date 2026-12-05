using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace IntraBank.Models
{
    
    public class AccountTransaction
    {
        
        [Key]
        public Guid AccountTransactionID { get; set; }

        public Guid BankAccountItBelongsToID { get; set; }

        [Precision(18,2)]
        public decimal Amount { get; set; } 

        public DateTime TimeItHappened { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(1020)]
        public string Description { get; set; } = String.Empty;

        [Required]
        [MaxLength(255)]
        public string TrackingNumber { get; set; } = String.Empty;

    }

}