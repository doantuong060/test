namespace DuAnCuoiKy_QuanLyHieuThuoc.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        public decimal DoanhThuHomNay { get; set; }
        public int SoHoaDonHomNay { get; set; }
        public int ThuocSapHetHang { get; set; }
        public int LoSapHetHan { get; set; }

        public List<string> LabelsBieuDo { get; set; } = new();
        public List<decimal> DataBieuDo { get; set; } = new();

        public List<VwTonKhoSanPham> DanhSachCanhBao { get; set; } = new();
        public List<VwTongTienHoaDon> HoaDonMoiNhat { get; set; } = new();
    }
}