using System.IO;
using Microsoft.AspNetCore.Hosting;

namespace DuAnCuoiKy_QuanLyHieuThuoc.Helpers
{
    public static class ImageHelper
    {
        public static string GetProductImagePath(IWebHostEnvironment env, string maSp)
        {
            string[] extensions = { ".jpg", ".png", ".jpeg", ".webp", ".gif" };

            string[] folders = { "thuoc", "vattu" };

            if (env == null || string.IsNullOrWhiteSpace(maSp)) return null;

            foreach (var folder in folders)
            {
                foreach (var ext in extensions)
                {
                    string relativePath = $"/images/{folder}/{maSp}{ext}";
                    string absolutePath = Path.Combine(env.WebRootPath, "images", folder, maSp + ext);

                    if (File.Exists(absolutePath))
                    {
                        return relativePath;
                    }
                }
            }
            return null;
        }
    }
}