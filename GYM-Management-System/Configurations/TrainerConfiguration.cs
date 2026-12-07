using GYM_Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM_Management_System.Configurations
{
    public class TrainerConfiguration : PersonConfiguration<Trainer>,IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> T)
        {
            base.Configure(T);

            T.ToTable(t => {
                t.HasCheckConstraint("CK_Trainer_Email_Formate", "[Email] LIKE '%_@_%._%'");
                t.HasCheckConstraint("CK_Trainer_Phone_Formate", "[Phone] LIKE '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
            });

            T.Property(t => t.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
            
            T.Property(t => t.HireDate)
                .HasDefaultValueSql("GETDATE()");

            T.Property(t => t.Gender)
                .HasConversion<string>()
                .HasMaxLength(16);
        }
    }
}
