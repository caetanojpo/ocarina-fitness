using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OcarinaFitnessApi.Migrations
{
    /// <inheritdoc />
    public partial class CreateTablesUserExerciseHealthRoutine : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserEntities",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    email = table.Column<string>(type: "text", nullable: false),
                    password = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserEntities", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "HealthRoutineEntities",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    consecutive_days = table.Column<int>(type: "integer", nullable: false),
                    total_calories_burned = table.Column<double>(type: "double precision", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HealthRoutineEntities", x => x.id);
                    table.ForeignKey(
                        name: "FK_HealthRoutineEntities_UserEntities_user_id",
                        column: x => x.user_id,
                        principalTable: "UserEntities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExerciseEntities",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    calories = table.Column<double>(type: "double precision", nullable: false),
                    health_routine_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExerciseEntities", x => x.id);
                    table.ForeignKey(
                        name: "FK_ExerciseEntities_HealthRoutineEntities_health_routine_id",
                        column: x => x.health_routine_id,
                        principalTable: "HealthRoutineEntities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExerciseEntities_health_routine_id",
                table: "ExerciseEntities",
                column: "health_routine_id");

            migrationBuilder.CreateIndex(
                name: "IX_HealthRoutineEntities_user_id",
                table: "HealthRoutineEntities",
                column: "user_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExerciseEntities");

            migrationBuilder.DropTable(
                name: "HealthRoutineEntities");

            migrationBuilder.DropTable(
                name: "UserEntities");
        }
    }
}
