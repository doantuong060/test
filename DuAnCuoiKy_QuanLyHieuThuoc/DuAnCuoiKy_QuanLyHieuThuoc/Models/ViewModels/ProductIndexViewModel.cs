namespace DuAnCuoiKy_QuanLyHieuThuoc.Models.ViewModels
{
    public class ProductIndexViewModel
    {
        // Thống kê
        public int TongSanPham { get; set; }
        public int SoLuongSapHet { get; set; }
        public int SoLuongSapHetHan { get; set; }

        public List<VwTonKhoSanPham> Products { get; set; } = new();
    }
}