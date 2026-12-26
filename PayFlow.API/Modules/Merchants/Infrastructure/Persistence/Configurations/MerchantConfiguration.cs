using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PayFlow.API.Modules.Merchants.Domain.Entities;
using PayFlow.API.Modules.Merchants.Domain.Enums;

namespace PayFlow.API.Modules.Merchants.Infrastructure.Persistence.Configuration;

public class MerchantConfiguration : IEntityTypeConfiguration<Merchant>
{
    public void Configure(EntityTypeBuilder<Merchant> builder)
    {
        builder.ToTable("Merchants");

        builder.HasKey(m => m.Id);
        builder.Property(m => m.BusinessName)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(m => m.Description)
            .HasMaxLength(1000);
        builder.HasIndex(m => m.OfficialEmail)
            .IsUnique();
        builder.Property(m => m.OfficialPhone)
            .IsRequired()
            .HasMaxLength(20);
        builder.Property(m => m.BusinessAddress)
            .IsRequired()
            .HasMaxLength(500);
        builder.Property(m => m.AccountStatus)
            .HasDefaultValue(MerchantStatus.Active);
        builder.Property(m => m.ProductionOnboardingStatus)
            .HasDefaultValue(ProductionOnboardingStatus.NotSubmitted);
        builder.Property(m => m.SandboxAccessEnabled)
            .HasDefaultValue(true);
        builder.Property(m => m.ProductionAccessEnabled)
            .HasDefaultValue(false);
        builder.Property(m => m.CreatedAtUtc)
            .HasDefaultValueSql("GETUTCDATE()");
    }
}
