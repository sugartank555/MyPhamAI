namespace MyPhamAI.Interfaces;

public interface ILiveChatImageStorage
{
    Task<LiveChatStoredImage> LuuAsync(IFormFile anhGoc, IFormFile anhThuNho, CancellationToken cancellationToken = default);
    Task XoaAsync(LiveChatStoredImage anh, CancellationToken cancellationToken = default);
}

public sealed record LiveChatStoredImage(
    string TenTepGoc,
    string LoaiNoiDung,
    long DungLuong,
    string DuongDanGoc,
    string DuongDanThumbnail);
