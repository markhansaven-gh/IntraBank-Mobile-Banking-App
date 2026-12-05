using System.ComponentModel.DataAnnotations;

namespace IntraBank.DTOs.Login
{
    
    public class RequestLoginDTO
    {
        
        [Required]
        [MaxLength(255)]
        public string UserAccountLoginName  { get; set; } = String.Empty;
        
        [Required]
        [MaxLength(128)]
        public string PasswordStringNotHashed  { get; set; } = String.Empty;

    }

}