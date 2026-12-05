using IntraBank.Data;
using IntraBank.DTOs.CRUD.ProfilePic;
using IntraBank.Models;
using IntraBank.Services.Validation.ProfilePic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IntraBank.Controllers.CRUD
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfilePicController : ControllerBase
    {
        private readonly IntraBankDbContext _dbContext;
        private readonly ProfilePicValidationService _profilePicValidationService;

        public ProfilePicController(
            IntraBankDbContext dbContext,
            ProfilePicValidationService profilePicValidationService)
        {
            _dbContext = dbContext;
            _profilePicValidationService = profilePicValidationService;
        }

        // Create: Post
        [HttpPost("{idOfUserAccountItBelongsTo:guid}")]
        public async Task<IActionResult> Create(
            Guid idOfUserAccountItBelongsTo,
            [FromBody] ProfilePicDTOs_Create profilePicDTOs_Create)
        {
            UserAccount? foundUserAccount = await _dbContext.UserAccounts.FindAsync(
                    idOfUserAccountItBelongsTo);

            if (foundUserAccount == null)
            {
                return NotFound($"Couldn't find user account with id of: {idOfUserAccountItBelongsTo} from database!");
            }

            bool userAccountAlreadyHasProfilePic = await _dbContext.ProfilePics.AnyAsync((profilePic) =>
                    profilePic.UserAccountItBelongsToID == idOfUserAccountItBelongsTo);

            if (userAccountAlreadyHasProfilePic)
            {
                return Conflict("That user account already has a profile picture.");
            }

            ProfilePicValidationResult profilePicValidationResult = 
                    _profilePicValidationService.ValidateProfilePic(
                    profilePicDTOs_Create.ImageURL);

            if (profilePicValidationResult.IsValid == false)
            {
                return ProfilePicValidationError(profilePicValidationResult);
            }

            ProfilePic newProfilePic = new ProfilePic()
            {
                ProfilePicID                = Guid.NewGuid(),
                UserAccountItBelongsToID    = idOfUserAccountItBelongsTo,
                ImageURL                    = profilePicDTOs_Create.ImageURL.Trim()
            };

            _dbContext.ProfilePics.Add(newProfilePic);
            await _dbContext.SaveChangesAsync();

            return Ok(CreateReadDTO(newProfilePic));
        }

        // Read: Get
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Read(Guid id)
        {
            ProfilePic? foundProfilePic = await _dbContext.ProfilePics.FindAsync(id);

            if (foundProfilePic == null)
            {
                return NotFound($"Couldn't find profile picture with id of: {id} from database!");
            }

            return Ok(CreateReadDTO(foundProfilePic));
        }

        // Update: Put
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] ProfilePicDTOs_Update profilePicDTOs_Update)
        {
            ProfilePic? profilePicToUpdate = await _dbContext.ProfilePics.FindAsync(id);

            if (profilePicToUpdate == null)
            {
                return NotFound($"Couldn't find profile picture with id of: {id} from database!");
            }

            ProfilePicValidationResult profilePicValidationResult =
                _profilePicValidationService.ValidateProfilePic(profilePicDTOs_Update.ImageURL);

            if (profilePicValidationResult.IsValid == false)
            {
                return ProfilePicValidationError(profilePicValidationResult);
            }

            profilePicToUpdate.ImageURL = profilePicDTOs_Update.ImageURL.Trim();

            await _dbContext.SaveChangesAsync();

            return Ok(CreateReadDTO(profilePicToUpdate));
        }

        // Delete: Delete
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            ProfilePic? profilePicToDelete = await _dbContext.ProfilePics.FindAsync(id);

            if (profilePicToDelete == null)
            {
                return NotFound($"Couldn't find profile picture with id of: {id} from database!");
            }

            ProfilePicDTOs_Read profilePicDTOs_Read = CreateReadDTO(profilePicToDelete);

            _dbContext.ProfilePics.Remove(profilePicToDelete);
            await _dbContext.SaveChangesAsync();

            return Ok(profilePicDTOs_Read);
        }

        private BadRequestObjectResult ProfilePicValidationError(
            ProfilePicValidationResult profilePicValidationResult)
        {
            return BadRequest(new
            {
                errorCode = profilePicValidationResult.ErrorCode,
                message = profilePicValidationResult.ErrorMessage
            });
        }

        private ProfilePicDTOs_Read CreateReadDTO(ProfilePic profilePic)
        {
            return new ProfilePicDTOs_Read()
            {
                ProfilePicID                = profilePic.ProfilePicID,
                UserAccountItBelongsToID    = profilePic.UserAccountItBelongsToID,
                ImageURL                    = profilePic.ImageURL
            };
        }
    }
}
