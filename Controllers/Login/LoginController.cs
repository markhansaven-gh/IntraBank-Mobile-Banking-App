using Microsoft.AspNetCore.Mvc;
using IntraBank.DTOs.Login;
using IntraBank.Data;
using IntraBank.Services.Validation.UserAccount;

namespace IntraBank.Controllers.Login
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        
        // Dependency Injection goes here...

        private readonly IntraBankDbContext _dbContext;
        private readonly PasswordValidationService _passwordValidationService;

        
        public LoginController(IntraBankDbContext dbContext,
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


            // Check it against database.


            // Generate JWT token


            // return JWT token response DTO.


            return Ok("Logged in here.");

        }


    }


}
