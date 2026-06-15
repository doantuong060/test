using System;

namespace DuAnCuoiKy_QuanLyHieuThuoc.Helpers
{
    public static class AutoIDHelper
    {
        public static string GenerateID(string prefix, int currentCount)
        {
            string year = DateTime.Now.Year.ToString();
            string sequence = (currentCount + 1).ToString("D3");

            return $"{prefix}-{year}-{sequence}";
        }
    }
}