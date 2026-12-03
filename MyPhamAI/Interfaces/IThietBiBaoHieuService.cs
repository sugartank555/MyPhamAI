using MyPhamAI.ViewModels;

namespace MyPhamAI.Interfaces;

public interface IThietBiBaoHieuService
{
    TrangThaiThietBiViewModel LayTrangThai(string maThietBi);
    TrangThaiThietBiViewModel GhiNhanKetNoi(string maThietBi);
    TrangThaiThietBiViewModel PhatTinHieu(string maThietBi, string trangThai, string? maVach);
}
