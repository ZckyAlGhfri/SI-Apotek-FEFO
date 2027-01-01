-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Jan 01, 2027 at 03:57 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `db_apotek_fefo`
--

-- --------------------------------------------------------

--
-- Table structure for table `audit_log`
--

CREATE TABLE `audit_log` (
  `id_audit` int(11) NOT NULL,
  `waktu_aktivitas` datetime NOT NULL,
  `nama_pengguna` varchar(100) NOT NULL,
  `peran` varchar(20) NOT NULL,
  `modul` varchar(50) NOT NULL,
  `jenis_aksi` varchar(50) NOT NULL,
  `deskripsi_ringkas` text NOT NULL,
  `data_sebelum` text DEFAULT NULL,
  `data_sesudah` text DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `audit_log`
--

INSERT INTO `audit_log` (`id_audit`, `waktu_aktivitas`, `nama_pengguna`, `peran`, `modul`, `jenis_aksi`, `deskripsi_ringkas`, `data_sebelum`, `data_sesudah`) VALUES
(1, '2026-11-27 20:03:11', 'M. Zacky Alghifari', 'Admin', 'Katalog Obat', 'UPDATE', 'Mengubah formulasi ambang batas alert Paracetamol 500mg dari 5 menjadi 8 unit', '{\"StokMin\": 5, \"HargaJual\": 8000}', '{\"StokMin\": 8, \"HargaJual\": 8000}'),
(2, '2026-11-27 20:03:11', 'Denna Agustin', 'Kasir', 'Kasir POS', 'TRANSAKSI_FEFO', 'Menerbitkan nota faktur penjualan #INV-20261105-001 senilai Rp 8.000 (Pemotongan otomatis Batch BTH-PCT-A1)', NULL, '{\"NoFaktur\": \"#INV-20261105-001\", \"TotalBayar\": 8000, \"Items\": \"Paracetamol 500mg (1 Unit)\"}'),
(3, '2026-11-27 20:22:54', 'admin', 'Admin', 'Katalog Obat', 'SOFT_DELETE', 'Menonaktifkan SKU OBT-006 (Antasida Doen Suspensi) dari peredaran apotek', '{\"KodeObat\":\"OBT-006\",\"NamaObat\":\"Antasida Doen Suspensi\",\"HargaJual\":11000.00,\"StokMinimumAlert\":5}', '{\"Status\": \"Dinonaktifkan / Soft Deleted\"}'),
(4, '2026-11-27 21:02:24', 'admin', 'Admin', 'Katalog Obat', 'UPDATE', 'Mengaktifkan kembali SKU OBT-006 (Antasida Doen Suspensi) ke peredaran apotek', '{\"Status\": \"Sebelumnya Dinonaktifkan\"}', '{\"KodeObat\":\"OBT-006\",\"NamaObat\":\"Antasida Doen Suspensi\",\"Status\":\"Aktif Kembali\"}'),
(5, '2026-12-03 23:05:53', 'zacky', 'Admin', 'Audit Shift', 'UPDATE', 'Mengesahkan Sesi Shift #2 (Kasir: 2) dengan status selisih: Rp -40.500', '{\"Status\": \"Menunggu_Audit\"}', '{\"SesiId\":2,\"Status\":\"Disahkan\",\"MetodePenyelesaian\":\"Beban Toleransi Operasional Apotek (Ditanggung Manajemen)\",\"NoBeritaAcara\":\"BA-SELISIH/2026/12/002\"}'),
(6, '2026-12-03 23:06:19', 'zacky', 'Admin', 'Audit Shift', 'UPDATE', 'Mengesahkan Sesi Shift #3 (Kasir: 5) dengan status selisih: Rp 0', '{\"Status\": \"Menunggu_Audit\"}', '{\"SesiId\":3,\"Status\":\"Disahkan\",\"MetodePenyelesaian\":\"Klop (Tanpa Selisih)\",\"NoBeritaAcara\":\"-\"}'),
(7, '2026-12-03 23:07:07', 'zacky', 'Admin', 'Audit Shift', 'UPDATE', 'Mengesahkan Sesi Shift #4 (Kasir: 5) dengan status selisih: Rp 0', '{\"Status\": \"Menunggu_Audit\"}', '{\"SesiId\":4,\"Status\":\"Disahkan\",\"MetodePenyelesaian\":\"Klop (Tanpa Selisih)\",\"NoBeritaAcara\":\"-\"}');

-- --------------------------------------------------------

--
-- Table structure for table `batch_obat`
--

CREATE TABLE `batch_obat` (
  `id_batch` int(11) NOT NULL,
  `id_obat` int(11) NOT NULL,
  `id_pemasok` int(11) NOT NULL,
  `nomor_batch` varchar(50) NOT NULL,
  `tanggal_masuk` date NOT NULL,
  `tanggal_kadaluwarsa` date NOT NULL,
  `stok_sisa` int(11) NOT NULL,
  `harga_beli` decimal(12,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `batch_obat`
--

INSERT INTO `batch_obat` (`id_batch`, `id_obat`, `id_pemasok`, `nomor_batch`, `tanggal_masuk`, `tanggal_kadaluwarsa`, `stok_sisa`, `harga_beli`) VALUES
(1, 1, 1, 'BTH-PCT-A1', '2026-10-10', '2026-11-15', 2, 5200.00),
(2, 1, 1, 'BTH-PCT-A2', '2026-10-30', '2027-01-20', 10, 5200.00),
(3, 2, 2, 'BTH-AMX-09', '2026-10-15', '2026-11-05', 4, 8500.00),
(4, 3, 1, 'BTH-CTZ-77', '2026-10-25', '2026-12-10', 20, 4500.00),
(5, 4, 3, 'BTH-OBH-01', '2026-11-02', '2027-05-18', 8, 17000.00),
(6, 6, 4, 'BTH-ATD-03', '2026-10-18', '2026-12-02', 3, 8500.00),
(7, 7, 2, 'BTH-CFX-88', '2026-10-29', '2027-01-15', 6, 23000.00),
(8, 8, 1, 'BTH-DXM-01', '2026-10-12', '2026-12-08', 20, 3200.00),
(9, 9, 3, 'BTH-OMP-04', '2026-10-28', '2026-12-14', 10, 12500.00),
(10, 10, 1, 'BTH-VTC-90', '2026-11-01', '2027-03-10', 30, 6500.00),
(11, 11, 4, 'BTH-LPR-11', '2026-10-22', '2026-11-28', 18, 2800.00),
(12, 12, 2, 'BTH-ASM-02', '2026-10-26', '2027-01-12', 14, 5900.00),
(13, 13, 1, 'BTH-SLB-55', '2026-10-14', '2026-12-05', 9, 4800.00),
(14, 14, 3, 'BTH-MCD-80', '2026-11-03', '2027-04-19', 7, 12000.00),
(15, 15, 1, 'BTH-CPZ-23', '2026-10-16', '2026-11-16', 1, 3800.00),
(16, 16, 1, 'BTH-BCO-41', '2026-11-01', '2027-02-24', 30, 7800.00),
(17, 17, 4, 'BTH-MTC-07', '2026-10-20', '2026-12-03', 0, 3600.00),
(18, 18, 2, 'BTH-ALP-99', '2026-10-25', '2027-01-21', 16, 7200.00);

-- --------------------------------------------------------

--
-- Table structure for table `detail_penjualan`
--

CREATE TABLE `detail_penjualan` (
  `id_detail` int(11) NOT NULL,
  `id_penjualan` int(11) NOT NULL,
  `id_batch` int(11) NOT NULL,
  `jumlah` int(11) NOT NULL,
  `harga_satuan` decimal(12,2) NOT NULL,
  `subtotal` decimal(12,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `detail_penjualan`
--

INSERT INTO `detail_penjualan` (`id_detail`, `id_penjualan`, `id_batch`, `jumlah`, `harga_satuan`, `subtotal`) VALUES
(1, 1, 1, 1, 8000.00, 8000.00),
(2, 2, 4, 5, 6500.00, 32500.00),
(3, 3, 16, 5, 11500.00, 57500.00),
(4, 4, 16, 3, 11500.00, 34500.00),
(5, 5, 16, 2, 11500.00, 23000.00),
(6, 6, 9, 2, 18000.00, 36000.00);

-- --------------------------------------------------------

--
-- Table structure for table `karantina_obat`
--

CREATE TABLE `karantina_obat` (
  `id_karantina` int(11) NOT NULL,
  `id_batch` int(11) NOT NULL,
  `jumlah_ditarik` int(11) NOT NULL,
  `alasan_penarikan` varchar(255) NOT NULL,
  `tanggal_penarikan` datetime NOT NULL,
  `status_kelayakan` varchar(50) NOT NULL DEFAULT 'Bisa_Retur',
  `status_penyelesaian` varchar(50) NOT NULL DEFAULT 'Diisolasi',
  `tanggal_penyelesaian` datetime DEFAULT NULL,
  `no_berita_acara` varchar(100) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `karantina_obat`
--

INSERT INTO `karantina_obat` (`id_karantina`, `id_batch`, `jumlah_ditarik`, `alasan_penarikan`, `tanggal_penarikan`, `status_kelayakan`, `status_penyelesaian`, `tanggal_penyelesaian`, `no_berita_acara`) VALUES
(1, 4, 15, 'Karantina Dini Menjelang Jendela Retur PBF', '2026-11-27 19:58:30', 'Bisa_Retur', 'Diisolasi', NULL, NULL),
(2, 3, 4, 'Kedaluwarsa Lampau di Gudang (Expired)', '2026-11-27 19:58:30', 'Wajib_Musnah', 'Diisolasi', NULL, NULL),
(3, 17, 11, 'Karantina Dini Menjelang Jendela Retur PBF', '2026-11-27 20:37:51', 'Bisa_Retur', 'Diisolasi', NULL, NULL);

-- --------------------------------------------------------

--
-- Table structure for table `kategori`
--

CREATE TABLE `kategori` (
  `id_kategori` int(11) NOT NULL,
  `nama_kategori` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `kategori`
--

INSERT INTO `kategori` (`id_kategori`, `nama_kategori`) VALUES
(1, 'Analgesik & Antipiretik'),
(2, 'Antibiotik'),
(3, 'Antihistamin'),
(4, 'Sirup & Batuk'),
(5, 'Lambung & Antasida'),
(6, 'Vitamin & Suplemen');

-- --------------------------------------------------------

--
-- Table structure for table `obat`
--

CREATE TABLE `obat` (
  `id_obat` int(11) NOT NULL,
  `id_kategori` int(11) NOT NULL,
  `kode_obat` varchar(20) NOT NULL,
  `nama_obat` varchar(100) NOT NULL,
  `bentuk_sediaan` varchar(50) NOT NULL,
  `harga_jual` decimal(12,2) NOT NULL,
  `stok_minimum_alert` int(11) NOT NULL,
  `is_dihapus` tinyint(1) NOT NULL DEFAULT 0,
  `dihapus_pada` datetime DEFAULT NULL,
  `dihapus_oleh` varchar(100) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `obat`
--

INSERT INTO `obat` (`id_obat`, `id_kategori`, `kode_obat`, `nama_obat`, `bentuk_sediaan`, `harga_jual`, `stok_minimum_alert`, `is_dihapus`, `dihapus_pada`, `dihapus_oleh`) VALUES
(1, 1, 'OBT-001', 'Paracetamol 500mg', 'Tablet', 8000.00, 5, 0, NULL, NULL),
(2, 2, 'OBT-002', 'Amoxicillin 500mg', 'Kapsul', 12000.00, 5, 0, NULL, NULL),
(3, 3, 'OBT-003', 'Cetirizine 10mg', 'Tablet', 6500.00, 10, 0, NULL, NULL),
(4, 4, 'OBT-004', 'OBH Tropica Plus 100ml', 'Sirup', 24000.00, 3, 0, NULL, NULL),
(5, 1, 'OBT-005', 'Ibuprofen 400mg', 'Kaplet', 9500.00, 8, 0, NULL, NULL),
(6, 5, 'OBT-006', 'Antasida Doen Suspensi', 'Suspensi', 11000.00, 5, 0, NULL, NULL),
(7, 2, 'OBT-007', 'Cefixime 100mg', 'Kapsul', 32000.00, 5, 0, NULL, NULL),
(8, 1, 'OBT-008', 'Dexamethasone 0.5mg', 'Tablet', 5000.00, 10, 0, NULL, NULL),
(9, 5, 'OBT-009', 'Omeprazole 20mg', 'Kapsul', 18000.00, 5, 0, NULL, NULL),
(10, 6, 'OBT-010', 'Vitamin C 500mg IPI', 'Tablet', 9000.00, 10, 0, NULL, NULL),
(11, 5, 'OBT-011', 'Loperamide 2mg', 'Tablet', 4500.00, 5, 0, NULL, NULL),
(12, 1, 'OBT-012', 'Asam Mefenamat 500mg', 'Kaplet', 8500.00, 5, 0, NULL, NULL),
(13, 1, 'OBT-013', 'Salbutamol 2mg', 'Tablet', 7000.00, 5, 0, NULL, NULL),
(14, 1, 'OBT-014', 'Micodermal Krim 10g', 'Krim', 17500.00, 3, 0, NULL, NULL),
(15, 1, 'OBT-015', 'Captopril 25mg', 'Tablet', 6000.00, 10, 0, NULL, NULL),
(16, 6, 'OBT-016', 'Vitamin B-Complex IPI', 'Tablet', 11500.00, 10, 0, NULL, NULL),
(17, 5, 'OBT-017', 'Metoclopramide 5mg', 'Tablet', 5500.00, 5, 0, NULL, NULL),
(18, 1, 'OBT-018', 'Allopurinol 100mg', 'Tablet', 10500.00, 5, 0, NULL, NULL);

-- --------------------------------------------------------

--
-- Table structure for table `pemasok`
--

CREATE TABLE `pemasok` (
  `id_pemasok` int(11) NOT NULL,
  `nama_pemasok` varchar(100) NOT NULL,
  `no_telepon` varchar(20) DEFAULT NULL,
  `alamat` text DEFAULT NULL,
  `is_dihapus` tinyint(1) NOT NULL DEFAULT 0,
  `dihapus_pada` datetime DEFAULT NULL,
  `dihapus_oleh` varchar(100) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `pemasok`
--

INSERT INTO `pemasok` (`id_pemasok`, `nama_pemasok`, `no_telepon`, `alamat`, `is_dihapus`, `dihapus_pada`, `dihapus_oleh`) VALUES
(1, 'PT. Kimia Farma Trading & Distribution', '(021) 384-7755', 'Jl. Veteran No. 9, Jakarta Pusat', 0, NULL, NULL),
(2, 'PT. Kalbe Farma Tbk', '(021) 4287-3888', 'Jl. Let. Jend. Suprapto Kav. 4, Cempaka Putih', 0, NULL, NULL),
(3, 'PT. Dexa Medica', '(021) 745-0020', 'Titan Center, Bintaro Jaya Sektor 7', 0, NULL, NULL),
(4, 'PT. Mensa Bina Sukses', '(021) 830-1011', 'Jl. HR Rasuna Said Blok X-5, Kuningan', 0, NULL, NULL);

-- --------------------------------------------------------

--
-- Table structure for table `pengguna`
--

CREATE TABLE `pengguna` (
  `id_pengguna` int(11) NOT NULL,
  `username` varchar(50) NOT NULL,
  `password_hash` varchar(255) NOT NULL,
  `nama_lengkap` varchar(100) NOT NULL,
  `peran` varchar(20) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `pengguna`
--

INSERT INTO `pengguna` (`id_pengguna`, `username`, `password_hash`, `nama_lengkap`, `peran`) VALUES
(1, 'admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Admin Umum', 'Admin'),
(2, 'kasir', 'f02b7c1e519e4fa436147f7e1399974f9510aa9c8e0cb8be29151eb540f9d214', 'Kasir Umum', 'Kasir'),
(3, 'zacky', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'M. Zacky Alghifari', 'Admin'),
(4, 'syauki', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Abdulah Syauki', 'Admin'),
(5, 'komala', 'f02b7c1e519e4fa436147f7e1399974f9510aa9c8e0cb8be29151eb540f9d214', 'Komala Dewi', 'Kasir'),
(6, 'denna', 'f02b7c1e519e4fa436147f7e1399974f9510aa9c8e0cb8be29151eb540f9d214', 'Denna Agustin', 'Kasir'),
(7, 'nazla', 'f02b7c1e519e4fa436147f7e1399974f9510aa9c8e0cb8be29151eb540f9d214', 'Nazla Khoerunisa', 'Kasir');

-- --------------------------------------------------------

--
-- Table structure for table `penjualan`
--

CREATE TABLE `penjualan` (
  `id_penjualan` int(11) NOT NULL,
  `id_pengguna` int(11) NOT NULL,
  `id_sesi` int(11) DEFAULT NULL,
  `no_faktur` varchar(50) NOT NULL,
  `tanggal_transaksi` datetime(6) NOT NULL,
  `total_bayar` decimal(12,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `penjualan`
--

INSERT INTO `penjualan` (`id_penjualan`, `id_pengguna`, `id_sesi`, `no_faktur`, `tanggal_transaksi`, `total_bayar`) VALUES
(1, 2, 2, '#INV-20261105-001', '2026-11-05 12:28:31.969707', 8000.00),
(2, 2, 2, '#INV-20261115-001', '2026-11-15 20:41:46.119536', 32500.00),
(3, 2, 2, '#INV-20261127-001', '2026-11-27 19:44:26.551538', 57500.00),
(4, 2, 2, '#INV-20261202-001', '2026-12-02 19:08:06.364951', 34500.00),
(5, 5, 3, '#INV-20261203-001', '2026-12-03 21:26:04.449388', 23000.00),
(6, 5, 4, '#INV-20261203-002', '2026-12-03 22:49:32.443018', 36000.00);

-- --------------------------------------------------------

--
-- Table structure for table `sesi_shift`
--

CREATE TABLE `sesi_shift` (
  `id_sesi` int(11) NOT NULL,
  `id_pengguna` int(11) NOT NULL,
  `waktu_buka` datetime NOT NULL,
  `waktu_tutup` datetime DEFAULT NULL,
  `modal_awal` decimal(12,2) NOT NULL DEFAULT 100000.00,
  `total_penjualan_tunai` decimal(12,2) NOT NULL DEFAULT 0.00,
  `total_penjualan_qris` decimal(12,2) NOT NULL DEFAULT 0.00,
  `total_fisik_laci` decimal(12,2) DEFAULT NULL,
  `selisih_kas` decimal(12,2) DEFAULT NULL,
  `status` varchar(30) NOT NULL DEFAULT 'Aktif',
  `catatan_kasir` text DEFAULT NULL,
  `metode_penyelesaian` varchar(50) DEFAULT NULL,
  `no_berita_acara` varchar(100) DEFAULT NULL,
  `catatan_supervisor` text DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `sesi_shift`
--

INSERT INTO `sesi_shift` (`id_sesi`, `id_pengguna`, `waktu_buka`, `waktu_tutup`, `modal_awal`, `total_penjualan_tunai`, `total_penjualan_qris`, `total_fisik_laci`, `selisih_kas`, `status`, `catatan_kasir`, `metode_penyelesaian`, `no_berita_acara`, `catatan_supervisor`) VALUES
(1, 2, '2026-11-15 20:19:55', '2026-11-15 20:42:15', 100000.00, 32500.00, 0.00, 122500.00, -10000.00, 'Disahkan', '', 'Potong Gaji Kasir / Piutang Karyawan', 'BA-SELISIH/2026/XI/985', 'nyao ah'),
(2, 2, '2026-11-05 12:28:31', '2026-12-03 21:24:01', 100000.00, 132500.00, 0.00, 192000.00, -40500.00, 'Disahkan', '-', 'Beban Toleransi Operasional Apotek (Ditanggung Man', 'BA-SELISIH/2026/12/002', '-'),
(3, 5, '2026-12-03 08:00:00', '2026-12-03 21:26:39', 100000.00, 23000.00, 0.00, 123000.00, 0.00, 'Disahkan', '-', 'Klop (Tanpa Selisih)', '-', 'Kas fisik 100% klop dengan catatan sistem.'),
(4, 5, '2026-12-03 22:49:13', '2026-12-03 22:50:03', 100000.00, 36000.00, 0.00, 136000.00, 0.00, 'Disahkan', '-', 'Klop (Tanpa Selisih)', '-', 'Kas fisik 100% klop dengan catatan sistem.');

-- --------------------------------------------------------

--
-- Table structure for table `__efmigrationshistory`
--

CREATE TABLE `__efmigrationshistory` (
  `MigrationId` varchar(150) NOT NULL,
  `ProductVersion` varchar(32) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `__efmigrationshistory`
--

INSERT INTO `__efmigrationshistory` (`MigrationId`, `ProductVersion`) VALUES
('20261104151321_InitialCreate', '10.0.14');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `audit_log`
--
ALTER TABLE `audit_log`
  ADD PRIMARY KEY (`id_audit`);

--
-- Indexes for table `batch_obat`
--
ALTER TABLE `batch_obat`
  ADD PRIMARY KEY (`id_batch`),
  ADD KEY `ix_batch_fefo_kadaluwarsa` (`tanggal_kadaluwarsa`),
  ADD KEY `IX_batch_obat_id_obat` (`id_obat`),
  ADD KEY `IX_batch_obat_id_pemasok` (`id_pemasok`);

--
-- Indexes for table `detail_penjualan`
--
ALTER TABLE `detail_penjualan`
  ADD PRIMARY KEY (`id_detail`),
  ADD KEY `IX_detail_penjualan_id_batch` (`id_batch`),
  ADD KEY `IX_detail_penjualan_id_penjualan` (`id_penjualan`);

--
-- Indexes for table `karantina_obat`
--
ALTER TABLE `karantina_obat`
  ADD PRIMARY KEY (`id_karantina`),
  ADD KEY `fk_karantina_batch` (`id_batch`);

--
-- Indexes for table `kategori`
--
ALTER TABLE `kategori`
  ADD PRIMARY KEY (`id_kategori`);

--
-- Indexes for table `obat`
--
ALTER TABLE `obat`
  ADD PRIMARY KEY (`id_obat`),
  ADD KEY `IX_obat_id_kategori` (`id_kategori`);

--
-- Indexes for table `pemasok`
--
ALTER TABLE `pemasok`
  ADD PRIMARY KEY (`id_pemasok`);

--
-- Indexes for table `pengguna`
--
ALTER TABLE `pengguna`
  ADD PRIMARY KEY (`id_pengguna`);

--
-- Indexes for table `penjualan`
--
ALTER TABLE `penjualan`
  ADD PRIMARY KEY (`id_penjualan`),
  ADD KEY `IX_penjualan_id_pengguna` (`id_pengguna`),
  ADD KEY `fk_penjualan_sesi` (`id_sesi`);

--
-- Indexes for table `sesi_shift`
--
ALTER TABLE `sesi_shift`
  ADD PRIMARY KEY (`id_sesi`),
  ADD KEY `fk_sesi_pengguna` (`id_pengguna`);

--
-- Indexes for table `__efmigrationshistory`
--
ALTER TABLE `__efmigrationshistory`
  ADD PRIMARY KEY (`MigrationId`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `audit_log`
--
ALTER TABLE `audit_log`
  MODIFY `id_audit` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=8;

--
-- AUTO_INCREMENT for table `batch_obat`
--
ALTER TABLE `batch_obat`
  MODIFY `id_batch` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=19;

--
-- AUTO_INCREMENT for table `detail_penjualan`
--
ALTER TABLE `detail_penjualan`
  MODIFY `id_detail` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT for table `karantina_obat`
--
ALTER TABLE `karantina_obat`
  MODIFY `id_karantina` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `kategori`
--
ALTER TABLE `kategori`
  MODIFY `id_kategori` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT for table `obat`
--
ALTER TABLE `obat`
  MODIFY `id_obat` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=19;

--
-- AUTO_INCREMENT for table `pemasok`
--
ALTER TABLE `pemasok`
  MODIFY `id_pemasok` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT for table `pengguna`
--
ALTER TABLE `pengguna`
  MODIFY `id_pengguna` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=8;

--
-- AUTO_INCREMENT for table `penjualan`
--
ALTER TABLE `penjualan`
  MODIFY `id_penjualan` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT for table `sesi_shift`
--
ALTER TABLE `sesi_shift`
  MODIFY `id_sesi` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `batch_obat`
--
ALTER TABLE `batch_obat`
  ADD CONSTRAINT `FK_batch_obat_obat_id_obat` FOREIGN KEY (`id_obat`) REFERENCES `obat` (`id_obat`) ON DELETE CASCADE,
  ADD CONSTRAINT `FK_batch_obat_pemasok_id_pemasok` FOREIGN KEY (`id_pemasok`) REFERENCES `pemasok` (`id_pemasok`) ON DELETE CASCADE;

--
-- Constraints for table `detail_penjualan`
--
ALTER TABLE `detail_penjualan`
  ADD CONSTRAINT `FK_detail_penjualan_batch_obat_id_batch` FOREIGN KEY (`id_batch`) REFERENCES `batch_obat` (`id_batch`),
  ADD CONSTRAINT `FK_detail_penjualan_penjualan_id_penjualan` FOREIGN KEY (`id_penjualan`) REFERENCES `penjualan` (`id_penjualan`) ON DELETE CASCADE;

--
-- Constraints for table `karantina_obat`
--
ALTER TABLE `karantina_obat`
  ADD CONSTRAINT `fk_karantina_batch` FOREIGN KEY (`id_batch`) REFERENCES `batch_obat` (`id_batch`) ON DELETE CASCADE;

--
-- Constraints for table `obat`
--
ALTER TABLE `obat`
  ADD CONSTRAINT `FK_obat_kategori_id_kategori` FOREIGN KEY (`id_kategori`) REFERENCES `kategori` (`id_kategori`) ON DELETE CASCADE;

--
-- Constraints for table `penjualan`
--
ALTER TABLE `penjualan`
  ADD CONSTRAINT `FK_penjualan_pengguna_id_pengguna` FOREIGN KEY (`id_pengguna`) REFERENCES `pengguna` (`id_pengguna`) ON DELETE CASCADE,
  ADD CONSTRAINT `fk_penjualan_sesi` FOREIGN KEY (`id_sesi`) REFERENCES `sesi_shift` (`id_sesi`) ON DELETE SET NULL;

--
-- Constraints for table `sesi_shift`
--
ALTER TABLE `sesi_shift`
  ADD CONSTRAINT `fk_sesi_pengguna` FOREIGN KEY (`id_pengguna`) REFERENCES `pengguna` (`id_pengguna`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
