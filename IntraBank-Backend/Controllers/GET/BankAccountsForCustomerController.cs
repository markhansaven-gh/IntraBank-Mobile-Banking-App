using IntraBank.Data;
using IntraBank.DTOs.CRUD.BankAccount;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IntraBank.Controllers.GET
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class BankAccountsForCustomerController : ControllerBase
    {
        private readonly IntraBankDbContext _dbContext;

        public BankAccountsForCustomerController(
            IntraBankDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet("{customerId:guid}")]
        public async Task<IActionResult> Get(Guid customerId)
        {
            
            bool customerExists = await _dbContext.Customers
                .AnyAsync(customer => customer.CustomerID == customerId);

            if (customerExists == false)
            {
                return NotFound(new
                {
                    errorCode = "CUSTOMER_NOT_FOUND",
                    message = $"Couldn't find customer with id of: {customerId} from database!"
                });
            }

            List<BankAccountDTOs_Read> bankAccounts = await
                _dbContext.BankAccounts
                    .AsNoTracking()
                    .Where(bankAccount =>
                        bankAccount.CustomerItBelongsToID == customerId)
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
    }
}
