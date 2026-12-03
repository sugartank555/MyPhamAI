using MyPhamAI.ViewModels;

namespace MyPhamAI.Interfaces;

public interface IDeepSeekService
{
    bool DaCauHinh { get; }

    Task<string?> TuVanDaAsync(
        string cauHoi,
        string? loaiDa,
        IReadOnlyList<(string VaiTro, string NoiDung)> lichSu,
        IReadOnlyList<(string Ten, string MoTa)> sanPhams,
        CancellationToken cancellationToken = default);

    Task<KetQuaTimKiemAIViewModel?> PhanTichTimKiemSanPhamAsync(
        string cauHoi,
        DuLieuTimKiemAIViewModel tuyChons,
        CancellationToken cancellationToken = default);

    Task<string?> PhanTichDuBaoTonKhoAsync(
        IReadOnlyList<DuBaoTonKhoDongViewModel> ketQuas,
        int soNgayDuBao,
        CancellationToken cancellationToken = default);
}
