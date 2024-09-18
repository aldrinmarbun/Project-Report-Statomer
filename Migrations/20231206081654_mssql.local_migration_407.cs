using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Report.Migrations
{
    public partial class mssqllocal_migration_407 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PLContainer",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    invNum = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    refInvNum = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    isMasukan = table.Column<bool>(type: "bit", nullable: false),
                    isKreditable = table.Column<bool>(type: "bit", nullable: false),
                    KD_JENIS_TRANSAKSI = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FG_PENGGANTI = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NOMOR_FAKTUR = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MASA_PAJAK = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TAHUN_PAJAK = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TANGGAL_FAKTUR = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NPWP = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NAMA = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ALAMAT_LENGKAP = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JUMLAH_DPP = table.Column<double>(type: "float", nullable: true),
                    JUMLAH_PPN = table.Column<double>(type: "float", nullable: true),
                    JUMLAH_PPNBM = table.Column<double>(type: "float", nullable: true),
                    ID_KETERANGAN_TAMBAHAN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FG_UANG_MUKA = table.Column<double>(type: "float", nullable: true),
                    UANG_MUKA_DPP = table.Column<double>(type: "float", nullable: true),
                    UANG_MUKA_PPN = table.Column<double>(type: "float", nullable: true),
                    UANG_MUKA_PPNBM = table.Column<double>(type: "float", nullable: true),
                    REFERENSI = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KODE_DOKUMEN_PENDUKUNG = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OF = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FK = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FM = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KODE_OBJEK = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NAMA_OBJEK = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HARGA_SATUAN = table.Column<double>(type: "float", nullable: true),
                    JUMLAH_BARANG = table.Column<double>(type: "float", nullable: true),
                    HARGA_TOTAL = table.Column<double>(type: "float", nullable: true),
                    DISKON = table.Column<double>(type: "float", nullable: true),
                    DPP = table.Column<double>(type: "float", nullable: true),
                    PPN = table.Column<double>(type: "float", nullable: true),
                    TARIF_PPNBM = table.Column<double>(type: "float", nullable: true),
                    PPNBM = table.Column<double>(type: "float", nullable: true),
                    LT = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JALAN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BLOK = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NOMOR = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RW = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KECAMATAN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KELURAHAN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KABUPATEN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PROPINSI = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KODE_POS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NOMOR_TELEPON = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsChecked = table.Column<bool>(type: "bit", nullable: true),
                    IsChecked2 = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PLContainer", x => x.ID);
                });
            //migrationBuilder.CreateTable(
            //    name: "EFakturNumber",
            //    columns: table => new
            //    {
            //        ID = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        NOMOR_AWAL = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        NOMOR_AKHIR = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        NOMOR_TERAKHIR = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        TANGGAL_UPDATE = table.Column<DateTime>(type: "datetime2", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_EFakturNumber", x => x.ID);
            //    });
            //migrationBuilder.CreateTable(
            //    name: "EFakturAddress",
            //    columns: table => new
            //    {
            //        ID = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        NPWP = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        NAMA = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        ALAMAT_LENGKAP = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        BLOK = table.Column<string>(type: "int", nullable: true),
            //        NOMOR = table.Column<string>(type: "int", nullable: true),
            //        RT = table.Column<string>(type: "int", nullable: true),
            //        RW = table.Column<string>(type: "int", nullable: true),
            //        KECAMATAN = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        KELURAHAN = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        KABUPATEN = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        PROPINSI = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        KODE_POS = table.Column<string>(type: "float", nullable: true),
            //        NOMOR_TELEPON = table.Column<string>(type: "nvarchar(max)", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_EFakturAddress", x => x.ID);
            //    });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PLContainer");
            //migrationBuilder.DropTable(
            //    name: "EFakturNumber");
            //migrationBuilder.DropTable(
            //    name: "EFakturAddress");
        }
    }
}
