using System.ComponentModel.DataAnnotations;

namespace IntraBank.DTOs.CRUD.ProfilePic
{
    public class ProfilePicDTOs_Create
    {
        [Required]
        [MaxLength(2040)]
        public string ImageURL { get; set; } = String.Empty;
    }
}
