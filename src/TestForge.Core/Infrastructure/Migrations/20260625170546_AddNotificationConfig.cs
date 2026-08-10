using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestForge.Core.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddNotificationConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NotificationConfigJson",
                table: "tf_groups",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NotificationConfigJson",
                table: "tf_groups");
        }
    }
}
