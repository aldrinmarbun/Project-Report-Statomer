IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20231206081654_mssql.local_migration_407')
BEGIN
    CREATE TABLE [PLContainer] (
        [ID] int NOT NULL IDENTITY,
        [invNum] nvarchar(max) NOT NULL,
        [refInvNum] nvarchar(max) NULL,
        [isMasukan] bit NOT NULL,
        [isKreditable] bit NOT NULL,
        [KD_JENIS_TRANSAKSI] nvarchar(max) NULL,
        [FG_PENGGANTI] nvarchar(max) NULL,
        [NOMOR_FAKTUR] nvarchar(max) NULL,
        [MASA_PAJAK] nvarchar(max) NULL,
        [TAHUN_PAJAK] nvarchar(max) NULL,
        [TANGGAL_FAKTUR] datetime2 NULL,
        [NPWP] nvarchar(max) NULL,
        [NAMA] nvarchar(max) NULL,
        [ALAMAT_LENGKAP] nvarchar(max) NULL,
        [JUMLAH_DPP] float NULL,
        [JUMLAH_PPN] float NULL,
        [JUMLAH_PPNBM] float NULL,
        [ID_KETERANGAN_TAMBAHAN] nvarchar(max) NULL,
        [FG_UANG_MUKA] float NULL,
        [UANG_MUKA_DPP] float NULL,
        [UANG_MUKA_PPN] float NULL,
        [UANG_MUKA_PPNBM] float NULL,
        [REFERENSI] nvarchar(max) NULL,
        [KODE_DOKUMEN_PENDUKUNG] nvarchar(max) NULL,
        [OF] nvarchar(max) NULL,
        [FK] nvarchar(max) NULL,
        [FM] nvarchar(max) NULL,
        [KODE_OBJEK] nvarchar(max) NULL,
        [NAMA_OBJEK] nvarchar(max) NULL,
        [HARGA_SATUAN] float NULL,
        [JUMLAH_BARANG] float NULL,
        [HARGA_TOTAL] float NULL,
        [DISKON] float NULL,
        [DPP] float NULL,
        [PPN] float NULL,
        [TARIF_PPNBM] float NULL,
        [PPNBM] float NULL,
        [IsChecked] bit NULL,
        [IsChecked2] bit NULL,
        CONSTRAINT [PK_PLContainer] PRIMARY KEY ([ID])
    );
    --CREATE TABLE [EFakturNumber] (
    --    [ID] int NOT NULL IDENTITY,
    --    [NOMOR_AWAL] nvarchar(max) NOT NULL,
    --    [NOMOR_AKHIR] nvarchar(max) NOT NULL,
    --    [NOMOR_TERAKHIR] nvarchar(max) NULL,
    --    [TANGGAL_UPDATE] datetime2 NULL
    --    CONSTRAINT [PK_EFakturNumber] PRIMARY KEY ([ID])
    --);
    --CREATE TABLE [EFakturAddress] (
    --    [ID] int NOT NULL IDENTITY,
    --    [NPWP] nvarchar(max) NULL,
    --    [NAMA] nvarchar(max) NULL,
    --    [ALAMAT_LENGKAP] nvarchar(max) NULL,
    --    [BLOK] integer NULL,
    --    [NOMOR] integer NULL,
    --    [RT] integer NULL,
    --    [RW] integer NULL,
    --    [KECAMATAN] nvarchar(max) NULL,
    --    [KELURAHAN] nvarchar(max) NULL,
    --    [KABUPATEN] nvarchar(max) NULL,
    --    [PROPINSI] nvarchar(max) NULL,
    --    [KODE_POS] float NULL,
    --    [NOMOR_TELEPON] nvarchar(max) NULL,
    --    CONSTRAINT [PK_PLContainer] PRIMARY KEY ([ID])
    --);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20231206081654_mssql.local_migration_407')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20231206081654_mssql.local_migration_407', N'6.0.23');
END;
GO

COMMIT;
GO

