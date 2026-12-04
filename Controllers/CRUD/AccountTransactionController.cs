using IntraBank.Data;
using IntraBank.DTOs.CRUD.AccountTransaction;
using IntraBank.Models;
using IntraBank.Services.Validation.AccountTransaction;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IntraBank.Controllers.CRUD
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountTransactionController : ControllerBase
    {
        private readonly IntraBankDbContext _dbContext;
        private readonly TransactionAmountValidationService _transactionAmountValidationService;
        private readonly TransactionDescriptionValidationService _transactionDescriptionValidationService;
        private readonly TransactionTrackingNumberValidationService _transactionTrackingNumberValidationService;

        public AccountTransactionController(
            IntraBankDbContext dbContext,
            TransactionAmountValidationService transactionAmountValidationService,
            TransactionDescriptionValidationService transactionDescriptionValidationService,
            TransactionTrackingNumberValidationService transactionTrackingNumberValidationService)
        {
            _dbContext                                  = dbContext;
            _transactionAmountValidationService         = transactionAmountValidationService;
            _transactionDescriptionValidationService    = transactionDescriptionValidationService;
            _transactionTrackingNumberValidationService = transactionTrackingNumberValidationService;
        }

        // Create
        [HttpPost("{bankAccountItBelongsToGuid:guid}")]
        public async Task<IActionResult> Create(
            Guid bankAccountItBelongsToGuid,
            [FromBody] AccountTransactionDTOs_Create accountTransactionDTOs_Create)
        {
            // Validate the Bank Account It Belongs To
            // (make sure it exists in the database)
            BankAccount? foundBankAccount = await
                _dbContext.BankAccounts.FindAsync(
                    bankAccountItBelongsToGuid);

            if (foundBankAccount == null)
            {
                return NotFound(new
                {
                    errorCode       =   "BANK_ACCOUNT_NOT_FOUND",
                    message         =   $"Couldn't find bank account with id of: " +
                                        $"{bankAccountItBelongsToGuid} from database!"
                });
            }

            // Validate Incoming DTO Data
            bool amountIsValid =
                _transactionAmountValidationService.ValidateAmount(
                    accountTransactionDTOs_Create.Amount);

            if (amountIsValid == false)
            {
                return BadRequest(new
                {
                    errorCode = "TRANSACTION_AMOUNT_INVALID",
                    message = "The transaction amount must be nonzero, use no more than two decimal places, and fit within the database's decimal(18,2) range."
                });
            }

            // Description must be longer than a certain amount, but
            // shorter than a certain amount.
            bool descriptionIsValid =
                _transactionDescriptionValidationService.ValidateTransactionDescription(
                    accountTransactionDTOs_Create.Description);

            if (descriptionIsValid == false)
            {
                return BadRequest(new
                {
                    errorCode = "TRANSACTION_DESCRIPTION_INVALID",
                    message = "The transaction description must contain between 3 and 1020 non-whitespace characters."
                });
            }

            // Validate the tracking number.
            bool trackingNumberIsValid =
                _transactionTrackingNumberValidationService.ValidateTrackingNumber(
                    accountTransactionDTOs_Create.TrackingNumber);

            if (trackingNumberIsValid == false)
            {
                return BadRequest(new
                {
                    errorCode   = "TRANSACTION_TRACKING_NUMBER_INVALID",
                    message     = "The tracking number must be 8 to 255 characters long and contain uppercase letters or numbers separated by hyphens."
                });
            }

            string trimmedTrackingNumber =
                accountTransactionDTOs_Create.TrackingNumber.Trim();

            bool trackingNumberAlreadyExists = await
                _dbContext.AccountTransactions.AnyAsync(
                    (accountTransaction) =>
                        accountTransaction.TrackingNumber == trimmedTrackingNumber);

            if (trackingNumberAlreadyExists)
            {
                return Conflict(new
                {
                    errorCode   = "TRANSACTION_TRACKING_NUMBER_ALREADY_EXISTS",
                    message = "That transaction tracking number is already in use."
                });
            }

            // ------------------------------------------------------------------------

            // Create the Account Transaction
            AccountTransaction newAccountTransaction =
                new AccountTransaction()
                {
                    AccountTransactionID        = Guid.NewGuid(),
                    BankAccountItBelongsToID    = bankAccountItBelongsToGuid,
                    Amount                      = accountTransactionDTOs_Create.Amount,
                    TimeItHappened              = DateTime.UtcNow,
                    Description                 = accountTransactionDTOs_Create.Description.Trim(),
                    TrackingNumber              = trimmedTrackingNumber
                };

            // Add
            _dbContext.AccountTransactions.Add(newAccountTransaction);

            // -----------------------------------------------------------------------

            // Save
            await _dbContext.SaveChangesAsync();

            return Ok(CreateReadDTO(newAccountTransaction));
        }

        // Read
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Read(Guid id)
        {
            AccountTransaction? foundAccountTransaction = await
                _dbContext.AccountTransactions.FindAsync(id);

            if (foundAccountTransaction == null)
            {
                return NotFound(new
                {
                    errorCode   = "TRANSACTION_NOT_FOUND",
                    message     = $"Couldn't find account transaction with id of: {id} from database!"
                });
            }

            return Ok(CreateReadDTO(foundAccountTransaction));
        }

        // Update
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] AccountTransactionDTOs_Update accountTransactionDTOs_Update)
        {

            AccountTransaction? accountTransactionToUpdate = await
                _dbContext.AccountTransactions.FindAsync(id);

            if (accountTransactionToUpdate == null)
            {
                return NotFound(new
                {
                    errorCode = "TRANSACTION_NOT_FOUND",
                    message = $"Couldn't find account transaction with id of: {id} from database!"
                });
            }

            bool amountIsValid = _transactionAmountValidationService.ValidateAmount(
                    accountTransactionDTOs_Update.Amount);

            if (amountIsValid == false)
            {
                return BadRequest(new
                {
                    errorCode       = "TRANSACTION_AMOUNT_INVALID",
                    message         = "The transaction amount must be nonzero, use no more than two decimal places, and fit within the database's decimal(18,2) range."
                });
            }

            bool descriptionIsValid =
                _transactionDescriptionValidationService.ValidateTransactionDescription(
                    accountTransactionDTOs_Update.Description);

            if (descriptionIsValid == false)
            {
                return BadRequest(new
                {
                    errorCode   = "TRANSACTION_DESCRIPTION_INVALID",
                    message     = "The transaction description must contain between 3 and 1020 non-whitespace characters."
                });
            }

            bool trackingNumberIsValid =
                _transactionTrackingNumberValidationService.ValidateTrackingNumber(
                    accountTransactionDTOs_Update.TrackingNumber);

            if (trackingNumberIsValid == false)
            {
                return BadRequest(new
                {
                    errorCode   = "TRANSACTION_TRACKING_NUMBER_INVALID",
                    message     = "The tracking number must be 8 to 255 characters long and contain uppercase letters or numbers separated by hyphens."
                });
            }

            string trimmedTrackingNumber = accountTransactionDTOs_Update.TrackingNumber.Trim();

            bool trackingNumberAlreadyExists = await _dbContext.AccountTransactions.AnyAsync(
                    (accountTransaction) =>
                        accountTransaction.TrackingNumber == trimmedTrackingNumber &&
                        accountTransaction.AccountTransactionID != id);

            if (trackingNumberAlreadyExists)
            {
                return Conflict(new
                {
                    errorCode = "TRANSACTION_TRACKING_NUMBER_ALREADY_EXISTS",
                    message = "That transaction tracking number is already in use."
                });
            }

            accountTransactionToUpdate.Amount           = accountTransactionDTOs_Update.Amount;
            accountTransactionToUpdate.Description      = accountTransactionDTOs_Update.Description.Trim();
            accountTransactionToUpdate.TrackingNumber   = trimmedTrackingNumber;

            await _dbContext.SaveChangesAsync();

            return Ok(CreateReadDTO(accountTransactionToUpdate));
        }

        // Delete
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            AccountTransaction? accountTransactionToDelete = await
                _dbContext.AccountTransactions.FindAsync(id);

            if (accountTransactionToDelete == null)
            {
                return NotFound(new
                {
                    errorCode = "TRANSACTION_NOT_FOUND",
                    message = $"Couldn't find account transaction with id of: {id} from database!"
                });
            }

            AccountTransactionDTOs_Read accountTransactionDTOs_Read =
                CreateReadDTO(accountTransactionToDelete);

            _dbContext.AccountTransactions.Remove(accountTransactionToDelete);
            await _dbContext.SaveChangesAsync();

            return Ok(accountTransactionDTOs_Read);
        }

        private AccountTransactionDTOs_Read CreateReadDTO(
            AccountTransaction accountTransaction)
        {
            return new AccountTransactionDTOs_Read()
            {
                AccountTransactionID        = accountTransaction.AccountTransactionID,
                BankAccountItBelongsToID    = accountTransaction.BankAccountItBelongsToID,
                Amount                      = accountTransaction.Amount,
                TimeItHappened              = accountTransaction.TimeItHappened,
                Description                 = accountTransaction.Description,
                TrackingNumber              = accountTransaction.TrackingNumber
            };
        }

    }
}
