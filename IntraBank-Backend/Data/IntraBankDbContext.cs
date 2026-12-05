using Microsoft.EntityFrameworkCore;
using IntraBank.Models;
using IntraBank.Data.Constraints;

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

            // These constraints work as a sort of validation 
                // layer when models are created.
            modelBuilder.ApplyConfiguration(
                new UserAccountConstraints());
            modelBuilder.ApplyConfiguration(
                new ProfilePicConstraints());
            modelBuilder.ApplyConfiguration(
                new BankAccountConstraints());
            modelBuilder.ApplyConfiguration(
                new AccountTransactionConstraints());
        }

    }

}
