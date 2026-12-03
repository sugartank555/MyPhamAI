using MyPhamAI.ViewModels;

namespace MyPhamAI.Interfaces;

public interface IDuBaoTonKhoService
{
    Task<DuBaoTonKhoTrangViewModel> LayKetQuaGanNhatAsync(int soNgayDuBao, CancellationToken cancellationToken = default);
    Task<DuBaoTonKhoTrangViewModel> ChayDuBaoAsync(int soNgayDuBao, CancellationToken cancellationToken = default);
}
