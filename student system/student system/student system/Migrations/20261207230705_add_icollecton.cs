using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace student_system.Migrations
{
    /// <inheritdoc />
    public partial class add_icollecton : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "studentsstudentid",
                table: "courses",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_courses_studentsstudentid",
                table: "courses",
                column: "studentsstudentid");

            migrationBuilder.AddForeignKey(
                name: "FK_courses_students_studentsstudentid",
                table: "courses",
                column: "studentsstudentid",
                principalTable: "students",
                principalColumn: "studentid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_courses_students_studentsstudentid",
                table: "courses");

            migrationBuilder.DropIndex(
                name: "IX_courses_studentsstudentid",
                table: "courses");

            migrationBuilder.DropColumn(
                name: "studentsstudentid",
                table: "courses");
        }
    }
}
