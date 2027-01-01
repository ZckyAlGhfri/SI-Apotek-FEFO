# Changelog — PharmaSentinel (SI-Apotek-FEFO)

Semua perubahan penting pada proyek **PharmaSentinel** dicatat secara kronologis di file ini.
> **Catatan untuk AI:** Setiap kali melakukan perubahan kode, skema database, atau UI, wajib tambahkan entri baru di bagian paling atas di bawah garis pemisah ini (format: Tanggal, Checkpoint/Tahap, Ringkasan Perubahan, dan Daftar File yang Diubah).

---

## [Checkpoint 2A] — 2027-01-01 (Keamanan Autentikasi & Integritas Filter Historis)
### Ringkasan Perubahan
* **Status Aktif Pengguna (`Pengguna.cs`):** Menambahkan properti `IsAktif` yang dipetakan ke kolom `is_aktif` (default `true`) untuk mendukung penonaktifan akun tanpa menghapus data historis.
* **Penutupan Celah Keamanan & RBAC Login (`AccountController.cs`):**
  * Menghapus method demo `QuickLogin(string role)` yang sebelumnya memungkinkan bypass autentikasi via URL.
  * Menambahkan validasi `!user.IsAktif` saat proses login dengan pesan error yang jelas.
  * Menambahkan pengalihan (redirect) khusus untuk peran `Gudang` ke `/Admin/PenerimaanBatch`.
  * Menambahkan action `AccessDenied()` untuk menangani respons HTTP 403.
* **Halaman Akses Ditolak (`Views/Account/AccessDenied.cshtml`):** Membuat view baru bergaya *Editorial Light Cockpit* menggunakan kelas dari `wwwroot/css/pharmasentinel.css` tanpa menambah file CSS baru, dilengkapi tombol navigasi kembali sesuai peran pengguna.
* **Integritas Data Historis (`.IgnoreQueryFilters()`):** Menambahkan `.IgnoreQueryFilters()` pada query historis dan cetak dokumen (`KasirController`: `RiwayatShift`, `CetakStruk`; `AdminController`: `DetailAuditShift`, `Karantina`, `CetakSuratRetur`, `CetakBapPemusnahan`) agar obat/pemasok yang telah di-*soft delete* tetap tampil namanya di catatan transaksi lama dan dokumen resmi.

### Daftar File yang Diubah / Dibuat
* `PharmaSentinel/Models/Entities/Pengguna.cs` *(diubah)*
* `PharmaSentinel/Controllers/AccountController.cs` *(diubah)*
* `PharmaSentinel/Views/Account/AccessDenied.cshtml` *(dibuat)*
* `PharmaSentinel/Controllers/KasirController.cs` *(diubah)*
* `PharmaSentinel/Controllers/AdminController.cs` *(diubah)*
* `CHANGELOG.md` *(diubah)*

---

## [Baseline] — 2027-01-01 (Transisi ke AI Studio Apps)
### Status Awal
* Menambahkan `PROJECT_CONTEXT.md` sebagai acuan utama arsitektur, aturan bisnis FEFO, skema MySQL lokal (`db_apotek_fefo`), dan batasan pengembangan tugas kuliah (`localhost`).
* Membuat `CHANGELOG.md` untuk melacak seluruh perubahan ke depannya.

### Fitur yang Sudah Berjalan (Sebelum Transisi)
* **Autentikasi:** Login SHA-256 (`Account/Login`) dengan 2 role awal (`Admin` & `Kasir`).
* **Core Engine:** `FEFOEngineService` (pemotongan batch otomatis `TanggalKadaluwarsa ASC`, *split-batch*, transaksi ACID).
* **Domain Kasir:** Meja Kasir POS (`/Kasir/Index`), Buka/Tutup Shift (*Blind Close* + *Admin-Locked Float* Rp100.000), Riwayat Shift per `IdSesi`, Cetak Struk Thermal, dan Cek Stok (*read-only*).
* **Domain Admin:** Dashboard Eksekutif, Master Katalog & Pemasok (*Soft Delete*), Penerimaan Batch, Audit Shift FIFO, Karantina ED (Retur PBF / BAP Pemusnahan), dan Jejak Audit Forensik.
* **UI/UX:** *Dynamic Island Navigation* dan `PharmaAlert v2.2`.

### Tertunda / Target Berikutnya
* Verifikasi & penyelesaian **Checkpoint 2A** (hapus `QuickLogin`, kolom `is_aktif`, `AccessDenied.cshtml`, `.IgnoreQueryFilters()`).
* **Checkpoint 2B:** Pemisahan 3 role (`Admin`, `Gudang`, `Kasir`) dan halaman Manajemen Staf.
* **Checkpoint 3–5:** Laporan Finansial & Margin Laba, dinamisasi Saksi BAP, *Emergency Force Close* shift, cakupan Audit Log 100%, serta penyelarasan skrip SQL `db_apotek_fefo` terbaru.
