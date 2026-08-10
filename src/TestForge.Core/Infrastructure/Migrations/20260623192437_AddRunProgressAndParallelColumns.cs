using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestForge.Core.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRunProgressAndParallelColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "RunSequentially",
                table: "tf_scenarios",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "DetailsJson",
                table: "tf_run_results",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FailedCount",
                table: "tf_run_results",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "OptionsJson",
                table: "tf_run_results",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PassedCount",
                table: "tf_run_results",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "ThroughputPerSecond",
                table: "tf_run_results",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "TotalCount",
                table: "tf_run_results",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RunSequentially",
                table: "tf_scenarios");

            migrationBuilder.DropColumn(
                name: "DetailsJson",
                table: "tf_run_results");

            migrationBuilder.DropColumn(
                name: "FailedCount",
                table: "tf_run_results");

            migrationBuilder.DropColumn(
                name: "OptionsJson",
                table: "tf_run_results");

            migrationBuilder.DropColumn(
                name: "PassedCount",
                table: "tf_run_results");

            migrationBuilder.DropColumn(
                name: "ThroughputPerSecond",
                table: "tf_run_results");

            migrationBuilder.DropColumn(
                name: "TotalCount",
                table: "tf_run_results");
        }
    }
}
