using DuAnCuoiKy_QuanLyHieuThuoc.Business;
using DuAnCuoiKy_QuanLyHieuThuoc.Models;
using DuAnCuoiKy_QuanLyHieuThuoc.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DuAnCuoiKy_QuanLyHieuThuoc.Controllers
{
    [Authorize(Roles = "QuanLy")]
    public class NhaCungCapsController : Controller
    {
        private readonly INhaCungCapBusiness _supplierService;
        private readonly HieuThuocDbContext _context;

        public NhaCungCapsController(INhaCungCapBusiness supplierService, HieuThuocDbContext context)
        {
            _supplierService = supplierService;
            _context = context;
        }

        public async Task<IActionResult> Index(string search)
        {
            var data = await _supplierService.GetIndexDataAsync(search);
            ViewBag.CurrentSearch = search;
            ViewBag.MaTinhThanh = new SelectList(_context.TinhThanhs, "MaTinhThanh", "TenTinhThanh");
            ViewBag.DanhSachTinh = await _context.TinhThanhs.ToListAsync();
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetDetail(string id)
        {
            if (string.IsNullOrEmpty(id))
                return Json(new { success = false, message = "Mã không hợp lệ." });

            var ncc = await _context.NhaCungCaps
                .Include(n => n.MaPhuongXaNavigation)
                    .ThenInclude(p => p.MaTinhThanhNavigation)
                .FirstOrDefaultAsync(n => n.MaNcc == id);

            if (ncc == null)
                return Json(new { success = false, message = "Không tìm thấy nhà cung cấp." });

            return Json(new
            {
                success = true,
                maNcc = ncc.MaNcc,
                tenNcc = ncc.TenNcc,
                soDienThoai = ncc.SoDienThoai,
                email = ncc.Email,
                diaChi = ncc.DiaChi,
                trangThai = ncc.TrangThai,
                tenPhuongXa = ncc.MaPhuongXaNavigation?.TenPhuongXa ?? "Chưa rõ",
                tenTinhThanh = ncc.MaPhuongXaNavigation?.MaTinhThanhNavigation?.TenTinhThanh ?? "Chưa rõ",
                maPhuongXa = ncc.MaPhuongXa,
                maTinhThanh = ncc.MaPhuongXaNavigation?.MaTinhThanh
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddSupplierViewModel model)
        {
            if (!ModelState.IsValid)
            {
                string loiValidation = string.Join("; ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));
                TempData["Error"] = "Dữ liệu không hợp lệ: " + loiValidation;
                return RedirectToAction(nameof(Index));
            }

            bool ketQua = await _supplierService.AddSupplierAsync(model);

            if (ketQua)
                TempData["Success"] = $"Thêm nhà cung cấp '{model.TenNcc}' thành công!";
            else
                TempData["Error"] = "Lỗi hệ thống: Không thể lưu nhà cung cấp vào Database.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditSupplierViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Dữ liệu không hợp lệ. Vui lòng kiểm tra lại.";
                return RedirectToAction(nameof(Index));
            }

            bool ketQua = await _supplierService.UpdateSupplierAsync(model);

            if (ketQua)
                TempData["Success"] = $"Cập nhật nhà cung cấp '{model.TenNcc}' thành công!";
            else
                TempData["Error"] = "Không tìm thấy nhà cung cấp hoặc lỗi hệ thống.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            bool ketQua = await _supplierService.DeleteSupplierAsync(id);

            if (ketQua)
                TempData["Success"] = "Đã xóa nhà cung cấp khỏi hệ thống.";
            else
                TempData["Error"] = "Không thể xóa: Nhà cung cấp đã có phiếu nhập liên quan hoặc không tồn tại.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetPhuongXa(string maTinhThanh)
        {
            var list = await _context.PhuongXas
                .Where(p => p.MaTinhThanh == maTinhThanh)
                .Select(p => new { p.MaPhuongXa, p.TenPhuongXa })
                .ToListAsync();
            return Json(list);
        }
    }
}