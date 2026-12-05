using IntraBank.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntraBank.Data.Constraints
{
    public class AccountTransactionConstraints
        : IEntityTypeConfiguration<AccountTransaction>
    {
        public void Configure(EntityTypeBuilder<AccountTransaction> builder)
        {
            // Prevent two AccountTransactions from using the same tracking number.
            builder
                .HasIndex(accountTransaction => accountTransaction.TrackingNumber)
                .IsUnique();

            // Enforce a one-to-many relationship between BankAccount and AccountTransaction.
            builder
                .HasOne<BankAccount>()
                .WithMany()
                .HasForeignKey(
                    accountTransaction =>
                        accountTransaction.BankAccountItBelongsToID)
                .OnDelete(DeleteBehavior.Restrict);

            // Allow positive and negative amounts, but reject zero-dollar transactions.
            builder.ToTable(table => table.HasCheckConstraint(
                "CK_AccountTransaction_Amount_NotZero",
                "[Amount] <> 0"));
        }
    }
}
