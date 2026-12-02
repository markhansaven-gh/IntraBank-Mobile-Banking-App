using Microsoft.EntityFrameworkCore;
using IntraBank.Models;

namespace IntraBank.Data
{
    public class IntraBankDbContext : DbContext
    {

        public IntraBankDbContext(
            DbContextOptions<IntraBankDbContext> options) 
            : base(options)
        {
        }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<UserAccount> UserAccounts => Set<UserAccount>();
        public DbSet<BankAccount> BankAccounts => Set<BankAccount>();
        public DbSet<ProfilePic> ProfilePics => Set<ProfilePic>();
        public DbSet<AccountTransaction> AccountTransactions => Set<AccountTransaction>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }

}