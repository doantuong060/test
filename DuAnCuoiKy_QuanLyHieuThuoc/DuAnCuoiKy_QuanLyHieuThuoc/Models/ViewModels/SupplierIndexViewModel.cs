using DuAnCuoiKy_QuanLyHieuThuoc.Models;

namespace DuAnCuoiKy_QuanLyHieuThuoc.Models.ViewModels
{
    public class SupplierIndexViewModel
    {
        public List<NhaCungCap> FeaturedSuppliers { get; set; } = new();

        public List<NhaCungCap> AllSuppliers { get; set; } = new();

        public int TongSoNCC { get; set; }
        public int NCCDangHoatDong { get; set; }
    }
}