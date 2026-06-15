using DuAnCuoiKy_QuanLyHieuThuoc.Models;

namespace DuAnCuoiKy_QuanLyHieuThuoc.Models.ViewModels
{
    public class StaffIndexViewModel
    {
        public int TongNhanSu { get; set; }
        public int DangLamViec { get; set; }
        public int DuocSiChinh { get; set; }
        public int TamNghi { get; set; }

        public List<NhanVien> DanhSachNhanVien { get; set; } = new();
    }
}