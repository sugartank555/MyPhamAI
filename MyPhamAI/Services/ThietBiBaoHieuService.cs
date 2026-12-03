using System.Collections.Concurrent;
using MyPhamAI.Interfaces;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Services;

public class ThietBiBaoHieuService : IThietBiBaoHieuService
{
    private readonly ConcurrentDictionary<string, TrangThaiThietBiViewModel> _trangThai =
        new(StringComparer.OrdinalIgnoreCase);

    public TrangThaiThietBiViewModel LayTrangThai(string maThietBi)
    {
        return _trangThai.TryGetValue(ChuanHoa(maThietBi), out var trangThai)
            ? trangThai
            : new TrangThaiThietBiViewModel(0, "Cho", null, DateTimeOffset.UtcNow, null);
    }

    public TrangThaiThietBiViewModel GhiNhanKetNoi(string maThietBi)
    {
        var khoa = ChuanHoa(maThietBi);
        var bayGio = DateTimeOffset.UtcNow;
        return _trangThai.AddOrUpdate(
            khoa,
            _ => new TrangThaiThietBiViewModel(0, "Cho", null, bayGio, bayGio),
            (_, hienTai) => hienTai with { LanKetNoiCuoi = bayGio });
    }

    public TrangThaiThietBiViewModel PhatTinHieu(
        string maThietBi,
        string trangThai,
        string? maVach)
    {
        var khoa = ChuanHoa(maThietBi);
        return _trangThai.AddOrUpdate(
            khoa,
            _ => new TrangThaiThietBiViewModel(1, trangThai, maVach, DateTimeOffset.UtcNow, null),
            (_, hienTai) => new TrangThaiThietBiViewModel(
                hienTai.Phien + 1,
                trangThai,
                maVach,
                DateTimeOffset.UtcNow,
                hienTai.LanKetNoiCuoi));
    }

    private static string ChuanHoa(string maThietBi) => maThietBi.Trim().ToLowerInvariant();
}
