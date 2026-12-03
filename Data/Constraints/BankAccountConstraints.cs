using IntraBank.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntraBank.Data.Constraints
{
    public class BankAccountConstraints
        : IEntityTypeConfiguration<BankAccount>
    {
        public void Configure(EntityTypeBuilder<BankAccount> builder)
        {
            // EF Core stores BankAccountType enum values as integers by default:
            //      Checking = 0
            //      Savings  = 1
            //
            // Without this database check constraint, SQL Server could accept
            // an undefined integer such as 2, 50, or -1 for bankAccountType.
            // This constraint ensures that only the enum values currently
            // supported by the application can be stored in the database.
            //
            // IMPORTANT: SQL Server cannot automatically read the C# enum.
            // If another enum value is added later, such as Business = 2,
            // this SQL expression must be updated to include 2. A new EF Core
            // migration must then be created and applied so the database
            // constraint remains synchronized with the C# enum.
            builder.ToTable(table => table.HasCheckConstraint(
                "CK_BankAccount_BankAccountType_Valid",
                "[bankAccountType] IN (0, 1)"));

            // Enforce a one-to-many relationship between Customer and BankAccount.
            builder
                .HasOne<Customer>()
                .WithMany()
                .HasForeignKey(
                    bankAccount => bankAccount.CustomerItBelongsToID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
