using GYM_Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYM_Management_System.Configurations
{
    public class PersonConfiguration<T> : IEntityTypeConfiguration<T> where T : Person
    {
        public void Configure(EntityTypeBuilder<T> P)
        {
            P.Property(p => p.Name)
                .HasColumnType("varchar")
                .HasMaxLength(100);

            P.Property(p => p.Email)
                .HasColumnType("varchar")
                .HasMaxLength(100);
            
            P.Property(p => p.Phone)
                .HasColumnType("varchar")
                .HasMaxLength(11);

            P.HasIndex(p => p.Email)
                .IsUnique();
            
            P.HasIndex(p => p.Phone)
                .IsUnique();

            P.ComplexProperty(p => p.Address);

            P.Property(p => p.Gender)
                .HasConversion<string>()
                .HasMaxLength(16);
        }
    }
}
