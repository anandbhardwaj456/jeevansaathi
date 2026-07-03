using JeevanSetu.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JeevanSetu.Persistence.Context
{
    public sealed class JeevanSetuDbContext : IdentityDbContext<ApplicationUser>
    {
        public JeevanSetuDbContext(DbContextOptions<JeevanSetuDbContext> options)
            : base(options)
        {
        }

        public DbSet<Citizen> Citizens => Set<Citizen>();
        public DbSet<CitizenAddress> CitizenAddresses => Set<CitizenAddress>();
        public DbSet<EmergencyContact> EmergencyContacts => Set<EmergencyContact>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Citizen>(entity =>
            {
                entity.ToTable("Citizens");
                entity.HasKey(x => x.Id);
                entity.HasIndex(x => x.JeevanId).IsUnique();
                entity.Property(x => x.JeevanId).HasMaxLength(50).IsRequired();
                entity.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
                entity.Property(x => x.LastName).HasMaxLength(100).IsRequired();
                entity.Property(x => x.DateOfBirth).IsRequired();
                entity.Property(x => x.Gender).IsRequired();
                entity.Property(x => x.AadhaarHash).HasMaxLength(128).IsRequired();
                entity.Property(x => x.GovernmentIdHash).HasMaxLength(128).IsRequired();
                entity.Property(x => x.MobileNumber).HasMaxLength(20).IsRequired();
                entity.Property(x => x.EmailAddress).HasMaxLength(256).IsRequired();
                entity.Property(x => x.IsActive).HasDefaultValue(true).IsRequired();
                entity.Property(x => x.CreatedOn).HasDefaultValueSql("getutcdate()").IsRequired();
                entity.Property(x => x.UpdatedOn).HasDefaultValueSql("getutcdate()").IsRequired();
                entity.Property(x => x.CreatedBy).HasMaxLength(100).IsRequired();
                entity.Property(x => x.UpdatedBy).HasMaxLength(100).IsRequired();
                entity.Property(x => x.RowVersion).IsRowVersion();
                entity.HasMany<CitizenAddress>().WithOne().HasForeignKey(x => x.CitizenId).OnDelete(DeleteBehavior.Restrict);
                entity.HasMany<EmergencyContact>().WithOne().OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<CitizenAddress>(entity =>
            {
                entity.ToTable("CitizenAddresses");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.AddressLine1).HasMaxLength(250).IsRequired();
                entity.Property(x => x.AddressLine2).HasMaxLength(250);
                entity.Property(x => x.City).HasMaxLength(100).IsRequired();
                entity.Property(x => x.State).HasMaxLength(100).IsRequired();
                entity.Property(x => x.PostalCode).HasMaxLength(20).IsRequired();
                entity.Property(x => x.Country).HasMaxLength(100).IsRequired();
                entity.Property(x => x.AddressType).IsRequired();
                entity.Property(x => x.IsActive).HasDefaultValue(true).IsRequired();
                entity.Property(x => x.CreatedOn).HasDefaultValueSql("getutcdate()").IsRequired();
                entity.Property(x => x.UpdatedOn).HasDefaultValueSql("getutcdate()").IsRequired();
                entity.Property(x => x.CreatedBy).HasMaxLength(100).IsRequired();
                entity.Property(x => x.UpdatedBy).HasMaxLength(100).IsRequired();
                entity.Property(x => x.RowVersion).IsRowVersion();
            });

            builder.Entity<EmergencyContact>(entity =>
            {
                entity.ToTable("EmergencyContacts");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
                entity.Property(x => x.Relationship).HasMaxLength(100).IsRequired();
                entity.Property(x => x.PhoneNumber).HasMaxLength(20).IsRequired();
                entity.Property(x => x.EmailAddress).HasMaxLength(256);
                entity.Property(x => x.IsActive).HasDefaultValue(true).IsRequired();
                entity.Property(x => x.CreatedOn).HasDefaultValueSql("getutcdate()").IsRequired();
                entity.Property(x => x.UpdatedOn).HasDefaultValueSql("getutcdate()").IsRequired();
                entity.Property(x => x.CreatedBy).HasMaxLength(100).IsRequired();
                entity.Property(x => x.UpdatedBy).HasMaxLength(100).IsRequired();
                entity.Property(x => x.RowVersion).IsRowVersion();
            });
        }
    }
}
