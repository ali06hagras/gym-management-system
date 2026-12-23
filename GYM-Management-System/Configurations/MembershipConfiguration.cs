using GYM_Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM_Management_System.Configurations
{
    public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> M)
        {
            M.Property(m => m.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
            
            M.Property(m => m.StartDate)
                .HasDefaultValueSql("GETDATE()");

            M.HasOne(m => m.Member)
                .WithMany(m => m.MemberSubscriptions)
                .HasForeignKey(m => m.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
            
            M.HasOne(m => m.MembershipPlan)
                .WithMany(m => m.PlanSubscriptions)
                .HasForeignKey(m => m.PlanId)
                .OnDelete(DeleteBehavior.Restrict);

            M.Ignore(m => m.MembershipStatus);
        }
    }
}
