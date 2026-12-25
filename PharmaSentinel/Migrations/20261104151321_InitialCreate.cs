using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace PharmaSentinel.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "kategori",
                columns: table => new
                {
                    id_kategori = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    nama_kategori = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kategori", x => x.id_kategori);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "pemasok",
                columns: table => new
                {
                    id_pemasok = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    nama_pemasok = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    no_telepon = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    alamat = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pemasok", x => x.id_pemasok);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "pengguna",
                columns: table => new
                {
                    id_pengguna = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    username = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    password_hash = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false),
                    nama_lengkap = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    peran = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pengguna", x => x.id_pengguna);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "obat",
                columns: table => new
                {
                    id_obat = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    id_kategori = table.Column<int>(type: "int", nullable: false),
                    kode_obat = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    nama_obat = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    bentuk_sediaan = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    harga_jual = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    stok_minimum_alert = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_obat", x => x.id_obat);
                    table.ForeignKey(
                        name: "FK_obat_kategori_id_kategori",
                        column: x => x.id_kategori,
                        principalTable: "kategori",
                        principalColumn: "id_kategori",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "penjualan",
                columns: table => new
                {
                    id_penjualan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    id_pengguna = table.Column<int>(type: "int", nullable: false),
                    no_faktur = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    tanggal_transaksi = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    total_bayar = table.Column<decimal>(type: "decimal(12,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_penjualan", x => x.id_penjualan);
                    table.ForeignKey(
                        name: "FK_penjualan_pengguna_id_pengguna",
                        column: x => x.id_pengguna,
                        principalTable: "pengguna",
                        principalColumn: "id_pengguna",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "batch_obat",
                columns: table => new
                {
                    id_batch = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    id_obat = table.Column<int>(type: "int", nullable: false),
                    id_pemasok = table.Column<int>(type: "int", nullable: false),
                    nomor_batch = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    tanggal_masuk = table.Column<DateOnly>(type: "date", nullable: false),
                    tanggal_kadaluwarsa = table.Column<DateOnly>(type: "date", nullable: false),
                    stok_sisa = table.Column<int>(type: "int", nullable: false),
                    harga_beli = table.Column<decimal>(type: "decimal(12,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_batch_obat", x => x.id_batch);
                    table.ForeignKey(
                        name: "FK_batch_obat_obat_id_obat",
                        column: x => x.id_obat,
                        principalTable: "obat",
                        principalColumn: "id_obat",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_batch_obat_pemasok_id_pemasok",
                        column: x => x.id_pemasok,
                        principalTable: "pemasok",
                        principalColumn: "id_pemasok",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "detail_penjualan",
                columns: table => new
                {
                    id_detail = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    id_penjualan = table.Column<int>(type: "int", nullable: false),
                    id_batch = table.Column<int>(type: "int", nullable: false),
                    jumlah = table.Column<int>(type: "int", nullable: false),
                    harga_satuan = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    subtotal = table.Column<decimal>(type: "decimal(12,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_detail_penjualan", x => x.id_detail);
                    table.ForeignKey(
                        name: "FK_detail_penjualan_batch_obat_id_batch",
                        column: x => x.id_batch,
                        principalTable: "batch_obat",
                        principalColumn: "id_batch",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_detail_penjualan_penjualan_id_penjualan",
                        column: x => x.id_penjualan,
                        principalTable: "penjualan",
                        principalColumn: "id_penjualan",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_batch_fefo_kadaluwarsa",
                table: "batch_obat",
                column: "tanggal_kadaluwarsa");

            migrationBuilder.CreateIndex(
                name: "IX_batch_obat_id_obat",
                table: "batch_obat",
                column: "id_obat");

            migrationBuilder.CreateIndex(
                name: "IX_batch_obat_id_pemasok",
                table: "batch_obat",
                column: "id_pemasok");

            migrationBuilder.CreateIndex(
                name: "IX_detail_penjualan_id_batch",
                table: "detail_penjualan",
                column: "id_batch");

            migrationBuilder.CreateIndex(
                name: "IX_detail_penjualan_id_penjualan",
                table: "detail_penjualan",
                column: "id_penjualan");

            migrationBuilder.CreateIndex(
                name: "IX_obat_id_kategori",
                table: "obat",
                column: "id_kategori");

            migrationBuilder.CreateIndex(
                name: "IX_penjualan_id_pengguna",
                table: "penjualan",
                column: "id_pengguna");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "detail_penjualan");

            migrationBuilder.DropTable(
                name: "batch_obat");

            migrationBuilder.DropTable(
                name: "penjualan");

            migrationBuilder.DropTable(
                name: "obat");

            migrationBuilder.DropTable(
                name: "pemasok");

            migrationBuilder.DropTable(
                name: "pengguna");

            migrationBuilder.DropTable(
                name: "kategori");
        }
    }
}
