using Microsoft.AspNetCore.Mvc;
using IntraBank.DTOs.Login;
using IntraBank.Data;
using IntraBank.Services.Validation.UserAccount;
using IntraBank.Services.Hashing;

namespace IntraBank.Controllers.Login
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        
        // Dependency Injection goes here...

        private readonly IntraBankDbContext _dbContext;
        private readonly PasswordValidationService _passwordValidationService;
        private readonly PasswordHashingService _passwordHashingService;

        
        public LoginController(IntraBankDbContext dbContext,
            PasswordValidationService passwordValidationService,
            PasswordHashingService passwordHashingService)
        {
            _dbContext                  = dbContext;
            _passwordValidationService  = passwordValidationService;
            _passwordHashingService     = passwordHashingService;
        }


        [HttpPost]
        public async Task<IActionResult> RequestLogin(
            [FromBody] RequestLoginDTO requestLoginDTO
        )
        {
            
            // Validate it before checking it. 
            

            // Check it against database.


            // Generate JWT token


            // return JWT token response DTO.


            return Ok("Logged in here.");

        }


    }


}
