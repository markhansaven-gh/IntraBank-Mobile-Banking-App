

// WARNING!!!!


// For this small test app, we are creating 
//  with this controller the Customer, then their UserAccount, 
//  then their ProfilePic. 

// In a real banking application, customer onboarding would normally
//  be a separate process. Account registration would then connect the
//  new UserAccount to an existing Customer record.


using IntraBank.Data;
using IntraBank.DTOs.CreateUserAccount;
using IntraBank.Models;
using IntraBank.Services.Hashing;
using IntraBank.Services.Validation.UserAccount;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IntraBank.Controllers.CreateUserAccount
{
    [ApiController]
    [Route("api/create-account")]
    public class UserAccountCreationController : ControllerBase
    {
        private readonly IntraBankDbContext _dbContext;
        private readonly PasswordValidationService _passwordValidationService;
        private readonly PasswordHashingService _passwordHashingService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public UserAccountCreationController(
            IntraBankDbContext dbContext,
            PasswordValidationService passwordValidationService,
            PasswordHashingService passwordHashingService,
            IWebHostEnvironment webHostEnvironment)
        {
            _dbContext = dbContext;
            _passwordValidationService = passwordValidationService;
            _passwordHashingService = passwordHashingService;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpPost]
        public async Task<IActionResult> CreateUserAccount(
            [FromBody] UserAccountCreationDTO userAccountCreationDTO)
        {
            string customerName     = userAccountCreationDTO.CustomerName.Trim();
            string loginName        = userAccountCreationDTO.UserAccountLoginName.Trim();
            string password         = userAccountCreationDTO.PasswordStringNotHashed;

            if (String.IsNullOrWhiteSpace(customerName))
            {
                return BadRequest("A customer name is required.");
            }

            bool loginNameAlreadyExists = await
                _dbContext.UserAccounts.AnyAsync(userAccount =>
                    userAccount.UserAccountLoginName == loginName);

            if (loginNameAlreadyExists)
            {
                return Conflict("That user account login name is already in use.");
            }

            if (_passwordValidationService.PasswordIsValid(password) == false)
            {
                return BadRequest(
                    "The password must be 8 to 128 characters long and " +
                    "contain an uppercase letter, a lowercase letter, " +
                    "a number, and a special character.");
            }

            string webRootPath = _webHostEnvironment.WebRootPath;

            if (String.IsNullOrWhiteSpace(webRootPath))
            {
                webRootPath = Path.Combine(
                    _webHostEnvironment.ContentRootPath,
                    "wwwroot");
            }

            string profileImagesDirectory = Path.Combine(
                webRootPath,
                "profile-images");

            string[] profilePictureFiles = Directory.GetFiles(
                profileImagesDirectory,
                "*.webp");

            if (profilePictureFiles.Length == 0)
            {
                return Problem(
                    detail: "No profile pictures are available for account creation.",
                    statusCode: StatusCodes.Status500InternalServerError);
            }

            string selectedProfilePictureFile = profilePictureFiles[
                Random.Shared.Next(profilePictureFiles.Length)];
            string selectedProfilePictureURL =
                $"/profile-images/{Path.GetFileName(selectedProfilePictureFile)}";

            Guid customerID = Guid.NewGuid();
            Guid userAccountID = Guid.NewGuid();

            Customer newCustomer = new Customer
            {
                CustomerID = customerID,
                Name = customerName,
                TimeCreated = DateTime.UtcNow
            };

            UserAccount newUserAccount = new UserAccount
            {
                UserAccountID = userAccountID,
                CustomerItBelongsToID = customerID,
                UserAccountLoginName = loginName,
                PasswordHash = _passwordHashingService.HashPassword(password)
            };

            ProfilePic newProfilePicture = new ProfilePic
            {
                ProfilePicID = Guid.NewGuid(),
                UserAccountItBelongsToID = userAccountID,
                ImageURL = selectedProfilePictureURL
            };

            _dbContext.AddRange(
                newCustomer,
                newUserAccount,
                newProfilePicture);

            await _dbContext.SaveChangesAsync();

            return Ok(new
            {
                newCustomer.CustomerID,
                CustomerName = newCustomer.Name,
                newUserAccount.UserAccountID,
                newUserAccount.UserAccountLoginName,
                newProfilePicture.ProfilePicID,
                newProfilePicture.ImageURL
            });
        }
    }
}
