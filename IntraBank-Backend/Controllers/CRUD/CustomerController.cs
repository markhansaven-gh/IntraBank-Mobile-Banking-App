using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using IntraBank.DTOs.CRUD.Customer;
using IntraBank.Models;
using IntraBank.Data;

namespace IntraBank.Controllers.CRUD
{
    
    // Keep the existing URL stable even though the controller is singular.
    [Route("api/Customers")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        
        // Dependency Injection of services here...

        private readonly IntraBankDbContext _dbContext;

        public CustomerController(IntraBankDbContext dbContext) // < - and here
        {
            _dbContext = dbContext;
        }

        // Create: Post
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CustomerDTOs_Create customerDTOs_Create)
        {
            Customer newCustomer = new Customer()
            {
                CustomerID          = Guid.NewGuid(),
                Name                = customerDTOs_Create.Name,
                TimeCreated         = DateTime.UtcNow
            };

            _dbContext.Customers.Add(newCustomer);
            await _dbContext.SaveChangesAsync();

            return Ok(newCustomer);

        }

        // Read: Get
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Read(Guid id)
        {
            
            Customer? foundCustomer = await _dbContext.Customers.FindAsync(id);

            if (foundCustomer == null)
            {
                return NotFound($"Couldn't get customer with id of: {id} from database!");
            }

            return Ok(foundCustomer);

        }

        // Update: Put
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, 
            [FromBody] CustomerDTOs_Update customerDTOs_Update)
        {
            
            Customer? customerToUpdate = await _dbContext.Customers.FindAsync(id);

            if (customerToUpdate == null)
            {
                return NotFound($"Couldn't find customer with id of: {id} from database!");
            }

            // Only one property to update here for now:
            customerToUpdate.Name = customerDTOs_Update.Name;


            await _dbContext.SaveChangesAsync();

            return Ok(customerToUpdate);

        }

        // Delete: Delete
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            
            Customer? customerToDelete = await _dbContext.Customers.FindAsync(id);

            if (customerToDelete == null)
            {
                return NotFound($"Couldn't find customer with id of: {id} from database!");
            }

            _dbContext.Remove(customerToDelete);


            await _dbContext.SaveChangesAsync();

            return Ok(customerToDelete);

        }

    }

}
