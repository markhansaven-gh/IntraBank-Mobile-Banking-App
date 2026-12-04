using System.ComponentModel.DataAnnotations;

namespace IntraBank.DTOs.CRUD.Customer
{
    

    public class CustomerDTOs_Create
    {
    
        [Required]
        [MaxLength(255)]
        public string Name { get; set; } = String.Empty;

    }


}
