using Exo_Authentification.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Infrastructure.Persistance.Configuration
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("Role");

            builder.HasKey("Id");

            builder.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(300);

            builder.HasData(
                new Role ( Guid.Parse("11111111-1111-1111-1111-111111111111"), "Client"),
                new Role ( Guid.Parse("22222222-2222-2222-2222-222222222222"), "Admin")
                );

            builder.HasMany(r => r.user)
                .WithOne(u => u.Role)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
