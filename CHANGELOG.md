# Changelog — PharmaSentinel (SI-Apotek-FEFO)

Semua perubahan penting pada proyek **PharmaSentinel** dicatat secara kronologis di file ini.
> **Catatan untuk AI:** Setiap kali melakukan perubahan kode, skema database, atau UI, wajib tambahkan entri baru di bagian paling atas di bawah garis pemisah ini (format: Tanggal, Checkpoint/Tahap, Ringkasan Perubahan, dan Daftar File yang Diubah).

---

## [Checkpoint 2B] — 2027-01-01 (Pemisahan 3 Role, Navbar Dinamis & Manajemen Staf)
### Ringkasan Perubahan
* **Otorisasi Ketat per-Action (`AdminController.cs`):**
  * Mengubah atribut class-level menjadi `[Authorize]` dan memasang `[Authorize(Roles = "Admin")]` secara eksplisit pada seluruh action manajerial/audit/staf (`AuditShift`, `DetailAuditShift`, `SelesaikanDanSahkanShift`, `CetakAuditShift`, `AuditTrail`, `ManajemenStaf`, `TambahStaf`, `UpdateStaf`, `ToggleAktifStaf`, `ResetPasswordStaf`).
  * Memasang `[Authorize(Roles = "Admin,Gudang")]` secara eksplisit pada seluruh action logistik/gudang (`Dashboard`, `MasterKatalog`, `TambahObat`, `UpdateObatAmbang`, `DeaktivasiObat`, `PulihkanObat`, `TambahPemasok`, `PenerimaanBatch`, `SimpanBatchBaru`, `TarikKarantinaManual`, `KoreksiBatch`, `Karantina`, `ProsesReturPbf`, `ProsesPemusnahan`, `CetakSuratRetur`, `CetakBapPemusnahan`).
* **Pemisahan Navbar Dinamis:**
  * Membuat `_NavbarGudang.cshtml` (4 menu: `Radar ED`, `Master Katalog`, `Penerimaan Batch`, `Karantina ED`; badge `GUDANG` warna amber).
  * Memperbarui `_NavbarAdmin.cshtml` menjadi 4 menu manajerial (`Dashboard`, `Audit Shift`, `Jejak Audit`, `Manajemen Staf`).
  * Mengubah partial navbar di `Dashboard.cshtml`, `MasterKatalog.cshtml`, `PenerimaanBatch.cshtml`, dan `Karantina.cshtml` menjadi dinamis berdasarkan role `Gudang` vs `Admin`.
  * Pada `Dashboard.cshtml`, menyembunyikan tombol `Audit Report` dari role `Gudang` dan menambahkan baris pintasan tinjauan logistik (`Master Katalog`, `Penerimaan Batch`, `Karantina ED`) khusus role `Admin`.
* **Modul Manajemen Staf (`/Admin/ManajemenStaf`):**
  * Membuat `AdminManajemenStafViewModel.cs` (tanpa `PasswordHash`), menambahkan action `ManajemenStaf`, `TambahStaf`, `UpdateStaf`, `ToggleAktifStaf`, dan `ResetPasswordStaf` dengan validasi anti-lockout (tidak dapat menonaktifkan/menurunkan peran akun sendiri atau Admin aktif terakhir) serta pencatatan ke `AuditLog` (tanpa password/hash).
  * Membuat `Views/Admin/ManajemenStaf.cshtml` bergaya *Editorial Light Cockpit* dengan Bento stats, Single Data Pipeline (live search, filter peran, filter status, sort, page size 5/10/15, pagination 0 ms), dan konfirmasi via `PharmaAlert`.
* **Polish `AccessDenied.cshtml`:** Merapikan kedua tombol aksi (`Kembali ke Beranda` dan `Keluar Akun`) agar sejajar 1 baris dengan `text-nowrap`.

### Daftar File yang Diubah / Dibuat
* `PharmaSentinel/Controllers/AdminController.cs` *(diubah)*
* `PharmaSentinel/Models/ViewModels/AdminManajemenStafViewModel.cs` *(dibuat)*
* `PharmaSentinel/Views/Shared/_NavbarGudang.cshtml` *(dibuat)*
* `PharmaSentinel/Views/Shared/_NavbarAdmin.cshtml` *(diubah)*
* `PharmaSentinel/Views/Admin/Dashboard.cshtml` *(diubah)*
* `PharmaSentinel/Views/Admin/MasterKatalog.cshtml` *(diubah)*
* `PharmaSentinel/Views/Admin/PenerimaanBatch.cshtml` *(diubah)*
* `PharmaSentinel/Views/Admin/Karantina.cshtml` *(diubah)*
* `PharmaSentinel/Views/Admin/ManajemenStaf.cshtml` *(dibuat)*
* `PharmaSentinel/Views/Account/AccessDenied.cshtml` *(diubah)*
* `CHANGELOG.md` *(diubah)*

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
