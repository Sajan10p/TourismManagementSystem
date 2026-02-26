using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TourismManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class FixFeedbackModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FeedbackId1",
                table: "Feedbacks",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Feedbacks_FeedbackId1",
                table: "Feedbacks",
                column: "FeedbackId1");

            migrationBuilder.CreateIndex(
                name: "IX_Feedbacks_TourPackageId",
                table: "Feedbacks",
                column: "TourPackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_Feedbacks_Feedbacks_FeedbackId1",
                table: "Feedbacks",
                column: "FeedbackId1",
                principalTable: "Feedbacks",
                principalColumn: "FeedbackId");

            migrationBuilder.AddForeignKey(
                name: "FK_Feedbacks_TourPackages_TourPackageId",
                table: "Feedbacks",
                column: "TourPackageId",
                principalTable: "TourPackages",
                principalColumn: "TourPackageId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Feedbacks_Feedbacks_FeedbackId1",
                table: "Feedbacks");

            migrationBuilder.DropForeignKey(
                name: "FK_Feedbacks_TourPackages_TourPackageId",
                table: "Feedbacks");

            migrationBuilder.DropIndex(
                name: "IX_Feedbacks_FeedbackId1",
                table: "Feedbacks");

            migrationBuilder.DropIndex(
                name: "IX_Feedbacks_TourPackageId",
                table: "Feedbacks");

            migrationBuilder.DropColumn(
                name: "FeedbackId1",
                table: "Feedbacks");
        }
    }
}
