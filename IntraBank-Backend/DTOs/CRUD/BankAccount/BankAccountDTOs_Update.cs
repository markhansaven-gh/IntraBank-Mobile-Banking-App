using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using BankAccountModel = IntraBank.Models.BankAccount;

namespace IntraBank.DTOs.CRUD.BankAccount
{
    public class BankAccountDTOs_Update
    {
        [Required]
        [EnumDataType(typeof(BankAccountModel.BankAccountType))]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public BankAccountModel.BankAccountType? bankAccountType { get; set; }
    }
}
