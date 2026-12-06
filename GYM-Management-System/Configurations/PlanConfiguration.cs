using GYM_Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM_Management_System.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> P)
        {
            P.Property(p => p.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            P.ToTable(t => t.HasCheckConstraint("CK_Plan_DurationDays_Range", "[DurationDays] BETWEEN 1 AND 365"));
        }
    }
}
