using PharmaSentinel.DTOs;

namespace PharmaSentinel.Services
{
    public interface IFEFOEngineService
    {
        /// <summary>
        /// Mengeksekusi transaksi penjualan kasir berbasis antrean First Expired, First Out (FEFO)
        /// dan membungkusnya dalam satu Database Transaction (ACID).
        /// </summary>
        Task<CheckoutResultDto> EksekusiPenjualanAsync(int idPengguna, CheckoutRequestDto request);
    }
}