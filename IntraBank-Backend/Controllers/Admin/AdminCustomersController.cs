using IntraBank.Data;
using IntraBank.DTOs.Admin;
using IntraBank.DTOs.CRUD.AccountTransaction;
using IntraBank.DTOs.CRUD.BankAccount;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IntraBank.Controllers.Admin
{
    [ApiController]
    [Route("api/admin")]
    public class AdminCustomersController : ControllerBase
    {
        private readonly IntraBankDbContext _dbContext;

        public AdminCustomersController(IntraBankDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet("customers")]
        public async Task<ActionResult<List<AdminCustomerDTO>>> RetrieveCustomers()
        {
            List<AdminCustomerDTO> customers = await
                (from customer in _dbContext.Customers.AsNoTracking()
                 join userAccount in _dbContext.UserAccounts.AsNoTracking()
                    on customer.CustomerID equals userAccount.CustomerItBelongsToID
                    into userAccounts
                 from userAccount in userAccounts.DefaultIfEmpty()
                 orderby customer.Name
                 select new AdminCustomerDTO
                 {
                     CustomerID = customer.CustomerID,
                     CustomerName = customer.Name,
                     CustomerTimeCreated = customer.TimeCreated,
                     UserAccountID = userAccount == null
                        ? null
                        : userAccount.UserAccountID,
                     UserAccountLoginName = userAccount == null
                        ? null
                        : userAccount.UserAccountLoginName
                 })
                .ToListAsync();

            return Ok(customers);
        }

        [HttpGet("customers/{customerID:guid}/bank-accounts")]
        public async Task<IActionResult> RetrieveBankAccounts(Guid customerID)
        {
            bool customerExists = await _dbContext.Customers.AnyAsync(
                customer => customer.CustomerID == customerID);

            if (customerExists == false)
            {
                return NotFound(new
                {
                    errorCode = "CUSTOMER_NOT_FOUND",
                    message = "The selected customer could not be found."
                });
            }

            List<BankAccountDTOs_Read> bankAccounts = await
                _dbContext.BankAccounts
                    .AsNoTracking()
                    .Where(bankAccount =>
                        bankAccount.CustomerItBelongsToID == customerID)
                    .OrderBy(bankAccount => bankAccount.TimeCreated)
                    .Select(bankAccount => new BankAccountDTOs_Read
                    {
                        BankAccountID = bankAccount.BankAccountID,
                        CustomerItBelongsToID =
                            bankAccount.CustomerItBelongsToID,
                        bankAccountType = bankAccount.bankAccountType,
                        TimeCreated = bankAccount.TimeCreated
                    })
                    .ToListAsync();

            return Ok(bankAccounts);
        }

        [HttpGet("bank-accounts/{bankAccountID:guid}/transactions")]
        public async Task<IActionResult> RetrieveTransactions(
            Guid bankAccountID)
        {
            bool bankAccountExists = await _dbContext.BankAccounts.AnyAsync(
                bankAccount => bankAccount.BankAccountID == bankAccountID);

            if (bankAccountExists == false)
            {
                return NotFound(new
                {
                    errorCode = "BANK_ACCOUNT_NOT_FOUND",
                    message = "The selected bank account could not be found."
                });
            }

            List<AccountTransactionDTOs_Read> transactions = await
                _dbContext.AccountTransactions
                    .AsNoTracking()
                    .Where(transaction =>
                        transaction.BankAccountItBelongsToID == bankAccountID)
                    .OrderByDescending(transaction =>
                        transaction.TimeItHappened)
                    .Select(transaction => new AccountTransactionDTOs_Read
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
