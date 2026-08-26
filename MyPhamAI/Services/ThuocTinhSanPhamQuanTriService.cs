using Microsoft.EntityFrameworkCore;
using MyPhamAI.Data;
using MyPhamAI.Interfaces;
using MyPhamAI.Models;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Services;

public class ThuocTinhSanPhamQuanTriService : IThuocTinhSanPhamQuanTriService
{
    private readonly ApplicationDbContext _duLieu;
    public ThuocTinhSanPhamQuanTriService(ApplicationDbContext duLieu) => _duLieu = duLieu;
    public Task<List<LoaiDa>> LayLoaiDasAsync() => _duLieu.LoaiDas.OrderBy(x => x.TenLoaiDa).AsNoTracking().ToListAsync();
    public Task<LoaiDa?> LayLoaiDaAsync(int id) => _duLieu.LoaiDas.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public Task<List<CongDung>> LayCongDungsAsync() => _duLieu.CongDungs.OrderBy(x => x.TenCongDung).AsNoTracking().ToListAsync();
    public Task<CongDung?> LayCongDungAsync(int id) => _duLieu.CongDungs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<string?> LuuLoaiDaAsync(ThuocTinhSanPhamChinhSuaViewModel duLieu) => await LuuAsync(duLieu, true);
    public async Task<string?> LuuCongDungAsync(ThuocTinhSanPhamChinhSuaViewModel duLieu) => await LuuAsync(duLieu, false);
    private async Task<string?> LuuAsync(ThuocTinhSanPhamChinhSuaViewModel duLieu, bool laLoaiDa)
    {
        if (laLoaiDa)
        {
            if (await _duLieu.LoaiDas.AnyAsync(x => x.TenLoaiDa == duLieu.Ten.Trim() && x.Id != duLieu.Id)) return "Loại da đã tồn tại.";
            var item = duLieu.Id == 0 ? new LoaiDa() : await _duLieu.LoaiDas.FindAsync(duLieu.Id); if (item is null) return "Không tìm thấy loại da.";
            item.TenLoaiDa = duLieu.Ten.Trim(); item.MoTa = duLieu.MoTa?.Trim(); if (duLieu.Id == 0) _duLieu.LoaiDas.Add(item);
        }
        else
        {
            if (await _duLieu.CongDungs.AnyAsync(x => x.TenCongDung == duLieu.Ten.Trim() && x.Id != duLieu.Id)) return "Công dụng đã tồn tại.";
            var item = duLieu.Id == 0 ? new CongDung() : await _duLieu.CongDungs.FindAsync(duLieu.Id); if (item is null) return "Không tìm thấy công dụng.";
            item.TenCongDung = duLieu.Ten.Trim(); item.MoTa = duLieu.MoTa?.Trim(); if (duLieu.Id == 0) _duLieu.CongDungs.Add(item);
        }
        await _duLieu.SaveChangesAsync(); return null;
    }
}
