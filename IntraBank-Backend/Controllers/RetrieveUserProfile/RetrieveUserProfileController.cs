using IntraBank.Data;
using IntraBank.DTOs.RetrieveUserProfile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace IntraBank.Controllers.RetrieveUserProfile
{
    [Authorize]
    [ApiController]
    [Route("api/retrieve-user-profile")]
    public class RetrieveUserProfileController : ControllerBase
    {
        private readonly IntraBankDbContext _dbContext;

        public RetrieveUserProfileController(
            IntraBankDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> RetrieveUserProfile()
        {
            string? userAccountIDClaim = User.Claims
                .FirstOrDefault(claim =>
                    claim.Type == JwtRegisteredClaimNames.Sub ||
                    claim.Type == ClaimTypes.NameIdentifier)
                ?.Value;

            bool userAccountIDIsValid = Guid.TryParse(
                userAccountIDClaim,
                out Guid userAccountID);

            if (userAccountIDIsValid == false)
            {
                return Unauthorized(new
                {
                    errorCode = "USER_ACCOUNT_CLAIM_INVALID",
                    message = "The access token does not contain a valid user account ID."
                });
            }

            // EF Core translates this LINQ query into parameterized SQL,
            // joins the related profile records, and returns one profile DTO.
            RetrieveUserProfileDTO? userProfile = await
                (from userAccount in _dbContext.UserAccounts.AsNoTracking()
                 join customer in _dbContext.Customers.AsNoTracking()
                    on userAccount.CustomerItBelongsToID equals
                    customer.CustomerID
                 join profilePicture in _dbContext.ProfilePics.AsNoTracking()
                    on userAccount.UserAccountID equals
                    profilePicture.UserAccountItBelongsToID
                 where userAccount.UserAccountID == userAccountID
                 select new RetrieveUserProfileDTO
                 {
                     CustomerName = customer.Name,
                     UserAccountLoginName =
                        userAccount.UserAccountLoginName,
                     ImageURL = profilePicture.ImageURL
                 })
                .SingleOrDefaultAsync();

            if (userProfile == null)
            {
                return NotFound(new
                {
                    errorCode = "USER_PROFILE_NOT_FOUND",
                    message = "The user profile could not be found."
                });
            }

            return Ok(userProfile);
        }

    }
}
