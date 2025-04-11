using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DietManagementSystem.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MealUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Meals_DietPlans_DietPlanId",
                table: "Meals");

            migrationBuilder.DropIndex(
                name: "IX_Meals_DietPlanId",
                table: "Meals");

            migrationBuilder.DropColumn(
                name: "DietPlanId",
                table: "Meals");

            migrationBuilder.AddColumn<Guid>(
                name: "DietitianId",
                table: "DietPlans",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "Profession",
                table: "Dietitians",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateTable(
                name: "DietPlanMeals",
                columns: table => new
                {
                    DietPlanId = table.Column<Guid>(type: "uuid", nullable: false),
                    MealId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DietPlanMeals", x => new { x.DietPlanId, x.MealId });
                    table.ForeignKey(
                        name: "FK_DietPlanMeals_DietPlans_DietPlanId",
                        column: x => x.DietPlanId,
                        principalTable: "DietPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DietPlanMeals_Meals_MealId",
                        column: x => x.MealId,
                        principalTable: "Meals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DietPlans_DietitianId",
                table: "DietPlans",
                column: "DietitianId");

            migrationBuilder.CreateIndex(
                name: "IX_Dietitians_UserId",
                table: "Dietitians",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clients_UserId",
                table: "Clients",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DietPlanMeals_MealId",
                table: "DietPlanMeals",
                column: "MealId");

            migrationBuilder.AddForeignKey(
                name: "FK_Clients_AspNetUsers_UserId",
                table: "Clients",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Dietitians_AspNetUsers_UserId",
                table: "Dietitians",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DietPlans_Dietitians_DietitianId",
                table: "DietPlans",
                column: "DietitianId",
                principalTable: "Dietitians",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clients_AspNetUsers_UserId",
                table: "Clients");

            migrationBuilder.DropForeignKey(
                name: "FK_Dietitians_AspNetUsers_UserId",
                table: "Dietitians");

            migrationBuilder.DropForeignKey(
                name: "FK_DietPlans_Dietitians_DietitianId",
                table: "DietPlans");

            migrationBuilder.DropTable(
                name: "DietPlanMeals");

            migrationBuilder.DropIndex(
                name: "IX_DietPlans_DietitianId",
                table: "DietPlans");

            migrationBuilder.DropIndex(
                name: "IX_Dietitians_UserId",
                table: "Dietitians");

            migrationBuilder.DropIndex(
                name: "IX_Clients_UserId",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "DietitianId",
                table: "DietPlans");

            migrationBuilder.AddColumn<Guid>(
                name: "DietPlanId",
                table: "Meals",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "Profession",
                table: "Dietitians",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.CreateIndex(
                name: "IX_Meals_DietPlanId",
                table: "Meals",
                column: "DietPlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_Meals_DietPlans_DietPlanId",
                table: "Meals",
                column: "DietPlanId",
                principalTable: "DietPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
