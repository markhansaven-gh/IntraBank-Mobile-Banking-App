using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using IntraBank.DTOs.Login;
using IntraBank.Data;
using IntraBank.Services.Hashing;
using IntraBank.JWT.Services;
using Microsoft.EntityFrameworkCore;
using IntraBank.Models;


namespace IntraBank.Controllers.Login
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        
        // Dependency Injection goes here...

        private readonly IntraBankDbContext _dbContext;
        private readonly PasswordHashingService _passwordHashingService;
        private readonly JWTService _jwtService;

        
        public LoginController(IntraBankDbContext dbContext,
            PasswordHashingService passwordHashingService,
            JWTService jwtService)
        {
            _dbContext                  = dbContext;
            _passwordHashingService     = passwordHashingService;
            _jwtService                 = jwtService;
        }


        // Request 
        [HttpPost]
        public async Task<IActionResult> RequestLogin(
            [FromBody] RequestLoginDTO requestLoginDTO
        )
        {
            
            // [ApiController] automatically validates RequestLoginDTO before
            // this action executes. Invalid requests receive 400 Bad Request.


            // First Step: Check it against database.
                // AsNoTracking()           - EF Core will not track changes.
                // SingleOrDefaultAsync()   - Returns the one matching user account,
                                        //      or null if no match exists. 
                                        //      It throws if multiple matches exist.
            UserAccount? foundUserAccount 
                = await _dbContext.UserAccounts
                            .AsNoTracking()
                            .SingleOrDefaultAsync(userAccount =>
                            userAccount.UserAccountLoginName == requestLoginDTO.UserAccountLoginName);

            if (foundUserAccount == null)
            {
                return Unauthorized("Invalid login name or password.");
            }

            // Verify the password:
            bool passwordIsCorrect = _passwordHashingService.VerifyPassword(
                foundUserAccount,
                requestLoginDTO.PasswordStringNotHashed
            );

            if (passwordIsCorrect == false)
            {
                return Unauthorized("Invalid login name or password.");
            }

            // Generate JWT token
            ResponseLoginDTO responseLoginDTO = _jwtService.GenerateToken(foundUserAccount);

            // Return the response as the loginDTO:
            return Ok(responseLoginDTO);

        }


        // After receiving a JWT from the login endpoint, we can paste it 
            // into...
            // Postman's Authorization tab using the Bearer Token type.
        [Authorize]
        [HttpGet("authorized-test")]
        public IActionResult AuthorizedTest()
        {
            return Ok(
                "Your JWT is valid. You reached a protected endpoint.");
        }


    }


}
