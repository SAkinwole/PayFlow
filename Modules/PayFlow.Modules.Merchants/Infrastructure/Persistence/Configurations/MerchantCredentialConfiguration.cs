using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PayFlow.Modules.Merchants.Domain.Entities;

namespace PayFlow.Modules.Merchants.Infrastructure.Persistence.Configurations;

public sealed class MerchantCredentialConfiguration : IEntityTypeConfiguration<MerchantCredential>
{
    public void Configure(EntityTypeBuilder<MerchantCredential> builder)
    {
        builder.ToTable("MerchantCredentials");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PublicKey)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(x => x.PublicKey)
            .IsUnique();

        builder.Property(x => x.SecretKeyPrefix)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.SecretKeyPrefix)
            .IsUnique();

        builder.Property(x => x.SecretKeyHash)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.Environment)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(x => new { x.MerchantId, x.Environment });

        builder.Property(x => x.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasOne(x => x.Merchant)
            .WithMany(x => x.Credentials)
            .HasForeignKey(x => x.MerchantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
