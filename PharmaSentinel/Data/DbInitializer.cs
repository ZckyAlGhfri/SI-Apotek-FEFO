using System.Security.Cryptography;
using System.Text;
using PharmaSentinel.Models.Entities;

namespace PharmaSentinel.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            context.Database.EnsureCreated();

            // 1. SEED PENGGUNA (Jika kosong)
            if (!context.Pengguna.Any())
            {
                var adminUser = new Pengguna
                {
                    Username = "admin",
                    PasswordHash = HashPassword("admin123"),
                    NamaLengkap = "M. Zacky Alghifari",
                    Peran = "Admin"
                };

                var kasirUser = new Pengguna
                {
                    Username = "kasir",
                    PasswordHash = HashPassword("kasir123"),
                    NamaLengkap = "Denna Agustin",
                    Peran = "Kasir"
                };

                context.Pengguna.AddRange(adminUser, kasirUser);
                context.SaveChanges();
            }

            // 2. SEED KATEGORI (Jika kosong)
            if (!context.Kategori.Any())
            {
                context.Kategori.AddRange(
                    new Kategori { NamaKategori = "Analgesik & Antipiretik" },
                    new Kategori { NamaKategori = "Antibiotik" },
                    new Kategori { NamaKategori = "Antihistamin" },
                    new Kategori { NamaKategori = "Sirup & Batuk" },
                    new Kategori { NamaKategori = "Lambung & Antasida" },
                    new Kategori { NamaKategori = "Vitamin & Suplemen" },
                    new Kategori { NamaKategori = "Saluran Cerna" },
                    new Kategori { NamaKategori = "Kortikosteroid" }
                );
                context.SaveChanges();
            }

            // 3. SEED PEMASOK (Jika kosong)
            if (!context.Pemasok.Any())
            {
                context.Pemasok.AddRange(
                    new Pemasok { NamaPemasok = "PT. Kimia Farma Trading & Distribution", NoTelepon = "(021) 384-7755", Alamat = "Jl. Veteran No. 9, Jakarta Pusat" },
                    new Pemasok { NamaPemasok = "PT. Kalbe Farma Tbk", NoTelepon = "(021) 4287-3888", Alamat = "Jl. Let. Jend. Suprapto Kav. 4, Cempaka Putih" },
                    new Pemasok { NamaPemasok = "PT. Dexa Medica", NoTelepon = "(021) 745-0020", Alamat = "Titan Center, Bintaro Jaya Sektor 7" },
                    new Pemasok { NamaPemasok = "PT. Mensa Bina Sukses", NoTelepon = "(021) 830-1011", Alamat = "Jl. HR Rasuna Said Blok X-5, Kuningan" }
                );
                context.SaveChanges();
            }

            // 4. EKSPANSI KATALOG OBAT (JIKA MASIH KURANG DARI 10 SKU, TAMBAHKAN SAMPAI 18 SKU)
            if (context.Obat.Count() < 10)
            {
                var katAnalgesik = context.Kategori.First(k => k.NamaKategori.Contains("Analgesik"));
                var katAntibiotik = context.Kategori.First(k => k.NamaKategori.Contains("Antibiotik"));
                var katAntihistamin = context.Kategori.First(k => k.NamaKategori.Contains("Antihistamin"));
                var katSirup = context.Kategori.First(k => k.NamaKategori.Contains("Sirup"));
                var katLambung = context.Kategori.First(k => k.NamaKategori.Contains("Lambung"));
                var katVitamin = context.Kategori.First(k => k.NamaKategori.Contains("Vitamin"));
                var katCerna = context.Kategori.FirstOrDefault(k => k.NamaKategori.Contains("Saluran Cerna")) ?? katLambung;
                var katKortiko = context.Kategori.FirstOrDefault(k => k.NamaKategori.Contains("Kortikosteroid")) ?? katAnalgesik;

                var pbfKF = context.Pemasok.First(p => p.NamaPemasok.Contains("Kimia Farma"));
                var pbfKalbe = context.Pemasok.First(p => p.NamaPemasok.Contains("Kalbe"));
                var pbfDexa = context.Pemasok.First(p => p.NamaPemasok.Contains("Dexa"));
                var pbfMensa = context.Pemasok.First(p => p.NamaPemasok.Contains("Mensa"));

                // Daftar 18 Obat Lengkap
                var newMedicines = new List<(Obat obat, List<BatchObat> batches)>
                {
                    (new Obat { KodeObat = "OBT-001", NamaObat = "Paracetamol 500mg", IdKategori = katAnalgesik.IdKategori, BentukSediaan = "Tablet", HargaJual = 8000, StokMinimumAlert = 5 },
                     new List<BatchObat> {
                         new BatchObat { IdPemasok = pbfKF.IdPemasok, NomorBatch = "BTH-PCT-A1", TanggalMasuk = new DateTime(2026, 10, 10), TanggalKadaluwarsa = new DateTime(2026, 11, 15), StokSisa = 3, HargaBeli = 5200 },
                         new BatchObat { IdPemasok = pbfKF.IdPemasok, NomorBatch = "BTH-PCT-A2", TanggalMasuk = new DateTime(2026, 10, 30), TanggalKadaluwarsa = new DateTime(2027, 1, 20), StokSisa = 10, HargaBeli = 5200 }
                     }),
                    (new Obat { KodeObat = "OBT-002", NamaObat = "Amoxicillin 500mg", IdKategori = katAntibiotik.IdKategori, BentukSediaan = "Kapsul", HargaJual = 12000, StokMinimumAlert = 5 },
                     new List<BatchObat> {
                         new BatchObat { IdPemasok = pbfKalbe.IdPemasok, NomorBatch = "BTH-AMX-09", TanggalMasuk = new DateTime(2026, 10, 15), TanggalKadaluwarsa = new DateTime(2026, 11, 25), StokSisa = 4, HargaBeli = 8500 }
                     }),
                    (new Obat { KodeObat = "OBT-003", NamaObat = "Cetirizine 10mg", IdKategori = katAntihistamin.IdKategori, BentukSediaan = "Tablet", HargaJual = 6500, StokMinimumAlert = 10 },
                     new List<BatchObat> {
                         new BatchObat { IdPemasok = pbfKF.IdPemasok, NomorBatch = "BTH-CTZ-77", TanggalMasuk = new DateTime(2026, 10, 25), TanggalKadaluwarsa = new DateTime(2026, 12, 10), StokSisa = 25, HargaBeli = 4500 }
                     }),
                    (new Obat { KodeObat = "OBT-004", NamaObat = "OBH Tropica Plus 100ml", IdKategori = katSirup.IdKategori, BentukSediaan = "Sirup", HargaJual = 24000, StokMinimumAlert = 3 },
                     new List<BatchObat> {
                         new BatchObat { IdPemasok = pbfDexa.IdPemasok, NomorBatch = "BTH-OBH-01", TanggalMasuk = new DateTime(2026, 11, 2), TanggalKadaluwarsa = new DateTime(2027, 5, 18), StokSisa = 8, HargaBeli = 17000 }
                     }),
                    (new Obat { KodeObat = "OBT-005", NamaObat = "Ibuprofen 400mg", IdKategori = katAnalgesik.IdKategori, BentukSediaan = "Kaplet", HargaJual = 9500, StokMinimumAlert = 8 },
                     new List<BatchObat> {
                         new BatchObat { IdPemasok = pbfKalbe.IdPemasok, NomorBatch = "BTH-IBU-12", TanggalMasuk = new DateTime(2026, 10, 20), TanggalKadaluwarsa = new DateTime(2026, 11, 22), StokSisa = 2, HargaBeli = 6500 } // Kritis!
                     }),
                    (new Obat { KodeObat = "OBT-006", NamaObat = "Antasida Doen Suspensi", IdKategori = katLambung.IdKategori, BentukSediaan = "Suspensi", HargaJual = 11000, StokMinimumAlert = 5 },
                     new List<BatchObat> {
                         new BatchObat { IdPemasok = pbfMensa.IdPemasok, NomorBatch = "BTH-ATD-03", TanggalMasuk = new DateTime(2026, 10, 18), TanggalKadaluwarsa = new DateTime(2026, 12, 2), StokSisa = 3, HargaBeli = 8500 } // Menipis!
                     }),
                    (new Obat { KodeObat = "OBT-007", NamaObat = "Cefixime 100mg", IdKategori = katAntibiotik.IdKategori, BentukSediaan = "Kapsul", HargaJual = 32000, StokMinimumAlert = 5 },
                     new List<BatchObat> {
                         new BatchObat { IdPemasok = pbfKalbe.IdPemasok, NomorBatch = "BTH-CFX-88", TanggalMasuk = new DateTime(2026, 10, 29), TanggalKadaluwarsa = new DateTime(2027, 1, 15), StokSisa = 6, HargaBeli = 23000 }
                     }),
                    (new Obat { KodeObat = "OBT-008", NamaObat = "Dexamethasone 0.5mg", IdKategori = katKortiko.IdKategori, BentukSediaan = "Tablet", HargaJual = 5000, StokMinimumAlert = 10 },
                     new List<BatchObat> {
                         new BatchObat { IdPemasok = pbfKF.IdPemasok, NomorBatch = "BTH-DXM-01", TanggalMasuk = new DateTime(2026, 10, 12), TanggalKadaluwarsa = new DateTime(2026, 12, 8), StokSisa = 20, HargaBeli = 3200 }
                     }),
                    (new Obat { KodeObat = "OBT-009", NamaObat = "Omeprazole 20mg", IdKategori = katLambung.IdKategori, BentukSediaan = "Kapsul", HargaJual = 18000, StokMinimumAlert = 5 },
                     new List<BatchObat> {
                         new BatchObat { IdPemasok = pbfDexa.IdPemasok, NomorBatch = "BTH-OMP-04", TanggalMasuk = new DateTime(2026, 10, 28), TanggalKadaluwarsa = new DateTime(2026, 12, 14), StokSisa = 12, HargaBeli = 12500 }
                     }),
                    (new Obat { KodeObat = "OBT-010", NamaObat = "Vitamin C 500mg IPI", IdKategori = katVitamin.IdKategori, BentukSediaan = "Tablet", HargaJual = 9000, StokMinimumAlert = 10 },
                     new List<BatchObat> {
                         new BatchObat { IdPemasok = pbfKF.IdPemasok, NomorBatch = "BTH-VTC-90", TanggalMasuk = new DateTime(2026, 11, 1), TanggalKadaluwarsa = new DateTime(2027, 3, 10), StokSisa = 30, HargaBeli = 6500 }
                     }),
                    (new Obat { KodeObat = "OBT-011", NamaObat = "Loperamide 2mg", IdKategori = katCerna.IdKategori, BentukSediaan = "Tablet", HargaJual = 4500, StokMinimumAlert = 5 },
                     new List<BatchObat> {
                         new BatchObat { IdPemasok = pbfMensa.IdPemasok, NomorBatch = "BTH-LPR-11", TanggalMasuk = new DateTime(2026, 10, 22), TanggalKadaluwarsa = new DateTime(2026, 11, 28), StokSisa = 18, HargaBeli = 2800 }
                     }),
                    (new Obat { KodeObat = "OBT-012", NamaObat = "Asam Mefenamat 500mg", IdKategori = katAnalgesik.IdKategori, BentukSediaan = "Kaplet", HargaJual = 8500, StokMinimumAlert = 5 },
                     new List<BatchObat> {
                         new BatchObat { IdPemasok = pbfKalbe.IdPemasok, NomorBatch = "BTH-ASM-02", TanggalMasuk = new DateTime(2026, 10, 26), TanggalKadaluwarsa = new DateTime(2027, 1, 12), StokSisa = 14, HargaBeli = 5900 }
                     }),
                    (new Obat { KodeObat = "OBT-013", NamaObat = "Salbutamol 2mg", IdKategori = katAnalgesik.IdKategori, BentukSediaan = "Tablet", HargaJual = 7000, StokMinimumAlert = 5 },
                     new List<BatchObat> {
                         new BatchObat { IdPemasok = pbfKF.IdPemasok, NomorBatch = "BTH-SLB-55", TanggalMasuk = new DateTime(2026, 10, 14), TanggalKadaluwarsa = new DateTime(2026, 12, 5), StokSisa = 9, HargaBeli = 4800 }
                     }),
                    (new Obat { KodeObat = "OBT-014", NamaObat = "Micodermal Krim 10g", IdKategori = katAnalgesik.IdKategori, BentukSediaan = "Krim", HargaJual = 17500, StokMinimumAlert = 3 },
                     new List<BatchObat> {
                         new BatchObat { IdPemasok = pbfDexa.IdPemasok, NomorBatch = "BTH-MCD-80", TanggalMasuk = new DateTime(2026, 11, 3), TanggalKadaluwarsa = new DateTime(2027, 4, 19), StokSisa = 7, HargaBeli = 12000 }
                     }),
                    (new Obat { KodeObat = "OBT-015", NamaObat = "Captopril 25mg", IdKategori = katAnalgesik.IdKategori, BentukSediaan = "Tablet", HargaJual = 6000, StokMinimumAlert = 10 },
                     new List<BatchObat> {
                         new BatchObat { IdPemasok = pbfKF.IdPemasok, NomorBatch = "BTH-CPZ-23", TanggalMasuk = new DateTime(2026, 10, 16), TanggalKadaluwarsa = new DateTime(2026, 11, 16), StokSisa = 1, HargaBeli = 3800 } // Kritis!
                     }),
                    (new Obat { KodeObat = "OBT-016", NamaObat = "Vitamin B-Complex IPI", IdKategori = katVitamin.IdKategori, BentukSediaan = "Tablet", HargaJual = 11500, StokMinimumAlert = 10 },
                     new List<BatchObat> {
                         new BatchObat { IdPemasok = pbfKF.IdPemasok, NomorBatch = "BTH-BCO-41", TanggalMasuk = new DateTime(2026, 11, 1), TanggalKadaluwarsa = new DateTime(2027, 2, 24), StokSisa = 40, HargaBeli = 7800 }
                     }),
                    (new Obat { KodeObat = "OBT-017", NamaObat = "Metoclopramide 5mg", IdKategori = katCerna.IdKategori, BentukSediaan = "Tablet", HargaJual = 5500, StokMinimumAlert = 5 },
                     new List<BatchObat> {
                         new BatchObat { IdPemasok = pbfMensa.IdPemasok, NomorBatch = "BTH-MTC-07", TanggalMasuk = new DateTime(2026, 10, 20), TanggalKadaluwarsa = new DateTime(2026, 12, 3), StokSisa = 11, HargaBeli = 3600 }
                     }),
                    (new Obat { KodeObat = "OBT-018", NamaObat = "Allopurinol 100mg", IdKategori = katAnalgesik.IdKategori, BentukSediaan = "Tablet", HargaJual = 10500, StokMinimumAlert = 5 },
                     new List<BatchObat> {
                         new BatchObat { IdPemasok = pbfKalbe.IdPemasok, NomorBatch = "BTH-ALP-99", TanggalMasuk = new DateTime(2026, 10, 25), TanggalKadaluwarsa = new DateTime(2027, 1, 21), StokSisa = 16, HargaBeli = 7200 }
                     })
                };

                foreach (var item in newMedicines)
                {
                    if (!context.Obat.Any(o => o.KodeObat == item.obat.KodeObat))
                    {
                        context.Obat.Add(item.obat);
                        context.SaveChanges();

                        foreach (var b in item.batches)
                        {
                            b.IdObat = item.obat.IdObat;
                            context.BatchObat.Add(b);
                        }
                        context.SaveChanges();
                    }
                }
            }
        }

        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLower();
        }
    }
}