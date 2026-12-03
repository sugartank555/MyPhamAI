namespace MyPhamAI.ViewModels;

public record TrangThaiThietBiViewModel(
    long Phien,
    string TrangThai,
    string? MaVach,
    DateTimeOffset ThoiDiem,
    DateTimeOffset? LanKetNoiCuoi);
