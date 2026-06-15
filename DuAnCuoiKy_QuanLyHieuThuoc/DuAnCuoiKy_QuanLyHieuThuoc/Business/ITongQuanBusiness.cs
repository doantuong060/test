using DuAnCuoiKy_QuanLyHieuThuoc.Models.ViewModels;

namespace DuAnCuoiKy_QuanLyHieuThuoc.Business
{
    public interface ITongQuanBusiness
    {
        Task<AdminDashboardViewModel> GetAdminDashboardDataAsync();
    }
}