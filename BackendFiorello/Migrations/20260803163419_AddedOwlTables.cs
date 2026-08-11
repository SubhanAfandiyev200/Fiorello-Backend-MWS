using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BackendFiorello.Migrations
{
    /// <inheritdoc />
    public partial class AddedOwlTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OwlInfos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OwlInfos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OwlImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImageName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OwlInfoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OwlImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OwlImages_OwlInfos_OwlInfoId",
                        column: x => x.OwlInfoId,
                        principalTable: "OwlInfos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OwlImages_OwlInfoId",
                table: "OwlImages",
                column: "OwlInfoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OwlImages");

            migrationBuilder.DropTable(
                name: "OwlInfos");
        }
    }
}
