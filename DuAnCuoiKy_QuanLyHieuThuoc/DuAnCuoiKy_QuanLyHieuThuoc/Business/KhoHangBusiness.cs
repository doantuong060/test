using DuAnCuoiKy_QuanLyHieuThuoc.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DuAnCuoiKy_QuanLyHieuThuoc.Business
{
    public class KhoHangBusiness
    {
        private readonly HieuThuocDbContext _context;

        public KhoHangBusiness(HieuThuocDbContext context)
        {
            _context = context;
        }

        public (List<SanPhamKho> Data, int TotalCount, List<string> Categories) GetTonKhoThucTe(string keyword, string loai, int page, int pageSize)
        {
            var query = _context.SanPhams
                .Include(sp => sp.MaDvtNavigation)
                .Include(sp => sp.LoHangs)
                .Include(sp => sp.Thuoc)
                .Include(sp => sp.VatTuYte)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim().ToLower();
                query = query.Where(sp => sp.TenSp.ToLower().Contains(kw));
            }

            var listSanPhams = query.ToList();
            var listLoaiThuoc = _context.LoaiThuocs.ToList();
            var listLoaiVatTu = _context.LoaiVatTus.ToList();

            var allProducts = listSanPhams.Select(sp =>
            {
                string tenLoai = "Khác";

                if (sp.Thuoc != null)
                {
                    var lt = listLoaiThuoc.FirstOrDefault(l => l.MaLoai == sp.Thuoc.MaLoai);
                    if (lt != null) tenLoai = lt.TenLoai;
                }
                else if (sp.VatTuYte != null)
                {
                    var lv = listLoaiVatTu.FirstOrDefault(l => l.MaLoaiVt == sp.VatTuYte.MaLoaiVt);
                    if (lv != null) tenLoai = lv.TenLoaiVt;
                }

                int tongTonKho = sp.LoHangs?.Sum(lh => lh.SoLuongConLai) ?? 0;

                return new SanPhamKho
                {
                    TenThuoc = sp.TenSp,
                    Loai = tenLoai,
                    DonViTinh = sp.MaDvtNavigation?.TenDvt ?? "",
                    TonKho = tongTonKho,
                    TrangThai = DetermineStatus(tongTonKho)
                };
            }).ToList();

            if (!string.IsNullOrWhiteSpace(loai))
            {
                allProducts = allProducts.Where(p => p.Loai == loai).ToList();
            }

            var categories = new List<string>();
            categories.AddRange(listLoaiThuoc.Select(lt => lt.TenLoai));
            categories.AddRange(listLoaiVatTu.Select(lv => lv.TenLoaiVt));
            categories = categories.Distinct().OrderBy(x => x).ToList();

            int totalCount = allProducts.Count;
            var pagedData = allProducts
                .OrderBy(x => x.TenThuoc) 
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return (pagedData, totalCount, categories);
        }

        private string DetermineStatus(int tonKho)
        {
            if (tonKho <= 0) return "Het hang";
            if (tonKho <= 20) return "Sap het";
            if (tonKho <= 100) return "Binh thuong";
            return "San sang";
        }
    }
}