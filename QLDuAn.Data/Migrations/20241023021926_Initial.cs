using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QLDuAnSolution.Data.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DuAn",
                columns: table => new
                {
                    IdDuAn = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDuAn = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    TrangThai = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    ThoiHan = table.Column<DateTime>(type: "DATE", nullable: false),
                    SoLuongNhanVien = table.Column<int>(type: "int", nullable: false),
                    TenCongNghe = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PhienBan = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DuAn", x => x.IdDuAn);
                });

            migrationBuilder.CreateTable(
                name: "TaiKhoan",
                columns: table => new
                {
                    IdTaiKhoan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    MatKhau = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhanQuyen = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiKhoan", x => x.IdTaiKhoan);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "ChiPhi",
                columns: table => new
                {
                    IdChiPhi = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SoTienDuAn = table.Column<decimal>(type: "DECIMAL(18,2)", nullable: false),
                    NgayGioCapNhat = table.Column<DateTime>(type: "DATETIME", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    MaDuAn = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiPhi", x => x.IdChiPhi);
                    table.ForeignKey(
                        name: "FK_ChiPhi_DuAn_MaDuAn",
                        column: x => x.MaDuAn,
                        principalTable: "DuAn",
                        principalColumn: "IdDuAn",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DuAnImages",
                columns: table => new
                {
                    IdImage = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImagePath = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IdDuAn = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DuAnImages", x => x.IdImage);
                    table.ForeignKey(
                        name: "FK_DuAnImages_DuAn_IdDuAn",
                        column: x => x.IdDuAn,
                        principalTable: "DuAn",
                        principalColumn: "IdDuAn",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GiaiDoan",
                columns: table => new
                {
                    IdGiaiDoan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TenGiaiDoan = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Note = table.Column<string>(type: "TEXT", nullable: false),
                    NgayBatDau = table.Column<DateTime>(type: "DATETIME", nullable: false),
                    NgayKetThuc = table.Column<DateTime>(type: "DATETIME", nullable: false),
                    MaDuAn = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiaiDoan", x => x.IdGiaiDoan);
                    table.ForeignKey(
                        name: "FK_GiaiDoan_DuAn_MaDuAn",
                        column: x => x.MaDuAn,
                        principalTable: "DuAn",
                        principalColumn: "IdDuAn",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NhomPhatTrien",
                columns: table => new
                {
                    IdNhomPhatTrien = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenNhom = table.Column<string>(type: "VARCHAR(255)", nullable: false),
                    IdDuAn = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhomPhatTrien", x => x.IdNhomPhatTrien);
                    table.ForeignKey(
                        name: "FK_NhomPhatTrien_DuAn_IdDuAn",
                        column: x => x.IdDuAn,
                        principalTable: "DuAn",
                        principalColumn: "IdDuAn",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CongViec",
                columns: table => new
                {
                    IdCongViec = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenCongViec = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    NgayBDCV = table.Column<DateTime>(type: "DATETIME", nullable: false),
                    NgayKTCV = table.Column<DateTime>(type: "DATETIME", nullable: false),
                    MoTa = table.Column<string>(type: "TEXT", nullable: false),
                    TrangThai = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    IdGiaiDoan = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CongViec", x => x.IdCongViec);
                    table.ForeignKey(
                        name: "FK_CongViec_GiaiDoan_IdGiaiDoan",
                        column: x => x.IdGiaiDoan,
                        principalTable: "GiaiDoan",
                        principalColumn: "IdGiaiDoan",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NhanVien",
                columns: table => new
                {
                    IdNhanVien = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTenNV = table.Column<string>(type: "VARCHAR(255)", nullable: false),
                    NgaySinh = table.Column<DateTime>(type: "DATE", nullable: false),
                    NgayGiaNhap = table.Column<DateTime>(type: "DATE", nullable: false),
                    VaiTro = table.Column<int>(type: "int", nullable: false),
                    SoNamKinhNghiem = table.Column<int>(type: "INT", nullable: false),
                    IdNhomPhatTrien = table.Column<int>(type: "int", nullable: true),
                    IdTaiKhoan = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhanVien", x => x.IdNhanVien);
                    table.ForeignKey(
                        name: "FK_NhanVien_NhomPhatTrien_IdNhomPhatTrien",
                        column: x => x.IdNhomPhatTrien,
                        principalTable: "NhomPhatTrien",
                        principalColumn: "IdNhomPhatTrien",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NhanVien_TaiKhoan_IdTaiKhoan",
                        column: x => x.IdTaiKhoan,
                        principalTable: "TaiKhoan",
                        principalColumn: "IdTaiKhoan");
                });

            migrationBuilder.CreateTable(
                name: "BaoCao",
                columns: table => new
                {
                    IdBaoCao = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TieuDe = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    NoiDung = table.Column<string>(type: "TEXT", nullable: false),
                    NgayGioTao = table.Column<DateTime>(type: "DATETIME", nullable: false),
                    FileBaoCao = table.Column<byte[]>(type: "VARBINARY(MAX)", nullable: false),
                    FileNameBaoCao = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IdNhanVien_Leader = table.Column<int>(type: "int", nullable: false),
                    IdDuAn = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaoCao", x => x.IdBaoCao);
                    table.ForeignKey(
                        name: "FK_BaoCao_DuAn_IdDuAn",
                        column: x => x.IdDuAn,
                        principalTable: "DuAn",
                        principalColumn: "IdDuAn",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BaoCao_NhanVien_IdNhanVien_Leader",
                        column: x => x.IdNhanVien_Leader,
                        principalTable: "NhanVien",
                        principalColumn: "IdNhanVien",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BaoCaoTienDo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INT", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TGNop = table.Column<DateTime>(type: "DATETIME", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    NgayBD = table.Column<DateOnly>(type: "DATE", nullable: false),
                    NgayKT = table.Column<DateOnly>(type: "DATE", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Note = table.Column<string>(type: "TEXT", nullable: false),
                    FileTienDo = table.Column<byte[]>(type: "VARBINARY(MAX)", nullable: false),
                    FileNameTienDo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IdNV_ThanhVien = table.Column<int>(type: "int", nullable: false),
                    IdCongViec = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaoCaoTienDo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BaoCaoTienDo_CongViec_IdCongViec",
                        column: x => x.IdCongViec,
                        principalTable: "CongViec",
                        principalColumn: "IdCongViec",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BaoCaoTienDo_NhanVien_IdNV_ThanhVien",
                        column: x => x.IdNV_ThanhVien,
                        principalTable: "NhanVien",
                        principalColumn: "IdNhanVien",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PhanCongCongViec",
                columns: table => new
                {
                    IdNV_Leader = table.Column<int>(type: "int", nullable: false),
                    IdNV_ThanhVien = table.Column<int>(type: "int", nullable: false),
                    CongViecId = table.Column<int>(type: "int", nullable: false),
                    NgayPhanCong = table.Column<DateTime>(type: "DATETIME", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhanCongCongViec", x => new { x.IdNV_Leader, x.IdNV_ThanhVien, x.CongViecId });
                    table.ForeignKey(
                        name: "FK_PhanCongCongViec_CongViec_CongViecId",
                        column: x => x.CongViecId,
                        principalTable: "CongViec",
                        principalColumn: "IdCongViec",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PhanCongCongViec_NhanVien_IdNV_Leader",
                        column: x => x.IdNV_Leader,
                        principalTable: "NhanVien",
                        principalColumn: "IdNhanVien",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BaoCao_IdDuAn",
                table: "BaoCao",
                column: "IdDuAn");

            migrationBuilder.CreateIndex(
                name: "IX_BaoCao_IdNhanVien_Leader",
                table: "BaoCao",
                column: "IdNhanVien_Leader");

            migrationBuilder.CreateIndex(
                name: "IX_BaoCaoTienDo_IdCongViec",
                table: "BaoCaoTienDo",
                column: "IdCongViec");

            migrationBuilder.CreateIndex(
                name: "IX_BaoCaoTienDo_IdNV_ThanhVien",
                table: "BaoCaoTienDo",
                column: "IdNV_ThanhVien");

            migrationBuilder.CreateIndex(
                name: "IX_ChiPhi_MaDuAn",
                table: "ChiPhi",
                column: "MaDuAn");

            migrationBuilder.CreateIndex(
                name: "IX_CongViec_IdGiaiDoan",
                table: "CongViec",
                column: "IdGiaiDoan");

            migrationBuilder.CreateIndex(
                name: "IX_DuAnImages_IdDuAn",
                table: "DuAnImages",
                column: "IdDuAn");

            migrationBuilder.CreateIndex(
                name: "IX_GiaiDoan_MaDuAn",
                table: "GiaiDoan",
                column: "MaDuAn");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_IdNhomPhatTrien",
                table: "NhanVien",
                column: "IdNhomPhatTrien");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_IdTaiKhoan",
                table: "NhanVien",
                column: "IdTaiKhoan",
                unique: true,
                filter: "[IdTaiKhoan] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_NhomPhatTrien_IdDuAn",
                table: "NhomPhatTrien",
                column: "IdDuAn");

            migrationBuilder.CreateIndex(
                name: "IX_PhanCongCongViec_CongViecId",
                table: "PhanCongCongViec",
                column: "CongViecId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BaoCao");

            migrationBuilder.DropTable(
                name: "BaoCaoTienDo");

            migrationBuilder.DropTable(
                name: "ChiPhi");

            migrationBuilder.DropTable(
                name: "DuAnImages");

            migrationBuilder.DropTable(
                name: "PhanCongCongViec");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "CongViec");

            migrationBuilder.DropTable(
                name: "NhanVien");

            migrationBuilder.DropTable(
                name: "GiaiDoan");

            migrationBuilder.DropTable(
                name: "NhomPhatTrien");

            migrationBuilder.DropTable(
                name: "TaiKhoan");

            migrationBuilder.DropTable(
                name: "DuAn");
        }
    }
}
