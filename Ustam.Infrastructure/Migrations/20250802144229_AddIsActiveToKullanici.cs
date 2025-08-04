using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ustam.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIsActiveToKullanici : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Kullanicilar",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Kullanicilar");
        }
    }
}
