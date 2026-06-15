using Microsoft.EntityFrameworkCore;
using DuAnCuoiKy_QuanLyHieuThuoc.Models;
using DuAnCuoiKy_QuanLyHieuThuoc.Models.ViewModels;
using DuAnCuoiKy_QuanLyHieuThuoc.Enums;

namespace DuAnCuoiKy_QuanLyHieuThuoc.Business
{
    public class BaoCaoBusiness : IBaoCaoBusiness
    {
        private readonly HieuThuocDbContext _context;
        public BaoCaoBusiness(HieuThuocDbContext context) => _context = context;

        public async Task<ReportViewModel> GetFullReportAsync()
        {
            var model = new ReportViewModel();
            var now = DateTime.Now;

            model.DoanhThuThang = await _context.VwTongTienHoaDons
                .Where(h => h.NgayBan.Month == now.Month && h.NgayBan.Year == now.Year)
                .SumAsync(h => (decimal?)h.TongTien) ?? 0;

            model.SoHoaDon = await _context.HoaDons
                .CountAsync(h => h.NgayBan.Month == now.Month && h.NgayBan.Year == now.Year);

            model.GiaTriNhapKho = await _context.VwTongTienPhieuNhaps
                .Where(p => p.NgayNhap.Month == now.Month && p.NgayNhap.Year == now.Year)
                .SumAsync(p => (decimal?)p.TongTien) ?? 0;

            model.LoiNhuan = model.DoanhThuThang - model.GiaTriNhapKho;

            for (int i = 11; i >= 0; i--)
            {
                var monthDate = now.AddMonths(-i);
                model.Labels12Thang.Add("T" + monthDate.Month);

                var val = await _context.VwTongTienHoaDons
                    .Where(h => h.NgayBan.Month == monthDate.Month
                             && h.NgayBan.Year == monthDate.Year)
                    .SumAsync(h => (decimal?)h.TongTien) ?? 0;

                model.DataDoanhThu.Add(Math.Round(val / 1_000_000m, 1));
            }

            var tongSP = await _context.SanPhams.CountAsync(s => s.TrangThai);

            if (tongSP > 0)
            {
                var groups = await _context.SanPhams
                    .Where(s => s.TrangThai)
                    .GroupBy(s => s.LoaiSp)
                    .Select(g => new { LoaiSp = g.Key, SoLuong = g.Count() })
                    .ToListAsync();

                var mauMap = new Dictionary<string, string>
                {
                    { ProductType.Thuoc, "#0d6efd" }, 
                    { ProductType.VatTu, "#0dcaf0" } 
                };

                var tenMap = new Dictionary<string, string>
                {
                    { ProductType.Thuoc, "Thuốc" },
                    { ProductType.VatTu, "Vật tư y tế" }
                };

                model.CoCauThuoc = groups
                    .OrderByDescending(g => g.SoLuong)
                    .Select(g => new CategoryStat
                    {
                        Ten = tenMap.GetValueOrDefault(g.LoaiSp, g.LoaiSp),
                        PhanTram = Math.Round((double)g.SoLuong / tongSP * 100, 1),
                        Mau = mauMap.GetValueOrDefault(g.LoaiSp, "#adb5bd")
                    })
                    .ToList();
            }
            else
            {
                model.CoCauThuoc = new List<CategoryStat>
                {
                    new() { Ten = "Thuốc",        PhanTram = 0, Mau = "#0d6efd" },
                    new() { Ten = "Vật tư y tế",  PhanTram = 0, Mau = "#0dcaf0" }
                };
            }

            model.SoLoSapHetHan = await _context.VwKiemTraHanDungs
                .CountAsync(l => l.SoNgayConLai <= 30);

            model.GiaTriKhoSapHetHan = await _context.VwKiemTraHanDungs
                .Where(v => v.SoNgayConLai <= 30)
                .Join(
                    _context.LoHangs,
                    v => v.SoLo,
                    l => l.SoLo,
                    (v, l) => (decimal)v.SoLuongConLai * l.GiaNhap
                )
                .SumAsync(x => (decimal?)x) ?? 0;

            return model;
        }
        public async Task<byte[]> XuatExcelAsync()
        {
            var data = await GetFullReportAsync();
            var now = DateTime.Now;

            using var wb = new ClosedXML.Excel.XLWorkbook();

            var ws1 = wb.Worksheets.Add("Tổng quan tháng");
            ws1.Cell(1, 1).Value = "Chỉ số";
            ws1.Cell(1, 2).Value = "Giá trị";
            ws1.Cell(2, 1).Value = "Doanh thu tháng"; ws1.Cell(2, 2).Value = (double)data.DoanhThuThang;
            ws1.Cell(3, 1).Value = "Số hóa đơn"; ws1.Cell(3, 2).Value = data.SoHoaDon;
            ws1.Cell(4, 1).Value = "Giá trị nhập kho"; ws1.Cell(4, 2).Value = (double)data.GiaTriNhapKho;
            ws1.Cell(5, 1).Value = "Lợi nhuận ước tính"; ws1.Cell(5, 2).Value = (double)data.LoiNhuan;
            ws1.Cell(6, 1).Value = "Lô sắp hết hạn (≤30 ngày)"; ws1.Cell(6, 2).Value = data.SoLoSapHetHan;
            ws1.Cell(7, 1).Value = "Giá trị kho cận hạn"; ws1.Cell(7, 2).Value = (double)data.GiaTriKhoSapHetHan;

            var ws2 = wb.Worksheets.Add("Doanh thu 12 tháng");
            ws2.Cell(1, 1).Value = "Tháng";
            ws2.Cell(1, 2).Value = "Doanh thu (triệu đ)";
            for (int i = 0; i < data.Labels12Thang.Count; i++)
            {
                ws2.Cell(i + 2, 1).Value = data.Labels12Thang[i];
                ws2.Cell(i + 2, 2).Value = (double)data.DataDoanhThu[i];
            }

            var ws3 = wb.Worksheets.Add("Cơ cấu sản phẩm");
            ws3.Cell(1, 1).Value = "Loại sản phẩm";
            ws3.Cell(1, 2).Value = "Tỷ lệ (%)";
            for (int i = 0; i < data.CoCauThuoc.Count; i++)
            {
                ws3.Cell(i + 2, 1).Value = data.CoCauThuoc[i].Ten;
                ws3.Cell(i + 2, 2).Value = data.CoCauThuoc[i].PhanTram;
            }

            using var stream = new MemoryStream();
            wb.SaveAs(stream);
            return stream.ToArray();
        }
    }
}