using Microsoft.EntityFrameworkCore;
using DuAnCuoiKy_QuanLyHieuThuoc.Models;

namespace DuAnCuoiKy_QuanLyHieuThuoc.Business
{
    public class TaiKhoanBusiness : ITaiKhoanBusiness
    {
        private readonly HieuThuocDbContext _context;

        public TaiKhoanBusiness(HieuThuocDbContext context)
        {
            _context = context;
        }

        public async Task<TaiKhoan?> AuthenticateAsync(string username, string password)
        {
            return await _context.TaiKhoans
                .Include(t => t.MaNvNavigation)
                .Include(t => t.MaVaiTroNavigation)
                .FirstOrDefaultAsync(u => u.TenDangNhap == username && u.MatKhau == password);
        }

        public async Task UpdateLastLoginAsync(TaiKhoan taiKhoan)
        {
            taiKhoan.LanDangNhapCuoi = DateTime.Now;
            _context.Update(taiKhoan);
            await _context.SaveChangesAsync();
        }
    }
}