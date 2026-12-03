using Microsoft.EntityFrameworkCore;
using IntraBank.Models;

namespace IntraBank.Data
{

    public static class IntraBankDbSeedingScript
    {
        public static async Task SeedAsync(IntraBankDbContext intraBankDbContext)
        {
            // Check so we don't insert a duplicate if already seeded...
            if (await intraBankDbContext.Customers.AnyAsync())
            {
                return;
            }


            // Seeding script goes here?
            // Add initial data through context.Customers, etc...
            


            await intraBankDbContext.SaveChangesAsync();
        }
    }
}