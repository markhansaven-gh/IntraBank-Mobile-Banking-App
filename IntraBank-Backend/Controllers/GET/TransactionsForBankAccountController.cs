using IntraBank.Data;
using IntraBank.DTOs.CRUD.AccountTransaction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IntraBank.Controllers.GET
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsForBankAccountController : ControllerBase
    {

        private readonly IntraBankDbContext _dbContext;

        public TransactionsForBankAccountController(
            IntraBankDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet("{bankAccountId:guid}")]
        public async Task<IActionResult> Get(Guid bankAccountId)
        {
            bool bankAccountExists = await _dbContext.BankAccounts
                .AnyAsync(bankAccount =>
                    bankAccount.BankAccountID == bankAccountId);

            if (bankAccountExists == false)
            {
                return NotFound(new
                {
                    errorCode = "BANK_ACCOUNT_NOT_FOUND",
                    message = $"Couldn't find bank account with id of: {bankAccountId} from database!"
                });
            }

            List<AccountTransactionDTOs_Read> transactions = await
                _dbContext.AccountTransactions
                    .AsNoTracking()
                    .Where(transaction =>
                        transaction.BankAccountItBelongsToID == bankAccountId)
                    .OrderByDescending(transaction =>
                        transaction.TimeItHappened)
                    .Select(transaction =>
                        new AccountTransactionDTOs_Read
                        {
                            AccountTransactionID =
                                transaction.AccountTransactionID,
                            BankAccountItBelongsToID =
                                transaction.BankAccountItBelongsToID,
                            Amount = transaction.Amount,
                            TimeItHappened = transaction.TimeItHappened,
                            Description = transaction.Description,
                            TrackingNumber = transaction.TrackingNumber
                        })
                    .ToListAsync();

            return Ok(transactions);
            
        }
    }
}
