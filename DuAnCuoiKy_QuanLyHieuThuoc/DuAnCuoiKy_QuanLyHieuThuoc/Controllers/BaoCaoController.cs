using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DuAnCuoiKy_QuanLyHieuThuoc.Business;

namespace DuAnCuoiKy_QuanLyHieuThuoc.Controllers
{
    [Authorize(Roles = "QuanLy")]
    public class BaoCaoController : Controller
    {
        private readonly IBaoCaoBusiness _reportService;
        public BaoCaoController(IBaoCaoBusiness reportService) => _reportService = reportService;

        public async Task<IActionResult> Index()
        {
            var data = await _reportService.GetFullReportAsync();
            return View(data);
        }
        [HttpGet]
        public async Task<IActionResult> XuatExcel()
        {
            var bytes = await _reportService.XuatExcelAsync();
            var thang = DateTime.Now.ToString("MM_yyyy");
            return File(bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"BaoCao_T{thang}.xlsx");
        }
    }
}