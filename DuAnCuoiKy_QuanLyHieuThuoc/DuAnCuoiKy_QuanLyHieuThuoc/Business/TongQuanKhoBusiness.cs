using DuAnCuoiKy_QuanLyHieuThuoc.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DuAnCuoiKy_QuanLyHieuThuoc.Business
{
    public class TongQuanKhoBusiness
    {
        private readonly HieuThuocDbContext _context;

        public TongQuanKhoBusiness(HieuThuocDbContext context)
        {
            _context = context;
        }

        public int GetTongMatHang()
        {
            return _context.SanPhams.Count(sp => sp.TrangThai == true);
        }

        public int GetSoLuongSapHetHang()
        {
            return _context.VwTonKhoSanPhams.Count(sp => sp.SoLuongTon <= sp.MucCanhBao);
        }

        public int GetSoLuongSapHetHan()
        {
            return _context.VwKiemTraHanDungs.Count(sp => sp.SoNgayConLai <= 30);
        }

        public List<VwTonKhoSanPham> GetDsCanNhap(int take = 5)
        {
            return _context.VwTonKhoSanPhams
                .Where(sp => sp.SoLuongTon <= sp.MucCanhBao)
                .OrderBy(sp => sp.SoLuongTon)
                .Take(take)
                .ToList();
        }

        public List<VwKiemTraHanDung> GetDsHetHan(int take = 5)
        {
            return _context.VwKiemTraHanDungs
                .Where(sp => sp.SoNgayConLai <= 60)
                .OrderBy(sp => sp.SoNgayConLai)
                .Take(take)
                .ToList();
        }

        public List<VwTongTienPhieuNhap> GetDsPhieuNhap(int take = 5)
        {
            return _context.VwTongTienPhieuNhaps
                .OrderByDescending(p => p.NgayNhap)
                .Take(take)
                .ToList();
        }
    }
}