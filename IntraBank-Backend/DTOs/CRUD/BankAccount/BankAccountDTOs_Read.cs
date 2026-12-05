using System.Text.Json.Serialization;
using BankAccountModel = IntraBank.Models.BankAccount;

namespace IntraBank.DTOs.CRUD.BankAccount
{
    public class BankAccountDTOs_Read
    {
        public Guid BankAccountID { get; set; }

        public Guid CustomerItBelongsToID { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public BankAccountModel.BankAccountType bankAccountType { get; set; }

        public DateTime TimeCreated { get; set; }
    }
}
