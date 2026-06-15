using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using DuAnCuoiKy_QuanLyHieuThuoc.Models;
using DuAnCuoiKy_QuanLyHieuThuoc.Business;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<HieuThuocDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Home/Login";
        options.LogoutPath = "/Home/Logout";
        options.AccessDeniedPath = "/Home/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.Cookie.HttpOnly = true;
    });

builder.Services.AddScoped<ITaiKhoanBusiness, TaiKhoanBusiness>();

builder.Services.AddScoped<ITongQuanBusiness, TongQuanBusiness>();
builder.Services.AddScoped<IBaoCaoBusiness, BaoCaoBusiness>();
builder.Services.AddScoped<INhanVienBusiness, NhanVienBusiness>();
builder.Services.AddScoped<ISanPhamBusiness, SanPhamBusiness>();
builder.Services.AddScoped<INhaCungCapBusiness, NhaCungCapBusiness>();

builder.Services.AddScoped<BanHangsBusiness>();
builder.Services.AddScoped<LichSuHoaDonBusiness>();
builder.Services.AddScoped<TongQuanCaLamBusiness>();

builder.Services.AddScoped<KhoHangBusiness>();
builder.Services.AddScoped<TongQuanKhoBusiness>();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();        
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Login}/{id?}");

app.Run();