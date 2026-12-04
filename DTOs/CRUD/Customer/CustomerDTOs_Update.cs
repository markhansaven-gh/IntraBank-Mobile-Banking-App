using System.ComponentModel.DataAnnotations;

namespace IntraBank.DTOs.CRUD.Customer
{
    

    public class CustomerDTOs_Update
    {
    
        [Required]
        [MaxLength(255)]
        public string Name { get; set; } = String.Empty;

    }


}
