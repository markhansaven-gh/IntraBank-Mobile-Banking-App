using IntraBank.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntraBank.Data.Constraints
{
    public class ProfilePicConstraints
        : IEntityTypeConfiguration<ProfilePic>
    {
        public void Configure(EntityTypeBuilder<ProfilePic> builder)
        {
            // Enforce a one-to-one relationship between UserAccount and ProfilePic.
            builder
                .HasOne<UserAccount>()
                .WithOne()
                .HasForeignKey<ProfilePic>(
                    profilePic => profilePic.UserAccountItBelongsToID)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
