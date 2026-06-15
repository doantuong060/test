using System.ComponentModel.DataAnnotations;

namespace DuAnCuoiKy_QuanLyHieuThuoc.Models.ViewModels
{
    public class AddStaffViewModel
    {
        [Required(ErrorMessage = "Họ tên không được để trống")]
        public string HoTen { get; set; } = null!;

        public DateTime? NgaySinh { get; set; }

        [Required(ErrorMessage = "Số điện thoại là bắt buộc")]
        [RegularExpression(@"^\d{10,11}$", ErrorMessage = "SĐT không hợp lệ (10-11 chữ số)")]
        public string SoDienThoai { get; set; } = null!;

        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        public string? Email { get; set; }

        public string GioiTinh { get; set; } = "Nam";

        [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
        [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "Tên đăng nhập chỉ được dùng chữ cái và số, không dấu cách hay ký tự đặc biệt")]
        public string TenDangNhap { get; set; } = null!;

        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*@).{6,}$",
            ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự, gồm chữ HOA, chữ thường và ký tự @. VD: Abc@123")]
        public string MatKhau { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng chọn vai trò")]
        public string MaVaiTro { get; set; } = null!;
    }

    public class EditStaffViewModel
    {
        [Required]
        public string MaNv { get; set; } = null!;

        [Required(ErrorMessage = "Họ tên không được để trống")]
        public string HoTen { get; set; } = null!;

        public DateTime? NgaySinh { get; set; }

        [Required(ErrorMessage = "Số điện thoại là bắt buộc")]
        [RegularExpression(@"^\d{10,11}$", ErrorMessage = "SĐT không hợp lệ (10-11 chữ số)")]
        public string SoDienThoai { get; set; } = null!;

        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        public string? Email { get; set; }

        public string GioiTinh { get; set; } = "Nam";

        [Required(ErrorMessage = "Vui lòng chọn vai trò")]
        public string MaVaiTro { get; set; } = null!;

        [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*@).{6,}$",
            ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự, gồm chữ HOA, chữ thường và ký tự @. VD: Abc@123")]
        public string? MatKhauMoi { get; set; }
    }
}