CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) NOT NULL,
    `ProductVersion` varchar(32) NOT NULL,
    PRIMARY KEY (`MigrationId`)
);

START TRANSACTION;
CREATE TABLE `kategori` (
    `id_kategori` int NOT NULL AUTO_INCREMENT,
    `nama_kategori` varchar(50) NOT NULL,
    PRIMARY KEY (`id_kategori`)
);

CREATE TABLE `pemasok` (
    `id_pemasok` int NOT NULL AUTO_INCREMENT,
    `nama_pemasok` varchar(100) NOT NULL,
    `no_telepon` varchar(20) NULL,
    `alamat` TEXT NULL,
    PRIMARY KEY (`id_pemasok`)
);

CREATE TABLE `pengguna` (
    `id_pengguna` int NOT NULL AUTO_INCREMENT,
    `username` varchar(50) NOT NULL,
    `password_hash` varchar(255) NOT NULL,
    `nama_lengkap` varchar(100) NOT NULL,
    `peran` varchar(20) NOT NULL,
    PRIMARY KEY (`id_pengguna`)
);

CREATE TABLE `obat` (
    `id_obat` int NOT NULL AUTO_INCREMENT,
    `id_kategori` int NOT NULL,
    `kode_obat` varchar(20) NOT NULL,
    `nama_obat` varchar(100) NOT NULL,
    `bentuk_sediaan` varchar(50) NOT NULL,
    `harga_jual` decimal(12,2) NOT NULL,
    `stok_minimum_alert` int NOT NULL,
    PRIMARY KEY (`id_obat`),
    CONSTRAINT `FK_obat_kategori_id_kategori` FOREIGN KEY (`id_kategori`) REFERENCES `kategori` (`id_kategori`) ON DELETE CASCADE
);

CREATE TABLE `penjualan` (
    `id_penjualan` int NOT NULL AUTO_INCREMENT,
    `id_pengguna` int NOT NULL,
    `no_faktur` varchar(50) NOT NULL,
    `tanggal_transaksi` datetime(6) NOT NULL,
    `total_bayar` decimal(12,2) NOT NULL,
    PRIMARY KEY (`id_penjualan`),
    CONSTRAINT `FK_penjualan_pengguna_id_pengguna` FOREIGN KEY (`id_pengguna`) REFERENCES `pengguna` (`id_pengguna`) ON DELETE CASCADE
);

CREATE TABLE `batch_obat` (
    `id_batch` int NOT NULL AUTO_INCREMENT,
    `id_obat` int NOT NULL,
    `id_pemasok` int NOT NULL,
    `nomor_batch` varchar(50) NOT NULL,
    `tanggal_masuk` date NOT NULL,
    `tanggal_kadaluwarsa` date NOT NULL,
    `stok_sisa` int NOT NULL,
    `harga_beli` decimal(12,2) NOT NULL,
    PRIMARY KEY (`id_batch`),
    CONSTRAINT `FK_batch_obat_obat_id_obat` FOREIGN KEY (`id_obat`) REFERENCES `obat` (`id_obat`) ON DELETE CASCADE,
    CONSTRAINT `FK_batch_obat_pemasok_id_pemasok` FOREIGN KEY (`id_pemasok`) REFERENCES `pemasok` (`id_pemasok`) ON DELETE CASCADE
);

CREATE TABLE `detail_penjualan` (
    `id_detail` int NOT NULL AUTO_INCREMENT,
    `id_penjualan` int NOT NULL,
    `id_batch` int NOT NULL,
    `jumlah` int NOT NULL,
    `harga_satuan` decimal(12,2) NOT NULL,
    `subtotal` decimal(12,2) NOT NULL,
    PRIMARY KEY (`id_detail`),
    CONSTRAINT `FK_detail_penjualan_batch_obat_id_batch` FOREIGN KEY (`id_batch`) REFERENCES `batch_obat` (`id_batch`) ON DELETE RESTRICT,
    CONSTRAINT `FK_detail_penjualan_penjualan_id_penjualan` FOREIGN KEY (`id_penjualan`) REFERENCES `penjualan` (`id_penjualan`) ON DELETE CASCADE
);

CREATE INDEX `ix_batch_fefo_kadaluwarsa` ON `batch_obat` (`tanggal_kadaluwarsa`);

CREATE INDEX `IX_batch_obat_id_obat` ON `batch_obat` (`id_obat`);

CREATE INDEX `IX_batch_obat_id_pemasok` ON `batch_obat` (`id_pemasok`);

CREATE INDEX `IX_detail_penjualan_id_batch` ON `detail_penjualan` (`id_batch`);

CREATE INDEX `IX_detail_penjualan_id_penjualan` ON `detail_penjualan` (`id_penjualan`);

CREATE INDEX `IX_obat_id_kategori` ON `obat` (`id_kategori`);

CREATE INDEX `IX_penjualan_id_pengguna` ON `penjualan` (`id_pengguna`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261104151321_InitialCreate', '10.0.14');

COMMIT;

