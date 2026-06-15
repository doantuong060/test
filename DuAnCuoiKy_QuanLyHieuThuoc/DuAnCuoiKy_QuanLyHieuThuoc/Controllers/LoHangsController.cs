using DuAnCuoiKy_QuanLyHieuThuoc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DuAnCuoiKy_QuanLyHieuThuoc.Controllers
{
    public class LoHangsController : Controller
    {
        private readonly HieuThuocDbContext _context;

        public LoHangsController(HieuThuocDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? tab, string? keyword, string? loai)
        {
            var dsLoHang = _context.LoHangs
                .Include(x => x.MaSpNavigation)
                    .ThenInclude(x => x.MaDvtNavigation)
                .ToList();

            var ngayCanhBaoHSD = DateOnly.FromDateTime(DateTime.Now.AddMonths(1));

            var result = dsLoHang.Select(x =>
            {
                int nguong = x.MaSpNavigation?.MucCanhBao ?? 20;
                int soLuongCon = x.SoLuongConLai;
                int progress = nguong == 0
                    ? 100
                    : (int)Math.Min((double)soLuongCon / nguong * 100, 100);

                string status = "An toàn";
                string css = "success";

                if (soLuongCon <= nguong)
                {
                    status = "Sắp hết";
                    css = "warning";
                }
                if (x.HanSuDung <= ngayCanhBaoHSD)
                {
                    status = "Sắp hết hạn";
                    css = "danger";
                }

                return new
                {
                    Ma = x.MaSp,
                    Ten = x.MaSpNavigation?.TenSp ?? "",
                    LoaiSP = x.MaSpNavigation?.LoaiSp ?? "",
                    Loai = x.MaSpNavigation?.LoaiSp ?? "",
                    DVT = x.MaSpNavigation?.MaDvtNavigation?.TenDvt ?? "",
                    Ton = soLuongCon,
                    Nguong = nguong,
                    LoGanHSD = x.SoLo + " - " + x.HanSuDung.ToString("dd/MM/yyyy"),
                    Status = status,
                    Class = css,
                    Progress = progress
                };
            }).ToList();

            ViewBag.TongMaThuoc = result.Select(x => x.Ma).Distinct().Count();
            ViewBag.AnToanCount = result.Count(x => x.Status == "An toàn");
            ViewBag.SapHetHangCount = result.Count(x => x.Status == "Sắp hết");
            ViewBag.NguyCapCount = result.Count(x => x.Status == "Sắp hết hạn");

            ViewBag.SoThuoc = result
                .DistinctBy(x => x.Ma)
                .Count(x => x.LoaiSP == "THUOC");
            ViewBag.SoVatTu = result
                .DistinctBy(x => x.Ma)
                .Count(x => x.LoaiSP == "VATTU");

            var filtered = result.AsEnumerable();

            if (tab == "saphet")
                filtered = filtered.Where(x => x.Status == "Sắp hết");
            else if (tab == "saphetan")
                filtered = filtered.Where(x => x.Status == "Sắp hết hạn");

            if (loai == "THUOC")
                filtered = filtered.Where(x => x.LoaiSP == "THUOC");
            else if (loai == "VATTU")
                filtered = filtered.Where(x => x.LoaiSP == "VATTU");

            if (!string.IsNullOrWhiteSpace(keyword))
                filtered = filtered.Where(x =>
                    x.Ma.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    x.Ten.Contains(keyword, StringComparison.OrdinalIgnoreCase));

            ViewBag.DsTonKho = filtered.ToList();
            ViewBag.ActiveTab = tab ?? "all";
            ViewBag.ActiveLoai = loai ?? "all";
            ViewBag.Keyword = keyword ?? "";

            return View();
        }
    }
}