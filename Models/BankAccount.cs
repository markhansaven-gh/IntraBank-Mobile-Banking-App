using System.ComponentModel.DataAnnotations;

namespace IntraBank.Models
{
    
    public class BankAccount
    {

        [Key]
        public Guid BankAccountID { get; set; }

        public Guid CustomerItBelongsToID { get; set; }

        public DateTime TimeCreated { get; set; } = DateTime.UtcNow;

    }

}