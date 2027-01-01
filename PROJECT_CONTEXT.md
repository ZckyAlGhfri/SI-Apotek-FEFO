# PROJECT_CONTEXT.md — Dokumen Serah Terima Teknis & Konteks Proyek
**Proyek:** Sistem Informasi Penjualan Apotek Berbasis FEFO (*PharmaSentinel*)  
**Repositori GitHub:** `SI-Apotek-FEFO`  
**Institusi:** Program Studi Sistem Informasi, Institut Teknologi Al-Muhajirin (ITM) Purwakarta (2026)  
**Tim Pengembang (Kelompok 6):**
1. `2457201053` — Muhammad Zacky Alghifari (*Lead / Fullstack*)
2. `2457201019` — Abdulah Syauki (*Backend Developer*)
3. `2457201036` — Komala Dewi (*Frontend Developer*)
4. `2457201020` — Nazla Khoerunisa (*QA 1*)
5. `2457201017` — Denna Agustin (*QA 2*)

---

## 1. KONTEKS PENGGUNA & BATASAN KERJA (WAJIB DIPATUHI)

1. **Status Proyek & Target Operasional:**
   * Ini adalah proyek tugas jangka panjang mata kuliah (rekayasa perangkat lunak / pemrograman C#).
   * Presentasi dan evaluasi oleh dosen penguji dilakukan secara **lokal (`localhost`)** melalui *sharescreen* / demo langsung.
   * **TIDAK perlu deploy ke cloud** (Azure, AWS, GCP, Railway, Vercel, atau layanan hosting berbayar/gratis mana pun).
2. **Stack & Database Final (Terkunci):**
   * **Database:** **MySQL / MariaDB lokal via XAMPP + phpMyAdmin** (`Server=localhost;Port=3306;Database=db_apotek_fefo;User=root;Password=;`).
   * **HeidiSQL DILARANG digunakan lagi:** Pengguna pernah mengalami insiden kebingungan/tabel hilang saat memakai HeidiSQL dan telah memutuskan 100% hanya menggunakan **XAMPP + phpMyAdmin**.
   * **DILARANG menyarankan migrasi database atau autentikasi:** Abaikan dan jangan pernah mengusulkan migrasi ke SQL Server (SSMS), Cloud SQL, PostgreSQL, SQLite, Firestore, Supabase, atau Firebase Auth.
3. **Tujuan & Kondisi Transisi Saat Ini:**
   * Pengembangan proyek sempat tertunda beberapa waktu (sekitar Desember 2026–Januari 2027) karena padatnya jadwal pengguna.
   * Proyek dilanjutkan melalui **Google AI Studio (menu Apps)** agar terhubung langsung dengan repositori GitHub `SI-Apotek-FEFO` sehingga perubahan kode dapat diedit/didorong secara terintegrasi tanpa copy-paste manual yang rawan human error (salah posisi kurung kurawal atau tertinggal bagian kode).
4. **Sikap Kerja Wajib AI:**
   * **Jangan menjadi "yes-man":** Evaluasi setiap permintaan secara kritis; jika ada celah logika bisnis (FEFO, integritas stok, celah fraud kasir, akuntansi shift, race condition, keamanan otorisasi), sampaikan risikonya beserta solusi teknis terlebih dahulu.
   * **Selalu lakukan audit dampak 4 lapisan** (Data/Model, Backend/Otorisasi, Frontend/Navigasi lintas halaman, Keterkaitan Lintas Fitur) sebelum menulis kode agar tidak terjadi revisi setengah-setengah.
   * **Anti-Halusinasi:** Selalu baca file aktual di repositori GitHub sebelum memodifikasi kode, karena mungkin ada bagian yang belum tersinkron antara kode lokal terakhir pengguna dengan isi repo GitHub.

---

## 2. RINGKASAN ARSITEKTUR & STATUS TERAKHIR

### 2.1 Teknologi, Library, dan Lingkungan Pengembangan
* **Framework Backend:** C# **ASP.NET Core MVC** menargetkan **`.NET 10` (`net10.0`)** (SDK terpasang di laptop pengguna: `10.0.301`). *Catatan: Dokumen SRS/Blueprint awal sempat menyebut .NET 8, namun saat scaffolding `dotnet new mvc` template lokal hanya mendukung `net9.0`/`net10.0`, sehingga proyek berjalan di **`net10.0`**.*
* **Editor & Jalur Lokal:** Visual Studio Code (`C:\Users\ZckyAlGhfri\Documents\Projects\SI-Apotek-FEFO\PharmaSentinel`), dijalankan via CLI `dotnet build` dan `dotnet run`.
* **ORM & Provider MySQL (Penting!):**
  * Menggunakan **`MySql.EntityFrameworkCore`** (Provider resmi dari Oracle) bersama `Microsoft.EntityFrameworkCore.Design` dan `Microsoft.EntityFrameworkCore.Tools`.
  * **Mengapa tidak pakai Pomelo?** `Pomelo.EntityFrameworkCore.MySql` (mentok v9.0.0) bentrok dengan EF Core 10 (`MissingMethodException: AbstractionsStrings.ArgumentIsEmpty`), sehingga diganti permanen ke Oracle `MySql.EntityFrameworkCore` (`options.UseMySQL(connectionString)`).
* **Frontend & UI Libraries:**
  * Razor Views (`.cshtml`), Vanilla JavaScript, Custom CSS (`wwwroot/css/pharmasentinel.css`), Bootstrap `5.3.2` (CDN), Bootstrap Icons `1.11.1` (CDN), Google Fonts `Plus Jakarta Sans`.
* **Autentikasi & Keamanan:**
  * **Cookie Authentication** (`CookieAuthenticationDefaults.AuthenticationScheme`, `ExpireTimeSpan = 8 hours`, `LoginPath = "/Account/Login"`, `AccessDeniedPath = "/Account/AccessDenied"`).
  * Password hashing menggunakan **SHA-256 lowercase hex** (`DbInitializer.HashPassword` di C# dan `SHA2('...', 256)` di MySQL).
* **Keunikan & Kendala Teknis Provider yang Harus Diketahui AI Selanjutnya:**
  1. **Migrasi EF Core CLI (`dotnet ef database update`) GAGAL di MariaDB XAMPP:** Provider Oracle mengeksekusi `SELECT GET_LOCK('__EFMigrationsLock', -1);` yang mengembalikan `DBNull` di MariaDB, memicu `InvalidCastException`. **Solusi baku proyek ini:** Skema perubahan database dieksekusi langsung melalui skrip SQL di **phpMyAdmin**, bukan via `dotnet ef database update`.
  2. **Tipe Tanggal `DateOnly` Error di Oracle Reader:** Driver `MySql.Data` melempar `InvalidCastException: Unable to cast object of type 'System.DateTime' to type 'System.DateOnly'`. Semua kolom `DATE` di Entity C# **WAJIB menggunakan `DateTime`**, dilarang menggunakan `DateOnly`.
  3. **Locale Koma Desimal Windows Indonesia:** Pencetakan angka desimal C# langsung ke JS inline menghasilkan koma (`13000,00`) yang memicu *SyntaxError* di JS. Seluruh data C# ke JS **WAJIB diserialisasi menggunakan `@Html.Raw(System.Text.Json.JsonSerializer.Serialize(...))`**.
  4. **Escape `@media` di Razor:** Penulisan CSS media query di dalam file `.cshtml` wajib menggunakan dobel `@@` (`@@media print`).
  5. **Format Hari/Bulan Cetak Indonesia:** Server Windows default mencetak `Thursday`/`December`. Seluruh tanggal cetak dokumen resmi **WAJIB** menggunakan `new System.Globalization.CultureInfo("id-ID")`.

### 2.2 Struktur Folder Proyek (`PharmaSentinel/`)
```text
SI-Apotek-FEFO/
├── docs/                                # Dokumen SRS, ERD (.drawio/.png/PDF), UIUX_Blueprint
└── PharmaSentinel/                      # Project Utama ASP.NET Core MVC (.NET 10)
    ├── Controllers/
    │   ├── AccountController.cs         # Login, Logout, (AccessDenied di Checkpoint 2A)
    │   ├── AdminController.cs           # Dashboard, MasterKatalog, PenerimaanBatch, AuditShift, DetailAuditShift, Karantina, AuditTrail, Cetak*
    │   ├── HomeController.cs            # Default template
    │   └── KasirController.cs           # Index (POS), BukaShiftBaru, Checkout, RiwayatShift, CekStok, ProsesTutupShift, CetakStruk
    ├── Data/
    │   ├── AppDbContext.cs              # 10 DbSet + Index FEFO + DeleteBehavior.Restrict + Global Query Filter Soft Delete
    │   └── DbInitializer.cs             # Auto-seeder & SHA256 HashPassword
    ├── DTOs/
    │   └── TransaksiDTOs.cs             # CheckoutRequestDto, CheckoutResultDto, ItemStrukDto, BatchAlokasiDetailDto
    ├── Migrations/                      # Migrasi EF Core awal (InitialCreate - sudah tertinggal dari perubahan SQL manual)
    ├── Models/
    │   ├── Entities/
    │   │   ├── AuditLog.cs
    │   │   ├── BatchObat.cs
    │   │   ├── DetailPenjualan.cs
    │   │   ├── KarantinaObat.cs
    │   │   ├── Kategori.cs
    │   │   ├── Obat.cs
    │   │   ├── Pemasok.cs
    │   │   ├── Pengguna.cs
    │   │   ├── Penjualan.cs
    │   │   └── SesiShift.cs
    │   └── ViewModels/
    │       ├── AdminAuditShiftViewModel.cs
    │       ├── AdminAuditTrailViewModel.cs
    │       ├── AdminDashboardViewModel.cs
    │       ├── AdminKarantinaViewModel.cs
    │       ├── AdminMasterKatalogViewModel.cs
    │       ├── AdminPenerimaanBatchViewModel.cs
    │       ├── KasirPosViewModel.cs
    │       └── LoginViewModel.cs
    ├── Services/
    │   ├── IAuditService.cs & AuditService.cs
    │   └── IFEFOEngineService.cs & FEFOEngineService.cs
    ├── Views/
    │   ├── Account/ (Login.cshtml, AccessDenied.cshtml [CP 2A])
    │   ├── Admin/ (AuditShift, DetailAuditShift, AuditTrail, CetakAuditShift, CetakBapPemusnahan, CetakSuratRetur, Dashboard, Karantina, MasterKatalog, PenerimaanBatch)
    │   ├── Kasir/ (Index, RiwayatShift, CekStok, CetakStruk)
    │   └── Shared/ (_Layout.cshtml, _NavbarAdmin.cshtml, _NavbarKasir.cshtml)
    ├── wwwroot/
    │   ├── css/pharmasentinel.css       # Master Design System Editorial Light Cockpit
    │   └── js/
    │       ├── navbar.js                # Dynamic Island hover debounce, persistent lock localStorage, mobile tap
    │       └── pharma-alert.js          # PharmaAlert v2.2 override window.alert & confirm
    ├── appsettings.json
    └── Program.cs
```

### 2.3 Daftar Fitur yang SUDAH Selesai & Terkonfirmasi Berjalan
1. **Autentikasi & Login Bersih (`Account/Login`):** Form login tanpa tombol pintas demo (sudah dibersihkan), terhubung ke tabel `pengguna` dengan hash SHA-256. Tersedia akun legacy (`admin`/`admin123` -> Admin Umum, `kasir`/`kasir123` -> Kasir Umum) serta 5 akun anggota tim (`zacky`, `syauki` password `admin123`; `komala`, `denna`, `nazla` password `kasir123`). Nama lengkap di navbar diambil dari `ClaimTypes.GivenName`.
2. **Core FEFO Engine (`FEFOEngineService`):** Memvalidasi kasir memiliki shift `Aktif`, menyaring batch (`StokSisa > 0 && TanggalKadaluwarsa > today`), mengurutkan `TanggalKadaluwarsa ASC`, memotong multi-batch otomatis (*Split-Batch*), mengikat transaksi ke `IdSesi`, dan membungkus seluruhnya dalam transaksi database ACID (`BeginTransactionAsync`, `CommitAsync`, `RollbackAsync`).
3. **Domain Kasir Lengkap:**
   * **Meja Kasir POS (`/Kasir/Index`):** Gerbang "Buka Shift Baru" (*Admin-Locked Float* Rp 100.000 read-only), Omni-search, chip filter kategori, grid kartu 3 kolom kelipatan 3 (default 6, pilihan 6/9/12/15) dengan ribbon warna kategori, panel kanan adaptif rata bawah (*flush bottom*) dengan status shift real-time & keranjang dengan preview alokasi split-batch FEFO, guardrail anti-overstock, dan checkout langsung ke MySQL.
   * **Riwayat Shift (`/Kasir/RiwayatShift`):** Menampilkan transaksi khusus `IdSesi` yang sedang aktif (ter-reset otomatis menjadi 0 setelah tutup shift), tombol tutup shift hilang saat tidak ada shift aktif (mencegah klik ganda), modal Serah Terima Tutup Shift (*Blind Close* input fisik uang laci), modal pratinjau & cetak thermal (`/Kasir/CetakStruk`).
   * **Cek Stok (`/Kasir/CekStok`):** Katalog *read-only* tanpa harga beli/PBF, indikator stok 3 level warna (Merah Kritis $\le 2$, Kuning Menipis $\le$ Ambang Min, Hijau Aman), filter kategori, sorting termasuk berdasarkan ED terdekat FEFO, dan page size selector.
4. **Domain Admin Berjalan:**
   * **Dashboard Eksekutif (`/Admin/Dashboard`):** Valuasi stok fisik ($\sum \text{stok} \times \text{harga beli}$), jumlah batch kritis ($\le 30$ hari) dan waspada (31–90 hari), timeline ribbon gradasi, tabel radar antrean FEFO dengan Single Data Pipeline (search, filter zona risiko, sort modal/ED/stok/nama, page size 5/10/15).
   * **Master Katalog & Pemasok (`/Admin/MasterKatalog`):** 2 Tab (Master SKU Obat & Master Pemasok PBF), tambah obat baru, atur ambang alert & harga jual, tambah PBF baru, Soft Delete SKU & fitur pulihkan/aktifkan kembali SKU (`PulihkanObat`), toolbar filter status (Aktif / Arsip / Semua).
   * **Penerimaan Batch (`/Admin/PenerimaanBatch`):** Form surat jalan PBF + modal quick-add PBF baru, validasi tolak ED lampau (`<= today`), koreksi typo batch, fitur *Tarik Karantina Manual* (memotong stok rak kasir dan mencatat ke `karantina_obat`), filter stok aktif vs habis (0 unit), dan penguncian tombol Karantina saat stok `0`.
   * **Audit Shift Master-Detail (`/Admin/AuditShift` & `/Admin/DetailAuditShift`):** Daftar antrean shift kasir dengan penguncian kronologis **FIFO** (shift baru terkunci sampai shift terlama `Menunggu_Audit` selesai diaudit), tampilan detail rekonsiliasi *Blind Close*, pembedaan **Selisih Kurang / Tekor** (merah: ganti tunai/potong gaji/beban apotek) vs **Selisih Lebih / Surplus** (amber: setor ke brankas/kas titipan/koreksi nota), verifikasi log batch FEFO per sesi, dan cetak dokumen A4 (`/Admin/CetakAuditShift`) berbahasa Indonesia (`CultureInfo("id-ID")`).
   * **Karantina ED (`/Admin/Karantina`):** Mengikuti hukum CDOB/BPOM. Obat *Near-ED* tombol `Retur PBF` aktif (membuka modal cetak `/Admin/CetakSuratRetur`); obat *Expired* / *Recall BPOM* tombol `Retur PBF` terkunci/disabled dan mewajibkan `Musnahkan Resmi` (membuka modal cetak `/Admin/CetakBapPemusnahan`).
   * **Jejak Audit Forensik (`/Admin/AuditTrail`):** Tabel log aktivitas dengan filter modul, filter aksi, search, sort, pagination, serta **Modal Inspeksi Forensik (Data Diff)** berformat kartu human-readable (bukan JSON mentah).
5. **UI/UX & Komponen Global:**
   * *Dynamic Island* melayang (lebar 1260px saat mekar, jeda tutup 400ms, tombol gembok satelit persisten via `localStorage`, mobile tap-to-expand tanpa terlempar ke login).
   * *PharmaAlert Engine v2.2*: Menggantikan `window.alert()`, notifikasi biasa memiliki countdown 5 detik + pill progress bar inline + tombol eksplisit `[ Jeda Waktu ]`, sedangkan dialog `confirm` **bebas timer** (0% risiko auto-eksekusi).
   * Global subtle footer di `_Layout.cshtml`.

### 2.4 Daftar Bug, Celah Alur, atau Fitur yang Terakhir Kali Sedang Dikerjakan / Tertunda
1. **Checkpoint 2A (Baru diberikan instruksinya pada pesan terakhir, BELUM dikonfirmasi dieksekusi user):**
   * Penambahan kolom `is_aktif` pada tabel `pengguna` di MySQL dan perubahan `peran` akun `syauki` menjadi `'Gudang'`.
   * Penghapusan method `QuickLogin(string role)` di `AccountController.cs` (saat ini masih menjadi **celah keamanan kritis** karena siapa saja bisa bypass login lewat URL `/Account/QuickLogin?role=Admin`).
   * Penambahan validasi `!user.IsAktif` saat login dan pembuatan `AccessDenied()` + `Views/Account/AccessDenied.cshtml` (saat ini error 403 berujung 404).
   * Penambahan `.IgnoreQueryFilters()` pada query historis (`RiwayatShift`, `CetakStruk`, `DetailAuditShift`, `Karantina`, `CetakSuratRetur`, `CetakBapPemusnahan`) agar obat yang di-soft delete tidak berubah namanya menjadi `"Obat"` pada catatan transaksi lama.
2. **Checkpoint 2B, 3, 4, dan 5:** Seluruhnya masih dalam rencana (belum diimplementasikan). Rinciannya dijelaskan pada Bagian 4.

---

## 3. SKEMA DATABASE & ATURAN BISNIS INTI

### 3.1 Skema Database MySQL Lokal (`db_apotek_fefo`)
Total **10 Tabel Relasional** (7 tabel ERD awal + 3 tabel tambahan hasil pengembangan alur nyata):

1. **`kategori`**: `id_kategori` (PK, AI), `nama_kategori` (VARCHAR 50).
2. **`pemasok`**: `id_pemasok` (PK, AI), `nama_pemasok` (VARCHAR 100), `no_telepon` (VARCHAR 20), `alamat` (TEXT), `is_dihapus` (TINYINT 1, default 0), `dihapus_pada` (DATETIME NULL), `dihapus_oleh` (VARCHAR 100 NULL).
3. **`obat`**: `id_obat` (PK, AI), `id_kategori` (FK -> `kategori`), `kode_obat` (VARCHAR 20), `nama_obat` (VARCHAR 100), `bentuk_sediaan` (VARCHAR 50), `harga_jual` (DECIMAL 12,2), `stok_minimum_alert` (INT), `is_dihapus` (TINYINT 1, default 0), `dihapus_pada` (DATETIME NULL), `dihapus_oleh` (VARCHAR 100 NULL).
4. **`batch_obat`**: `id_batch` (PK, AI), `id_obat` (FK -> `obat`), `id_pemasok` (FK -> `pemasok`), `nomor_batch` (VARCHAR 50), `tanggal_masuk` (DATE), `tanggal_kadaluwarsa` (DATE, Index `ix_batch_fefo_kadaluwarsa`), `stok_sisa` (INT), `harga_beli` (DECIMAL 12,2).
5. **`pengguna`**: `id_pengguna` (PK, AI), `username` (VARCHAR 50), `password_hash` (VARCHAR 255, SHA-256 hex), `nama_lengkap` (VARCHAR 100), `peran` (VARCHAR 20: `'Admin'`, `'Gudang'`, `'Kasir'`), `is_aktif` (TINYINT 1, default 1 — *terkait CP 2A*).
6. **`sesi_shift`**: `id_sesi` (PK, AI), `id_pengguna` (FK -> `pengguna`), `waktu_buka` (DATETIME), `waktu_tutup` (DATETIME NULL), `modal_awal` (DECIMAL 12,2 default 100000.00), `total_penjualan_tunai` (DECIMAL 12,2), `total_penjualan_qris` (DECIMAL 12,2), `total_fisik_laci` (DECIMAL 12,2 NULL), `selisih_kas` (DECIMAL 12,2 NULL), `status` (VARCHAR 30: `'Aktif'`, `'Menunggu_Audit'`, `'Disahkan'`), `catatan_kasir` (TEXT NULL), `metode_penyelesaian` (VARCHAR 50 NULL), `no_berita_acara` (VARCHAR 100 NULL), `catatan_supervisor` (TEXT NULL).
7. **`penjualan`**: `id_penjualan` (PK, AI), `id_pengguna` (FK -> `pengguna`), `id_sesi` (FK -> `sesi_shift`, NULLABLE dengan `ON DELETE SET NULL`), `no_faktur` (VARCHAR 50), `tanggal_transaksi` (DATETIME), `total_bayar` (DECIMAL 12,2).
8. **`detail_penjualan`**: `id_detail` (PK, AI), `id_penjualan` (FK -> `penjualan`), `id_batch` (FK -> `batch_obat`, `ON DELETE RESTRICT`), `jumlah` (INT), `harga_satuan` (DECIMAL 12,2), `subtotal` (DECIMAL 12,2).
9. **`karantina_obat`**: `id_karantina` (PK, AI), `id_batch` (FK -> `batch_obat`), `jumlah_ditarik` (INT), `alasan_penarikan` (VARCHAR 255), `tanggal_penarikan` (DATETIME), `status_kelayakan` (VARCHAR 50: `'Bisa_Retur'`, `'Wajib_Musnah'`), `status_penyelesaian` (VARCHAR 50: `'Diisolasi'`, `'Diretur'`, `'Dimusnahkan'`), `tanggal_penyelesaian` (DATETIME NULL), `no_berita_acara` (VARCHAR 100 NULL).
10. **`audit_log`**: `id_audit` (PK, AI), `waktu_aktivitas` (DATETIME), `nama_pengguna` (VARCHAR 100), `peran` (VARCHAR 20), `modul` (VARCHAR 50), `jenis_aksi` (VARCHAR 50), `deskripsi_ringkas` (TEXT), `data_sebelum` (TEXT NULL), `data_sesudah` (TEXT NULL).

### 3.2 Aturan Bisnis Wajib yang Tidak Boleh Rusak
1. **FEFO Murni & Split-Batch:** Pemotongan stok wajib menyaring `StokSisa > 0 && TanggalKadaluwarsa > Today`, mengurutkan `TanggalKadaluwarsa ASC`, memecah ke batch berikutnya jika stok batch terdepan tidak cukup, mencatat `IdBatch` spesifik di `DetailPenjualan`, dan berjalan dalam `BeginTransactionAsync()` (ACID).
2. **Separation of Duties (SoD):** Kasir **HARAM melihat harga beli modal dan nama distributor (PBF)**. Staf Gudang **HARAM mengakses audit keuangan kasir dan jejak audit staf**.
3. **Shift Berbasis Sesi (`IdSesi`) & Admin-Locked Float:**
   * Shift TIDAK boleh terikat pada jam kalender kaku (`now.Date`) agar shift malam & pengisian data antar-hari tidak hilang/terhitung ganda.
   * Modal awal laci (`ModalAwal = 100000`) **bersifat read-only bagi kasir** (tidak boleh diedit oleh kasir untuk mencegah fraud penutupan selisih kas).
   * Tutup shift menggunakan *Blind Close* (kasir menginput fisik uang tanpa tahu nominal hitungan sistem).
   * Menutup shift langsung mengisolasi sesi; kasir tidak bisa mengklik tutup shift dua kali dan transaksi kasir kembali ke 0 sampai kasir membuka shift baru.
4. **Antrean Audit Shift FIFO Kronologis:** Supervisor **dilarang mengaudit/mengesahkan shift yang lebih baru jika masih ada shift yang lebih tua berstatus `Menunggu_Audit`**. Modal penyelesaian wajib membedakan logika **Selisih Kurang (Tekor)** dan **Selisih Lebih (Surplus)**.
5. **Kepatuhan CDOB / BPOM di Karantina:**
   * Obat `Expired` (`daysLeft <= 0` atau alasan mengandung *Expired/Kedaluwarsa* atau *Batch Recall BPOM*) **DITOLAK PBF**: tombol `Retur PBF` wajib *disabled*, hanya `Musnahkan Resmi` (BAP) yang aktif.
   * Obat *Near-ED* / cacat fisik dini: tombol `Retur PBF` aktif, tombol `Musnahkan` *disabled*.
6. **Zero Hard-Delete:** Data obat, pemasok, batch, dan akun staf yang pernah bertransaksi tidak boleh dihapus permanen (`DELETE FROM`), melainkan wajib menggunakan **Soft Delete** (`is_dihapus = 1` / `is_aktif = 0`).
7. **Penomoran Dokumen Resmi:**
   * Faktur Kasir: `#INV-yyyyMMdd-xxx`
   * Berita Acara Shift: `BA-SHIFT/yyyy/MM/xxx` (jika klop), `BA-SELISIH/yyyy/MM/xxx` (jika kurang), `BA-SURPLUS/yyyy/MM/xxx` (jika lebih).
   * Surat Retur PBF: `RET-yyyy/XI/xxx` (atau bulan berjalan).
   * BAP Pemusnahan BPOM: `BAP-BPOM/yyyy/XI/xxx`.

---

## 4. RENCANA & KEPUTUSAN BARU YANG HARUS DIEKSEKUSI

Berikut adalah lanjutan roadmap yang sudah disepakati secara berurutan:

### 4.1 Selesaikan & Verifikasi Checkpoint 2A (Keamanan & Integritas Filter)
* Pastikan query SQL `is_aktif` di `pengguna` & update peran `syauki = 'Gudang'` sudah dijalankan di phpMyAdmin.
* Pastikan `QuickLogin` dihapus dari `AccountController.cs`, `AccessDenied.cshtml` terpasang, validasi `IsAktif` berjalan, dan `.IgnoreQueryFilters()` terpasang pada seluruh query historis/cetak.

### 4.2 Eksekusi Checkpoint 2B: Pemisahan 3 Role (`Admin` vs `Gudang` vs `Kasir`) & Manajemen Staf
* **Pemecahan Role & Hak Akses:**
  * **Role 1 — `Admin` (Supervisor / Apoteker Pengelola Apotek — cth: `zacky`):**
    * Mengakses: Dashboard Eksekutif (`/Admin/Dashboard`), Audit Shift (`/Admin/AuditShift`), Jejak Audit Forensik (`/Admin/AuditTrail`), Manajemen Staf (`/Admin/ManajemenStaf`), dan Laporan Finansial (`/Admin/Laporan`).
  * **Role 2 — `Gudang` (Staf Logistik & Stok — cth: `syauki`):**
    * Mengakses: Radar Kedaluwarsa / Dashboard Logistik, Master Katalog Obat & Pemasok (`/Admin/MasterKatalog`), Penerimaan Batch (`/Admin/PenerimaanBatch`), dan Karantina ED (`/Admin/Karantina`).
    * **DIBLOKIR (403 AccessDenied)** dari: `AuditShift`, `DetailAuditShift`, `SelesaikanDanSahkanShift`, `CetakAuditShift`, `AuditTrail`, `ManajemenStaf`, dan `Laporan` keuangan kasir.
  * **Role 3 — `Kasir` (`komala`, `denna`, `nazla`):**
    * Mengakses: `/Kasir/*` saja (`Index`, `BukaShiftBaru`, `Checkout`, `RiwayatShift`, `CekStok`, `ProsesTutupShift`, `CetakStruk`).
* **Pembuatan `_NavbarGudang.cshtml` & Penyesuaian `_NavbarAdmin.cshtml`:**
  * Membuat partial navbar khusus `Gudang` dengan badge `GUDANG` dan hanya menampilkan menu logistik.
  * Pada view bersama (misal `Dashboard.cshtml` atau `Karantina.cshtml` jika boleh dilihat APA), pemilihan navbar merujuk ke peran yang sedang login (`User.IsInRole("Gudang") ? "_NavbarGudang" : "_NavbarAdmin"`), atau dengan pemisahan controller (`GudangController.cs` vs `AdminController.cs`) / `[Authorize(Roles = "...")]` per-method yang ketat.
* **Halaman Baru `/Admin/ManajemenStaf` (Soft Deactivation Karyawan Resign):**
  * Menampilkan daftar staf, tambah akun baru, ubah peran, reset password, dan tombol **Nonaktifkan Akun (Resign)** / **Aktifkan Kembali** (`is_aktif = 0/1`) tanpa menghapus data historis.

### 4.3 Eksekusi Checkpoint 3: Kelengkapan SRS & Operasional Lanjutan
1. **Modul Laporan Finansial & Margin Laba FEFO (`/Admin/Laporan`) — Kewajiban SRS FR-RPT-03:**
   * Filter rentang tanggal (*Dari Tanggal s/d Tanggal*).
   * Menampilkan Rekap Penjualan Harian/Periode, total omzet, **Margin Laba Kotor Riil** ($\sum (\text{HargaJual} - \text{HargaBeli Batch FEFO yang Terpotong}) \times \text{Jumlah}$), daftar obat kedaluwarsa/kerugian karantina, dan tombol **Cetak Laporan A4** (`CetakLaporanPenjualan.cshtml`).
2. **Dinamisasi Saksi I & II pada BAP Pemusnahan (`Karantina.cshtml` & `CetakBapPemusnahan.cshtml`):**
   * Menambahkan input/pilihan Saksi I & Saksi II di modal pemusnahan pada halaman `Karantina.cshtml` dan menyimpannya ke `karantina_obat` (atau meneruskannya ke view cetak) agar nama saksi tidak tertulis statis (*hardcoded*) lagi di HTML.
3. **Fitur *Emergency Force Close* pada `AuditShift` / `DetailAuditShift`:**
   * Memberikan tombol bagi `Admin` (Supervisor) untuk menutup paksa sesi shift kasir yang masih berstatus `Aktif` jika terjadi keadaan darurat (*Force Majeure* seperti kasir sakit mendadak di tengah shift) dengan mewajibkan catatan alasan darurat.
4. **Arsip Dokumen Karantina (Selesai Diretur / Dimusnahkan):**
   * Menambah filter status penyelesaian di `/Admin/Karantina` (`Diisolasi`, `Diretur`, `Dimusnahkan`) sehingga Admin/Gudang tetap bisa melihat riwayat obat yang sudah selesai diretur/dimusnahkan beserta tombol cetak ulang Surat Retur / BAP-nya.

### 4.4 Eksekusi Checkpoint 4: Audit Trail Menyeluruh (100% Coverage) & Penyempurnaan Diff Viewer
* Memasang `_auditService.CatatAktivitasAsync(...)` pada **seluruh aksi penting di sistem**:
  * `AccountController`: Login sukses, Login gagal/ditolak (`IsAktif = false`), Logout.
  * `FEFOEngineService` / `KasirController`: Transaksi Penjualan FEFO (termasuk detail split-batch), Buka Shift, Tutup Shift.
  * `AdminController` / Gudang: Tambah Obat, Update Ambang/Harga, Tambah Pemasok, Simpan Batch Baru, Koreksi Batch, Tarik Karantina Manual, Proses Retur PBF, Proses Pemusnahan BAP, Manajemen Staf (Tambah/Ubah/Nonaktif/Pulihkan Staf).
* Memperbarui kamus `formatObjectToHumanCards()` di `Views/Admin/AuditTrail.cshtml` agar field baru seperti `SesiId`, `MetodePenyelesaian`, `NoBeritaAcara`, `NomorBatch`, `HargaBeli`, `JumlahDitarik`, `AlasanPenarikan`, dll. ikut tampil dalam bahasa Indonesia yang rapi (bukan key camelCase/PascalCase mentah).

### 4.5 Eksekusi Checkpoint 5: Penyelarasan Database, Dokumentasi & Final QA
* Menyelaraskan `Data/DbInitializer.cs` dan mengekspor ulang skrip SQL lengkap skema terbaru (`docs/schema_latest.sql`) agar jika database di-setup di komputer lain dari nol, semua 10 tabel dan 5 akun tim langsung terbentuk sinkron 100% dengan kode C#.
* Memperbarui dokumentasi proyek (`/docs/SRS.md`, `/docs/UIUX_Blueprint.md`, `README.md`) agar versi framework tercatat akurat (`.NET 10` + `MySql.EntityFrameworkCore`, 3 Role, 10 Tabel).
* **Aturan Wajib Pencatatan Perubahan:** **Setiap kali AI melakukan perubahan kode di sesi mana pun ke depannya, AI WAJIB mencatat riwayat perubahannya (tanggal, ringkasan perubahan, daftar file yang diubah) di file `CHANGELOG.md` di root repositori.**

---

## 5. HAL YANG MASIH BELUM PASTI / PERLU DICEK ULANG

AI di sesi Apps harus memverifikasi hal-hal berikut langsung terhadap isi file di repositori GitHub dan database lokal pengguna sebelum mengeksekusi langkah baru:

1. **Status Eksekusi Checkpoint 2A di Lokal/Repo:**
   * Belum terkonfirmasi apakah pengguna sudah menjalankan query `ALTER TABLE pengguna ADD COLUMN is_aktif ...` & `UPDATE pengguna SET peran = 'Gudang' WHERE username = 'syauki'` di phpMyAdmin.
   * Belum terkonfirmasi apakah kode `AccountController.cs` (penghapusan `QuickLogin`, penambahan `AccessDenied`), `AccessDenied.cshtml`, `Pengguna.cs`, dan `.IgnoreQueryFilters()` sudah diterapkan ke file repositori.
2. **Keputusan Arsitektur Pemisahan Controller (`AdminController` vs `GudangController`):**
   * Belum diputuskan secara final apakah menu Gudang (`MasterKatalog`, `PenerimaanBatch`, `Karantina`) tetap ditaruh di dalam `AdminController.cs` dengan `[Authorize(Roles = "Admin,Gudang")]` per-method (agar rute URL tidak berubah), atau dipecah menjadi file baru `Controllers/GudangController.cs` (`/Gudang/...`).
3. **Hak Akses `Admin` terhadap Halaman Operasional Gudang:**
   * Perlu dikonfirmasi ke pengguna: Ketika role `Gudang` dipisah, apakah `Admin` (M. Zacky sebagai APA / Super-Admin) tetap boleh membuka halaman `MasterKatalog`, `PenerimaanBatch`, dan `Karantina` (misal untuk menandatangani BAP), atau `Admin` murni hanya melihat halaman Manajerial/Audit/Laporan/Staf dan 100% terpisah dari menu Gudang?
4. **Kolom `LokasiRak` pada Obat:**
   * Pada prototipe HTML awal (`kasir-stok.html`), terdapat kolom **Lokasi Rak Fisik** (contoh: *Rak A - Baris 2*), namun saat implementasi entity `Obat.cs` di C#, kolom `lokasi_rak` belum ditambahkan sehingga `Views/Kasir/CekStok.cshtml` hanya menampilkan Kategori Terapi. Perlu konfirmasi apakah perlu menambah kolom `lokasi_rak` di tabel `obat`.
5. **Metode Pembayaran di Kasir POS (`Tunai` vs `QRIS`):**
   * Di `Kasir/Index.cshtml`, payload checkout saat ini selalu mengirim `MetodePembayaran: "Tunai"`, dan di `KasirController.ProsesTutupShift` nilai `TotalPenjualanQris` masih diset `0` (tabel `penjualan` juga belum memiliki kolom `metode_pembayaran`). Penawaran fitur toggle `Tunai` vs `QRIS` di keranjang POS belum diputuskan oleh pengguna apakah akan ditambahkan atau tetap Tunai saja.
6. **Sinkronisasi `CetakSuratRetur.cshtml` & `CetakBapPemusnahan.cshtml`:**
   * Perlu dicek apakah penambahan `CultureInfo("id-ID")` sudah diterapkan di kedua file tersebut, dan apakah `CetakBapPemusnahan.cshtml` sudah dinamis nomor BAP serta bulan dinamis (sebelumnya di JS `Karantina.cshtml` penomoran sempat menuliskan `/XI/` secara statis alih-alih bulan berjalan).
7. **Kondisi Kebersihan Root Repositori:**
   * Perlu dicek di repo apakah file prototipe HTML awal atau `migration.sql` yang sudah kadaluwarsa masih tertinggal di root folder sehingga perlu dirapikan/dipindahkan.

---

## LARANGAN UNTUK AI SELANJUTNYA (STRICT GUARDRAILS)

1. **DILARANG menyarankan atau memigrasikan database ke Cloud atau engine lain** (dilarang menyarankan PostgreSQL, SQL Server, SQLite, Firestore, Cloud SQL, Supabase, atau Firebase Auth). Sistem harus tetap menggunakan **MySQL/MariaDB lokal via XAMPP + phpMyAdmin** (`db_apotek_fefo`).
2. **DILARANG menyarankan deploy ke cloud/hosting eksternal.** Aplikasi dijalankan dan dipresentasikan di **`localhost`**.
3. **DILARANG mengganti `MySql.EntityFrameworkCore` kembali ke `Pomelo.EntityFrameworkCore.MySql`**, kecuali masalah kompatibilitas EF Core 10 sudah teratasi; dan **DILARANG menyuruh menjalankan `dotnet ef database update`** secara membabi buta karena MariaDB XAMPP gagal pada `GET_LOCK(..., -1)` (gunakan skrip SQL di phpMyAdmin untuk DDL tabel baru).
4. **DILARANG menggunakan tipe data `DateOnly` pada Entity EF Core** (gunakan `DateTime` agar driver Oracle MySQL tidak melempar `InvalidCastException`).
5. **DILARANG merombak desain UI/UX yang sudah dipatenkan:**
   * DILARANG mengubah kembali navigasi menjadi *sidebar kiri konvensional*. Pertahankan **Dynamic Island** melayang dengan Satellite Lock (`localStorage`) dan mode tap mobile.
   * DILARANG mengaktifkan/menambahkan Dark Mode. Pertahankan tema **Editorial Light Cockpit** (`#f1f5f9`, `#ffffff`, `#0f172a`, `#0d9488`).
   * DILARANG menggunakan `window.alert()` atau `window.confirm()` bawaan browser. Gunakan **`PharmaAlert`** (`wwwroot/js/pharma-alert.js`).
   * DILARANG memasang countdown timer pada dialog konfirmasi (`PharmaAlert.confirm` harus tanpa timer).
   * DILARANG mengubah grid POS dari kelipatan 3 (harus tetap 3 kolom dengan page size 6, 9, 12, 15).
   * DILARANG mengganti pagination client-side 0 ms menjadi pagination reload server-side yang lambat dan merusak live search.
6. **DILARANG mengembalikan tombol/fitur demo tiruan** (seperti tombol *QuickLogin* tanpa password atau tombol *Simulasi Selisih* palsu).
7. **DILARANG membiarkan kasir melihat harga beli modal atau nama PBF**, dan **DILARANG melakukan *Hard Delete*** pada data master (obat, pemasok, batch, akun staf) maupun transaksi.
8. **DILARANG mengabaikan pencatatan `CHANGELOG.md`:** Setiap perubahan kode yang dilakukan AI wajib langsung dicatat ke dalam file `CHANGELOG.md`.