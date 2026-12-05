using System;
using System.ComponentModel.DataAnnotations;

namespace IntraBank.Models
{

    public class Customer { 

        [Key]
        public Guid CustomerID { get; set; }

        [Required]
        [MaxLength(255)]
        public string Name { get; set; } = String.Empty;

        public DateTime TimeCreated { get; set; } = DateTime.UtcNow;

        

    }

}