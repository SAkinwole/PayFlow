using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PayFlow.Modules.Merchants.Domain.Entities;
using PayFlow.Modules.Merchants.Domain.Enums;

namespace PayFlow.Modules.Merchants.Infrastructure.Persistence.Configurations;

public sealed class MerchantConfiguration : IEntityTypeConfiguration<Merchant>
{
    public void Configure(EntityTypeBuilder<Merchant> builder)
    {
        builder.ToTable("Merchants");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.BusinessName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.OfficialEmail)
            .IsRequired()
            .HasMaxLength(256);

        builder.HasIndex(x => x.OfficialEmail)
            .IsUnique();

        builder.Property(x => x.OfficialPhone)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(x => x.BusinessAddress)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.AccountStatus)
            .HasConversion<string>()
            .HasMaxLength(30)
            .HasDefaultValue(MerchantStatus.Active);

        builder.Property(x => x.ProductionOnboardingStatus)
            .HasConversion<string>()
            .HasMaxLength(30)
            .HasDefaultValue(ProductionOnboardingStatus.NotSubmitted);

        builder.Property(x => x.SandboxAccessEnabled)
            .HasDefaultValue(true);

        builder.Property(x => x.ProductionAccessEnabled)
            .HasDefaultValue(false);

        builder.Property(x => x.CreatedAtUtc)
            .HasDefaultValueSql("SYSUTCDATETIME()");
    }
}
