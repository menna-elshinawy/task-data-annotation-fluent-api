using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace student_system.Migrations
{
    /// <inheritdoc />
    public partial class add_icollection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.CreateTable(
                name: "coursestudents",
                columns: table => new
                {
                    coursesCourseId = table.Column<int>(type: "int", nullable: false),
                    studentsstudentid = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_coursestudents", x => new { x.coursesCourseId, x.studentsstudentid });
                    table.ForeignKey(
                        name: "FK_coursestudents_courses_coursesCourseId",
                        column: x => x.coursesCourseId,
                        principalTable: "courses",
                        principalColumn: "CourseId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_coursestudents_students_studentsstudentid",
                        column: x => x.studentsstudentid,
                        principalTable: "students",
                        principalColumn: "studentid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_coursestudents_studentsstudentid",
                table: "coursestudents",
                column: "studentsstudentid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "coursestudents");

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
    }
}
