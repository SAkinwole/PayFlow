using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PayFlow.API.Modules.Merchants.Domain.Entities;

namespace PayFlow.API.Modules.Merchants.Infrastructure.Persistence.Configurations;

public class MerchantCredentialConfiguration : IEntityTypeConfiguration<MerchantCredential>
{
    public void Configure(EntityTypeBuilder<MerchantCredential> builder)
    {
        builder.ToTable("MerchantCredentials");

        builder.HasKey(mc => mc.Id);

        builder.HasIndex(mc => mc.PublicKey)
            .IsUnique();

        builder.HasIndex(mc => mc.SecretKeyPrefix)
            .IsUnique();

        builder.Property(mc => mc.SecretKeyHash)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(mc => mc.Environment)
            .IsRequired();

        builder.HasOne(mc => mc.Merchant)
            .WithMany()
            .HasForeignKey(mc => mc.MerchantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(mc => mc.CreatedAtUtc)
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(mc => mc.LastUsedAtUtc)
            .IsRequired(false);

        builder.Property(mc => mc.RevokedAtUtc)
            .IsRequired(false);
    }
}
