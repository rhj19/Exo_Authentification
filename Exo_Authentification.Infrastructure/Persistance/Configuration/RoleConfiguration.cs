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

            builder.HasKey("RoleId");

            builder.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(300);

            builder.HasData(
                new Role { Id = Guid.Parse("1") , Name = "Client"},
                new Role { Id = Guid.Parse("2"), Name= "Admin"}
                );

            builder.HasMany(r => r.user)
                .WithOne(u => u.Role)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
