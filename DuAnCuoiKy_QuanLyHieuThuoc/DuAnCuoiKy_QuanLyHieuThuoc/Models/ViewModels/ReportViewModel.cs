namespace DuAnCuoiKy_QuanLyHieuThuoc.Models.ViewModels
{
    public class ReportViewModel
    {
        public decimal DoanhThuThang { get; set; }
        public int SoHoaDon { get; set; }
        public decimal GiaTriNhapKho { get; set; }
        public decimal LoiNhuan { get; set; }

        public List<string> Labels12Thang { get; set; } = new();
        public List<decimal> DataDoanhThu { get; set; } = new();

        public List<CategoryStat> CoCauThuoc { get; set; } = new();

        public int SoLoSapHetHan { get; set; }
        public decimal GiaTriKhoSapHetHan { get; set; }
    }

    public class CategoryStat
    {
        public string Ten { get; set; } = "";
        public double PhanTram { get; set; }
        public string Mau { get; set; } = "";
    }
}