using System.ComponentModel.DataAnnotations;

namespace IntraBank.DTOs.CRUD.UserAccount
{
    
    public class UserAccountDTOs_Create
    {
        
        [Required]
        [MaxLength(255)]
        public string UserAccountLoginName { get; set; } = String.Empty;

        [Required]
        [MaxLength(510)]
        public string PasswordStringNotHashed { get; set; } = String.Empty;

    }

}
