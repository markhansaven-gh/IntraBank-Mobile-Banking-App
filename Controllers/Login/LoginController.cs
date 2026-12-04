using Microsoft.AspNetCore.Mvc;
using IntraBank.DTOs.Login;
using Microsoft.AspNetCore.Components;
using IntraBank.Data;
using IntraBank.Services.Validation.UserAccount;

namespace IntraBank.Login
{
    
    [ApiController]
    public class LoginController : ControllerBase
    {
        
        // Dependency Injection goes here...

        private readonly IntraBankDbContext _dbContext;
        private readonly PasswordValidationService _passwordValidationService;

        [ApiController]
        [Route("api/[controller]")]
        public LoginController(IntraBankDbContext dbContext
            PasswordValidationService passwordValidationService)
        {
            _dbContext                  = dbContext;
            _passwordValidationService  = passwordValidationService;
        }


        [HttpPost]
        public async Task<IActionResult> RequestLogin(
            [FromBody] RequestLoginDTO requestLoginDTO
        )
        {
            
            // Validate it before checking it. 


            // Check it...


            // If password and username matches the database, 
            // we send back the JWT session token.

            Ok("Logged in here.");

        }


    }


}