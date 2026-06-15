using Microsoft.EntityFrameworkCore;
using DuAnCuoiKy_QuanLyHieuThuoc.Models;
using DuAnCuoiKy_QuanLyHieuThuoc.Models.ViewModels;

namespace DuAnCuoiKy_QuanLyHieuThuoc.Business
{
    public class SanPhamBusiness : ISanPhamBusiness
    {
        private readonly HieuThuocDbContext _context;
        public SanPhamBusiness(HieuThuocDbContext context) => _context = context;

        public async Task<ProductIndexViewModel> GetProductIndexDataAsync(string search, string loai)
        {
            var model = new ProductIndexViewModel();

            var baseTonKhoQuery = _context.VwTonKhoSanPhams;

            model.TongSanPham = await baseTonKhoQuery.CountAsync();
            model.SoLuongSapHet = await baseTonKhoQuery.CountAsync(p => p.SoLuongTon <= p.MucCanhBao);
            model.SoLuongSapHetHan = await _context.VwKiemTraHanDungs.CountAsync(l => l.SoNgayConLai <= 30);

            var displayQuery = baseTonKhoQuery.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                displayQuery = displayQuery.Where(p => p.TenSp.Contains(search) || p.MaSp.Contains(search));

            if (!string.IsNullOrEmpty(loai) && loai != "Tất cả")
                displayQuery = displayQuery.Where(p => p.LoaiSp == loai);

            model.Products = await displayQuery.OrderBy(p => p.MaSp).ToListAsync();

            return model;
        }

        public async Task<bool> AddProductAsync(AddProductViewModel model)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                string prefix = model.LoaiSp == "THUOC" ? "TH" : "VT";

                var maxMaSp = await _context.SanPhams
                    .Where(s => s.MaSp.StartsWith(prefix) && s.MaSp.Length == 6)
                    .OrderByDescending(s => s.MaSp) 
                    .Select(s => s.MaSp)
                    .FirstOrDefaultAsync();

                int nextId = 1;

                if (!string.IsNullOrEmpty(maxMaSp))
                {
                    string numberPart = maxMaSp.Substring(2); 
                    if (int.TryParse(numberPart, out int parsedId))
                    {
                        nextId = parsedId + 1;
                    }
                }

                string newMaSp = prefix + nextId.ToString("D4");

                var sp = new SanPham
                {
                    MaSp = newMaSp,
                    TenSp = model.TenSp,
                    MaDvt = model.MaDvt,
                    GiaBan = model.GiaBan,
                    MucCanhBao = model.MucCanhBao,
                    LoaiSp = model.LoaiSp,
                    TrangThai = true
                };
                _context.SanPhams.Add(sp);

                if (model.LoaiSp == "THUOC")
                {
                    var thuoc = new Thuoc
                    {
                        MaSp = newMaSp,
                        MaLoai = model.MaLoai!,
                        CanToa = model.CanToa,
                        GhiChu = model.GhiChu
                    };
                    _context.Thuocs.Add(thuoc);
                }
                else
                {
                    var vtyt = new VatTuYte
                    {
                        MaSp = newMaSp,
                        MaLoaiVt = model.MaLoaiVt!,
                        NhaSanXuat = model.NhaSanXuat
                    };
                    _context.VatTuYtes.Add(vtyt);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Lỗi Thêm Sản Phẩm]: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"[Chi tiết lỗi]: {ex.InnerException.Message}");
                }

                await transaction.RollbackAsync();
                return false;
            }
        }
    }
}