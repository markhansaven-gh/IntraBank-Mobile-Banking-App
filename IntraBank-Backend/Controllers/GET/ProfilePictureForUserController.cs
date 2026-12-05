using IntraBank.Data;
using IntraBank.DTOs.CRUD.ProfilePic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IntraBank.Controllers.GET
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProfilePictureForUserController : ControllerBase
    {
        private readonly IntraBankDbContext _dbContext;

        public ProfilePictureForUserController(
            IntraBankDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet("{userAccountId:guid}")]
        public async Task<IActionResult> Get(Guid userAccountId)
        {

            bool userAccountExists = await _dbContext.UserAccounts
                .AnyAsync(userAccount =>
                    userAccount.UserAccountID == userAccountId);

            if (userAccountExists == false)
            {
                return NotFound(new
                {
                    errorCode = "USER_ACCOUNT_NOT_FOUND",
                    message = $"Couldn't find user account with id of: {userAccountId} from database!"
                });
            }

            ProfilePicDTOs_Read? profilePicture = await
                _dbContext.ProfilePics
                    .AsNoTracking()
                    .Where(profilePic =>
                        profilePic.UserAccountItBelongsToID == userAccountId)
                    .Select(profilePic => new ProfilePicDTOs_Read
                    {
                        ProfilePicID = profilePic.ProfilePicID,
                        UserAccountItBelongsToID =
                            profilePic.UserAccountItBelongsToID,
                        ImageURL = profilePic.ImageURL
                    })
                    .SingleOrDefaultAsync();

            if (profilePicture == null)
            {
                return NotFound(new
                {
                    errorCode = "PROFILE_PICTURE_NOT_FOUND",
                    message = "That user account does not have a profile picture."
                });
            }

            return Ok(profilePicture);
            
        }
    }
}
