using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DuAnCuoiKy_QuanLyHieuThuoc.Models;
using DuAnCuoiKy_QuanLyHieuThuoc.Business;

namespace DuAnCuoiKy_QuanLyHieuThuoc.Controllers
{
    public class HoaDonsController : Controller
    {
        private readonly HieuThuocDbContext _context;
        private readonly LichSuHoaDonBusiness _business;

        public HoaDonsController(HieuThuocDbContext context)
        {
            _context = context;
            _business = new LichSuHoaDonBusiness(context);
        }

        public IActionResult Index(string searchKeyword, string timeFilter, string statusFilter, int page = 1)
        {
            int pageSize = 10; 
            var result = _business.GetLichSuHoaDon(searchKeyword, timeFilter, statusFilter, page, pageSize);

            ViewBag.SearchKeyword = searchKeyword;
            ViewBag.TimeFilter = timeFilter;
            ViewBag.StatusFilter = statusFilter;

            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalCount = result.TotalCount;
            ViewBag.TotalPages = (int)Math.Ceiling(result.TotalCount / (double)pageSize);

            return View(result.Data);
        }

        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var hoaDon = await _context.HoaDons
                .Include(h => h.MaNvNavigation) 
                .Include(h => h.MaKhNavigation)  
                .Include(h => h.ChiTietHoaDons)  
                    .ThenInclude(ct => ct.SoLoNavigation)
                        .ThenInclude(sl => sl.MaSpNavigation)
                .FirstOrDefaultAsync(m => m.MaHd == id);

            if (hoaDon == null)
            {
                return NotFound();
            }

            return View(hoaDon);
        }
        [HttpPost]
        public IActionResult HuyHoaDon(string maHD)
        {
            if (string.IsNullOrEmpty(maHD)) return BadRequest();

            var hoaDon = _context.HoaDons.FirstOrDefault(x => x.MaHd == maHD);

            if (hoaDon != null && hoaDon.TrangThai == "Hoàn thành")
            {
                try
                {
                    string sql = "UPDATE HoaDon SET TrangThai = N'Đã hủy' WHERE MaHD = {0}";
                    int affectedRows = _context.Database.ExecuteSqlRaw(sql, maHD);

                    if (affectedRows > 0)
                    {
                        TempData["Success"] = $"Đã hủy thành công hóa đơn {maHD} và hoàn lại kho!";
                    }
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Lỗi hệ thống khi hủy hóa đơn: " + ex.Message;
                }
            }
            else
            {
                TempData["Error"] = "Hóa đơn không tồn tại hoặc đã bị hủy từ trước!";
            }

            return RedirectToAction("Index");
        }
    }
}