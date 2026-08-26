using Microsoft.EntityFrameworkCore; using MyPhamAI.Data; using MyPhamAI.Interfaces; using MyPhamAI.Models; using MyPhamAI.ViewModels;
namespace MyPhamAI.Services;
public class NhaCungCapQuanTriService : INhaCungCapQuanTriService
{
    private readonly ApplicationDbContext _duLieu; public NhaCungCapQuanTriService(ApplicationDbContext duLieu) => _duLieu = duLieu;
    public Task<List<NhaCungCap>> LayDanhSachAsync() => _duLieu.NhaCungCaps.OrderBy(x => x.TenNhaCungCap).AsNoTracking().ToListAsync(); public Task<NhaCungCap?> LayTheoIdAsync(int id) => _duLieu.NhaCungCaps.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<string?> LuuAsync(NhaCungCapChinhSuaViewModel duLieu) { var ma = duLieu.MaNhaCungCap.Trim().ToUpperInvariant(); if (await _duLieu.NhaCungCaps.AnyAsync(x => x.MaNhaCungCap == ma && x.Id != duLieu.Id)) return "Mã nhà cung cấp đã tồn tại."; var item = duLieu.Id == 0 ? new NhaCungCap { NgayTao = DateTime.UtcNow } : await _duLieu.NhaCungCaps.FindAsync(duLieu.Id); if (item is null) return "Không tìm thấy nhà cung cấp."; item.MaNhaCungCap = ma; item.TenNhaCungCap = duLieu.TenNhaCungCap.Trim(); item.NguoiLienHe = duLieu.NguoiLienHe?.Trim(); item.SoDienThoai = duLieu.SoDienThoai?.Trim(); item.Email = duLieu.Email?.Trim().ToLowerInvariant(); item.DiaChi = duLieu.DiaChi?.Trim(); item.DangHoatDong = duLieu.DangHoatDong; if (duLieu.Id == 0) _duLieu.NhaCungCaps.Add(item); await _duLieu.SaveChangesAsync(); return null; }
    public async Task<string?> DoiTrangThaiAsync(int id) { var item = await _duLieu.NhaCungCaps.FindAsync(id); if (item is null) return "Không tìm thấy nhà cung cấp."; item.DangHoatDong = !item.DangHoatDong; await _duLieu.SaveChangesAsync(); return null; }
}
