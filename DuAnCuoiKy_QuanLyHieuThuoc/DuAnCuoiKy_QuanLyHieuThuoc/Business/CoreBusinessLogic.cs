using DuAnCuoiKy_QuanLyHieuThuoc.Models;
using System.Collections.Generic;
using System.Linq;

namespace DuAnCuoiKy_QuanLyHieuThuoc.Business
{
    public class CoreBusinessLogic
    {
        private readonly HieuThuocDbContext _context;

        public CoreBusinessLogic(HieuThuocDbContext context)
        {
            _context = context;
        }

        public void TruKhoFEFO(string maSP, int soLuongCanTru)
        {
            var danhSachLo = _context.LoHangs
                .Where(l => l.MaSp == maSP && l.SoLuongConLai > 0)
                .OrderBy(l => l.HanSuDung)
                .ToList();

            int soLuongConThieu = soLuongCanTru;

            foreach (var lo in danhSachLo)
            {
                if (soLuongConThieu <= 0) break;

                if (lo.SoLuongConLai >= soLuongConThieu)
                {
                    lo.SoLuongConLai -= soLuongConThieu;
                    soLuongConThieu = 0;
                }
                else
                {
                    soLuongConThieu -= lo.SoLuongConLai;
                    lo.SoLuongConLai = 0;
                }
            }

            _context.SaveChanges();
        }
        public decimal TinhDiemTichLuy(string maKH)
        {
            var tongChiTieu = _context.HoaDons
                .Where(hd => hd.MaKh == maKH)
                .Sum(hd => hd.TongTien ?? 0);

            decimal diemTichLuy = Math.Floor(tongChiTieu / 100000);

            return diemTichLuy;
        }
    }
}