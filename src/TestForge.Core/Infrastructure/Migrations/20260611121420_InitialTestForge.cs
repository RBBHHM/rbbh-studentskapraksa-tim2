using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestForge.Core.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialTestForge : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tf_groups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Naziv = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Opis = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Boja = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Tag = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Prioritet = table.Column<int>(type: "integer", nullable: false),
                    RunConfiguration = table.Column<string>(type: "text", nullable: true),
                    ParentGroupId = table.Column<Guid>(type: "uuid", nullable: true),
                    KreiranOd = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    KreiranAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IzmjenjenOd = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    IzmjenjenAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tf_groups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tf_groups_tf_groups_ParentGroupId",
                        column: x => x.ParentGroupId,
                        principalTable: "tf_groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tf_run_results",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GroupId = table.Column<Guid>(type: "uuid", nullable: false),
                    State = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Duration = table.Column<TimeSpan>(type: "interval", nullable: false),
                    PassRate = table.Column<double>(type: "double precision", nullable: false),
                    TriggerType = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tf_run_results", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tf_run_results_tf_groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "tf_groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tf_scenarios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GroupId = table.Column<Guid>(type: "uuid", nullable: false),
                    Naziv = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Tip = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Target = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Arrange = table.Column<string>(type: "text", nullable: true),
                    Act = table.Column<string>(type: "text", nullable: true),
                    Assert = table.Column<string>(type: "text", nullable: true),
                    Redoslijed = table.Column<int>(type: "integer", nullable: false),
                    KreiranOd = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    KreiranAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tf_scenarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tf_scenarios_tf_groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "tf_groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tf_schedules",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GroupId = table.Column<Guid>(type: "uuid", nullable: false),
                    CronExpression = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Timezone = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    NotificationConfig = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tf_schedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tf_schedules_tf_groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "tf_groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tf_groups_ParentGroupId",
                table: "tf_groups",
                column: "ParentGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_tf_run_results_GroupId",
                table: "tf_run_results",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_tf_scenarios_GroupId",
                table: "tf_scenarios",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_tf_schedules_GroupId",
                table: "tf_schedules",
                column: "GroupId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tf_run_results");

            migrationBuilder.DropTable(
                name: "tf_scenarios");

            migrationBuilder.DropTable(
                name: "tf_schedules");

            migrationBuilder.DropTable(
                name: "tf_groups");
        }
    }
}
