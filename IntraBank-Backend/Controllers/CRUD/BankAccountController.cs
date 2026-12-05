using IntraBank.Data;
using IntraBank.DTOs.CRUD.BankAccount;
using IntraBank.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IntraBank.Controllers.CRUD
{
    [Route("api/[controller]")]
    [ApiController]
    public class BankAccountController : ControllerBase
    {
        private readonly IntraBankDbContext _dbContext;

        public BankAccountController(IntraBankDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Create: Post
        [HttpPost("{idOfCustomerItBelongsTo:guid}")]
        public async Task<IActionResult> Create(
            Guid idOfCustomerItBelongsTo,
            [FromBody] BankAccountDTOs_Create bankAccountDTOs_Create)
        {
            Customer? foundCustomer = await _dbContext.Customers.FindAsync(
                idOfCustomerItBelongsTo);

            if (foundCustomer == null)
            {
                return NotFound($"Couldn't find customer with id of: {idOfCustomerItBelongsTo} from database!");
            }

            if (BankAccountTypeIsValid(bankAccountDTOs_Create.bankAccountType) == false)
            {
                return BankAccountTypeValidationError();
            }

            BankAccount newBankAccount = new BankAccount()
            {
                BankAccountID = Guid.NewGuid(),
                CustomerItBelongsToID = idOfCustomerItBelongsTo,
                bankAccountType = bankAccountDTOs_Create.bankAccountType!.Value,
                TimeCreated = DateTime.UtcNow
            };

            _dbContext.BankAccounts.Add(newBankAccount);
            await _dbContext.SaveChangesAsync();

            return Ok(CreateReadDTO(newBankAccount));
        }

        // Read: Get
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Read(Guid id)
        {
            BankAccount? foundBankAccount = await _dbContext.BankAccounts.FindAsync(id);

            if (foundBankAccount == null)
            {
                return NotFound($"Couldn't find bank account with id of: {id} from database!");
            }

            return Ok(CreateReadDTO(foundBankAccount));
        }

        // Update: Put
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] BankAccountDTOs_Update bankAccountDTOs_Update)
        {
            BankAccount? bankAccountToUpdate = await _dbContext.BankAccounts.FindAsync(id);

            if (bankAccountToUpdate == null)
            {
                return NotFound($"Couldn't find bank account with id of: {id} from database!");
            }

            if (BankAccountTypeIsValid(bankAccountDTOs_Update.bankAccountType) == false)
            {
                return BankAccountTypeValidationError();
            }

            bankAccountToUpdate.bankAccountType = bankAccountDTOs_Update.bankAccountType!.Value;

            await _dbContext.SaveChangesAsync();

            return Ok(CreateReadDTO(bankAccountToUpdate));
        }

        // Delete: Delete
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            BankAccount? bankAccountToDelete = await
                _dbContext.BankAccounts.FindAsync(id);

            if (bankAccountToDelete == null)
            {
                return NotFound($"Couldn't find bank account with id of: {id} from database!");
            }

            bool bankAccountHasTransactions = await _dbContext.AccountTransactions.AnyAsync(
                (accountTransaction) => accountTransaction.BankAccountItBelongsToID == id);

            if (bankAccountHasTransactions)
            {
                return Conflict(new
                {
                    errorCode = "BANK_ACCOUNT_HAS_TRANSACTIONS",
                    message = "A bank account with transaction history cannot be deleted."
                });
            }

            BankAccountDTOs_Read bankAccountDTOs_Read = CreateReadDTO(bankAccountToDelete);

            _dbContext.BankAccounts.Remove(bankAccountToDelete);
            await _dbContext.SaveChangesAsync();

            return Ok(bankAccountDTOs_Read);
        }

        private bool BankAccountTypeIsValid(
            BankAccount.BankAccountType? bankAccountType)
        {
            return bankAccountType.HasValue &&
                Enum.IsDefined(bankAccountType.Value);
        }

        private BadRequestObjectResult BankAccountTypeValidationError()
        {
            return BadRequest(new
            {
                errorCode = "BANK_ACCOUNT_TYPE_INVALID",
                message = "The bank account type must be Checking or Savings."
            });
        }

        private BankAccountDTOs_Read CreateReadDTO(
            BankAccount bankAccount)
        {
            return new BankAccountDTOs_Read()
            {
                BankAccountID = bankAccount.BankAccountID,
                CustomerItBelongsToID = bankAccount.CustomerItBelongsToID,
                bankAccountType = bankAccount.bankAccountType,
                TimeCreated = bankAccount.TimeCreated
            };
        }
    }
}
