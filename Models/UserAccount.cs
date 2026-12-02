using System.ComponentModel.DataAnnotations;

namespace IntraBank.Models
{

    public class UserAccount { 

        [Key]
        public Guid UserAccountID { get; set; }

        public Guid CustomerItBelongsToID { get; set; }

        [Required]
        [MaxLength(255)]
        public string UserAccountLoginName { get; set; } = String.Empty;

        [Required]
        [MaxLength(510)]
        public string PasswordHash { get; set; } = string.Empty;

    }

}