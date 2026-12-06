using GYM_Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM_Management_System.Configurations
{
    public class MemberConfiguration : PersonConfiguration<Member>,IEntityTypeConfiguration<Member>
    {
        public new void Configure(EntityTypeBuilder<Member> M)
        {
            base.Configure(M);

            M.ToTable(t => { t.HasCheckConstraint("CK_Member_Email_Formate", "[Email] LIKE '%_@_%._%'");
                             t.HasCheckConstraint("CK_Member_Phone_Formate", "[Phone] LIKE '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
            });

            M.Property(m => m.CreatedAt)
                .HasColumnName("JoinDate")
                .HasDefaultValueSql("GETDATE()");
        }
    }
}
