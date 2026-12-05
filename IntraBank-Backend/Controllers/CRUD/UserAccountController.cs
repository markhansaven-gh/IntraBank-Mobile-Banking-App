using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using IntraBank.Models;
using IntraBank.Data;
using IntraBank.DTOs.CRUD.UserAccount;
using IntraBank.Services.Validation.UserAccount;
using IntraBank.Services.Hashing;

namespace IntraBank.Controllers.CRUD
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class UserAccountController : ControllerBase
    {
        
        // Dependency Injection of services here...

        private readonly IntraBankDbContext _dbContext;
        private readonly PasswordValidationService _passwordValidationService;
        private readonly PasswordHashingService _passwordHashingService;

        public UserAccountController(IntraBankDbContext dbContext,
                PasswordValidationService passwordValidationService,
                PasswordHashingService passwordHashingService)
        {
            _dbContext                  = dbContext;
            _passwordValidationService  = passwordValidationService;
            _passwordHashingService     = passwordHashingService;
        }

        // Create: Post
        [HttpPost("{idOfCustomerItBelongsTo:guid}")]
        public async Task<IActionResult> Create(
            Guid idOfCustomerItBelongsTo,
            [FromBody] UserAccountDTOs_Create userAccountDTOs_Create)
        {

            // Validate the idofcustomeritbelongsto that just came
            // in. This customer must exist!
            Customer? foundCustomer = await _dbContext.Customers.FindAsync(idOfCustomerItBelongsTo);
            if (foundCustomer == null)
            {
                return NotFound($"To create a user account, you need a valid customer guid, but EF Core can't find the customer associated with the id: {idOfCustomerItBelongsTo}. It is most likely missing from the database!");
            }

            bool customerAlreadyHasUserAccount = await _dbContext.UserAccounts.AnyAsync((userAccount) =>
                    userAccount.CustomerItBelongsToID == idOfCustomerItBelongsTo);

            if (customerAlreadyHasUserAccount)
            {
                return Conflict("That customer already has a user account.");
            }

            bool loginNameAlreadyExists = await _dbContext.UserAccounts.AnyAsync((userAccount) =>
                    userAccount.UserAccountLoginName == userAccountDTOs_Create.UserAccountLoginName);

            if (loginNameAlreadyExists)
            {
                return Conflict("That user account login name is already in use.");
            }

            string nonHashedPasswordStr = userAccountDTOs_Create.PasswordStringNotHashed;

            // Next, validate the password. 
            // Do NOT just send the bool back here in the future, possibly we 
            // need an enum that tells us exactly what's wrong with the password!
            bool passwordIsValid = _passwordValidationService.PasswordIsValid(nonHashedPasswordStr);
            if (passwordIsValid == false)
            {
                return BadRequest(
                    "The password must be 8 to 128 characters long and " +
                    "contain an uppercase letter, a lowercase letter, " +
                    "a number, and a special character."
                    );
            }

            // Now hash the password:
            string hashedPassword = _passwordHashingService.HashPassword(nonHashedPasswordStr);

            UserAccount newUserAccount = new UserAccount()
            {
                UserAccountID           = Guid.NewGuid(),
                CustomerItBelongsToID   = idOfCustomerItBelongsTo,
                PasswordHash            = hashedPassword,
                UserAccountLoginName    = userAccountDTOs_Create.UserAccountLoginName
            };

            _dbContext.UserAccounts.Add(newUserAccount);
            await _dbContext.SaveChangesAsync();

            return Ok(new
            {
                newUserAccount.UserAccountID,
                newUserAccount.CustomerItBelongsToID,
                newUserAccount.UserAccountLoginName
            });

        }

        // Read: Get
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Read(Guid id)
        {
            UserAccount? foundUserAccount = await _dbContext.UserAccounts.FindAsync(id);

            if (foundUserAccount == null)
            {
                return NotFound($"Couldn't get user account with id of: {id} from database!");
            }

            UserAccountDTOs_Read userAccountDTOs_Read =
                new UserAccountDTOs_Read()
                {
                    UserAccountID           = foundUserAccount.UserAccountID,
                    CustomerItBelongsToID   = foundUserAccount.CustomerItBelongsToID,
                    UserAccountLoginName    = foundUserAccount.UserAccountLoginName
                };

            return Ok(userAccountDTOs_Read);

        }

        // Update: Put
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, 
            [FromBody] UserAccountDTOs_Update userAccountDTOs_Update)
        {
            UserAccount? userAccountToUpdate = await _dbContext.UserAccounts.FindAsync(id);

            if (userAccountToUpdate == null)
            {
                return NotFound($"Couldn't find user account with id of: {id} from database!");
            }

            bool loginNameAlreadyExists = await _dbContext.UserAccounts.AnyAsync((userAccount) =>
                    userAccount.UserAccountLoginName == userAccountDTOs_Update.UserAccountLoginName &&
                    userAccount.UserAccountID != id);

            if (loginNameAlreadyExists)
            {
                return Conflict("That user account login name is already in use.");
            }

            bool passwordIsValid = _passwordValidationService.PasswordIsValid(
                    userAccountDTOs_Update.PasswordStringNotHashed
                    );

            if (passwordIsValid == false)
            {
                return BadRequest(
                    "The password must be 8 to 128 characters long and " +
                    "contain an uppercase letter, a lowercase letter, " +
                    "a number, and a special character.");
            }

            string hashedPassword = _passwordHashingService.HashPassword(
                userAccountDTOs_Update.PasswordStringNotHashed
                );

            userAccountToUpdate.UserAccountLoginName    = userAccountDTOs_Update.UserAccountLoginName;
            userAccountToUpdate.PasswordHash            = hashedPassword;

            await _dbContext.SaveChangesAsync();

            UserAccountDTOs_Read userAccountDTOs_Read =
                new UserAccountDTOs_Read()
                {
                    UserAccountID = userAccountToUpdate.UserAccountID,
                    CustomerItBelongsToID = userAccountToUpdate.CustomerItBelongsToID,
                    UserAccountLoginName = userAccountToUpdate.UserAccountLoginName
                };

            return Ok(userAccountDTOs_Read);

        }

        // Delete: Delete
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            UserAccount? userAccountToDelete = await _dbContext.UserAccounts.FindAsync(id);

            if (userAccountToDelete == null)
            {
                return NotFound($"Couldn't find user account with id of: {id} from database!");
            }

            UserAccountDTOs_Read userAccountDTOs_Read =
                new UserAccountDTOs_Read()
                {
                    UserAccountID = userAccountToDelete.UserAccountID,
                    CustomerItBelongsToID = userAccountToDelete.CustomerItBelongsToID,
                    UserAccountLoginName = userAccountToDelete.UserAccountLoginName
                };

            _dbContext.UserAccounts.Remove(userAccountToDelete);

            await _dbContext.SaveChangesAsync();

            return Ok(userAccountDTOs_Read);

        }

    }

}
