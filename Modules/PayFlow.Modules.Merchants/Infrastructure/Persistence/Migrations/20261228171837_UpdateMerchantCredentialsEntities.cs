using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PayFlow.Modules.Merchants.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMerchantCredentialsEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "MerchantCredentials",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "MerchantCredentials");
        }
    }
}
