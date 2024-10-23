using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QLDuAnSolution.Data.Migrations
{
    /// <inheritdoc />
    public partial class Baocao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           
            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "BaoCaoTienDo",
                type: "INT",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BaoCaoTienDo",
                table: "BaoCaoTienDo",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_BaoCaoTienDo",
                table: "BaoCaoTienDo");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "BaoCaoTienDo");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BaoCaoTienDo",
                table: "BaoCaoTienDo",
                column: "TGNop");
        }
    }
}
