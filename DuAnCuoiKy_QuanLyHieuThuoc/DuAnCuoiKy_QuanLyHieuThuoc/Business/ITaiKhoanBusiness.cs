using DuAnCuoiKy_QuanLyHieuThuoc.Models;

namespace DuAnCuoiKy_QuanLyHieuThuoc.Business
{
    public interface ITaiKhoanBusiness
    {
        Task<TaiKhoan?> AuthenticateAsync(string username, string password);

        Task UpdateLastLoginAsync(TaiKhoan taiKhoan);
    }
}