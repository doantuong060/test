using System.Security.Claims;

namespace DuAnCuoiKy_QuanLyHieuThuoc.Extensions
{
    public static class UserExtension
    {
        public static string GetMaNV(this ClaimsPrincipal user)
        {
            return user.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        }

        public static string GetHoTen(this ClaimsPrincipal user)
        {
            return user.FindFirstValue(ClaimTypes.Name) ?? "Chưa rõ";
        }

        public static string GetRole(this ClaimsPrincipal user)
        {
            return user.FindFirstValue(ClaimTypes.Role) ?? "";
        }
    }
}