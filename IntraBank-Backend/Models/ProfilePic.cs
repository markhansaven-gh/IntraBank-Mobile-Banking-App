using System.ComponentModel.DataAnnotations;

namespace IntraBank.Models
{
    
    public class ProfilePic
    {

        [Key]
        public Guid ProfilePicID { get; set; }

        public Guid UserAccountItBelongsToID { get; set; }

        [Required]
        [MaxLength(2040)]
        public string ImageURL { get; set; } = String.Empty;

    }

}