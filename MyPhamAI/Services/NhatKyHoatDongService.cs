using MyPhamAI.Data;using MyPhamAI.Interfaces;using MyPhamAI.Models;
namespace MyPhamAI.Services;
public class NhatKyHoatDongService:INhatKyHoatDongService{private readonly ApplicationDbContext _d;public NhatKyHoatDongService(ApplicationDbContext d)=>_d=d;public async Task GhiAsync(int? nd,string hd,string dt,string? ma,string noidung){_d.NhatKyHoatDongs.Add(new NhatKyHoatDong{NguoiDungId=nd,HanhDong=hd,DoiTuong=dt,MaDoiTuong=ma,NoiDung=noidung,NgayTao=DateTime.UtcNow});await _d.SaveChangesAsync();}}
