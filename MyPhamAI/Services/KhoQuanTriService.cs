using Microsoft.EntityFrameworkCore; using MyPhamAI.Data; using MyPhamAI.Interfaces; using MyPhamAI.Models; using MyPhamAI.ViewModels;
namespace MyPhamAI.Services;
public class KhoQuanTriService : IKhoQuanTriService
{
    private readonly ApplicationDbContext _duLieu; public KhoQuanTriService(ApplicationDbContext duLieu) => _duLieu = duLieu;
    public Task<List<Kho>> LayDanhSachAsync() => _duLieu.Khos.OrderBy(x => x.TenKho).AsNoTracking().ToListAsync(); public Task<Kho?> LayTheoIdAsync(int id) => _duLieu.Khos.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<string?> LuuAsync(KhoChinhSuaViewModel duLieu) { var ma = duLieu.MaKho.Trim().ToUpperInvariant(); if (await _duLieu.Khos.AnyAsync(x => x.MaKho == ma && x.Id != duLieu.Id)) return "Mã kho đã tồn tại."; var item = duLieu.Id == 0 ? new Kho { NgayTao = DateTime.UtcNow } : await _duLieu.Khos.FindAsync(duLieu.Id); if (item is null) return "Không tìm thấy kho."; item.MaKho = ma; item.TenKho = duLieu.TenKho.Trim(); item.DiaChi = duLieu.DiaChi?.Trim(); item.DangHoatDong = duLieu.DangHoatDong; if (duLieu.Id == 0) _duLieu.Khos.Add(item); await _duLieu.SaveChangesAsync(); return null; }
    public async Task<string?> DoiTrangThaiAsync(int id) { var item = await _duLieu.Khos.FindAsync(id); if (item is null) return "Không tìm thấy kho."; item.DangHoatDong = !item.DangHoatDong; await _duLieu.SaveChangesAsync(); return null; }
}
