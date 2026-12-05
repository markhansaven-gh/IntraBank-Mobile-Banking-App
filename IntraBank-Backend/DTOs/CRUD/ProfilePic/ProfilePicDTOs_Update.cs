using System.ComponentModel.DataAnnotations;

namespace IntraBank.DTOs.CRUD.ProfilePic
{
    public class ProfilePicDTOs_Update
    {
        [Required]
        [MaxLength(2040)]
        public string ImageURL { get; set; } = String.Empty;
    }
}
