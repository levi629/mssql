using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace lab22.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Branch",
                columns: table => new
                {
                    bid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    bname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Branch", x => x.bid);
                });

            migrationBuilder.CreateTable(
                name: "worker",
                columns: table => new
                {
                    wid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    wname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    bid = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_worker", x => x.wid);
                    table.ForeignKey(
                        name: "FK_worker_worker",
                        column: x => x.bid,
                        principalTable: "Branch",
                        principalColumn: "bid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_worker_bid",
                table: "worker",
                column: "bid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "worker");

            migrationBuilder.DropTable(
                name: "Branch");
        }
    }
}
