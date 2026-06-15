using DuAnCuoiKy_QuanLyHieuThuoc.Models.ViewModels;

namespace DuAnCuoiKy_QuanLyHieuThuoc.Business
{
    public interface IBaoCaoBusiness
    {
        Task<ReportViewModel> GetFullReportAsync();
        Task<byte[]> XuatExcelAsync();
    }
}
