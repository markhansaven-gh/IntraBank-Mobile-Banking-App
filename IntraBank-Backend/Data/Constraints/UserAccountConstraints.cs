using IntraBank.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntraBank.Data.Constraints
{
    public class UserAccountConstraints
        : IEntityTypeConfiguration<UserAccount>
    {
        public void Configure(EntityTypeBuilder<UserAccount> builder)
        {
            // Prevent two UserAccounts from using the same login name.
            builder
                .HasIndex(userAccount => userAccount.UserAccountLoginName)
                .IsUnique();

            // Enforce a one-to-one relationship between Customer and UserAccount.
            builder
                .HasOne<Customer>()
                .WithOne()
                .HasForeignKey<UserAccount>(
                    userAccount => userAccount.CustomerItBelongsToID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
