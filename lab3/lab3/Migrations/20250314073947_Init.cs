using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace lab3.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "degree_db",
                columns: table => new
                {
                    did = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_degree_db", x => x.did);
                });

            migrationBuilder.CreateTable(
                name: "bagsh_db",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    did = table.Column<int>(type: "int", nullable: true),
                    degreedid = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bagsh_db", x => x.id);
                    table.ForeignKey(
                        name: "FK_bagsh_db_degree_db_degreedid",
                        column: x => x.degreedid,
                        principalTable: "degree_db",
                        principalColumn: "did");
                });

            migrationBuilder.CreateIndex(
                name: "IX_bagsh_db_degreedid",
                table: "bagsh_db",
                column: "degreedid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bagsh_db");

            migrationBuilder.DropTable(
                name: "degree_db");
        }
    }
}
