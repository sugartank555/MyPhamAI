using MyPhamAI.Interfaces;

namespace MyPhamAI.Services;

public sealed class LocalLiveChatImageStorage : ILiveChatImageStorage
{
    public const long DungLuongToiDa = 100 * 1024 * 1024;
    public const long DungLuongThumbnailToiDa = 700 * 1024;
    private readonly IWebHostEnvironment _moiTruong;

    public LocalLiveChatImageStorage(IWebHostEnvironment moiTruong) => _moiTruong = moiTruong;

    public async Task<LiveChatStoredImage> LuuAsync(IFormFile anhGoc, IFormFile anhThuNho, CancellationToken cancellationToken = default)
    {
        var (duoiAnhGoc, mimeAnhGoc) = await KiemTraAsync(anhGoc, DungLuongToiDa, cancellationToken);
        var (duoiThumbnail, _) = await KiemTraAsync(anhThuNho, DungLuongThumbnailToiDa, cancellationToken);
        var thuMucTheoNgay = $"{DateTime.UtcNow:yyyy/MM}";
        var thuMucVatLy = Path.GetFullPath(Path.Combine(_moiTruong.WebRootPath, "uploads", "live-chat", thuMucTheoNgay));
        var thuMucGoc = Path.GetFullPath(Path.Combine(_moiTruong.WebRootPath, "uploads", "live-chat"));
        if (!thuMucVatLy.StartsWith(thuMucGoc, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Đường dẫn lưu ảnh không hợp lệ.");

        Directory.CreateDirectory(thuMucVatLy);
        var maAnh = Guid.NewGuid().ToString("N");
        var tenAnhGoc = $"{maAnh}-full{duoiAnhGoc}";
        var tenThumbnail = $"{maAnh}-thumb{duoiThumbnail}";
        var tepAnhGoc = Path.Combine(thuMucVatLy, tenAnhGoc);
        var tepThumbnail = Path.Combine(thuMucVatLy, tenThumbnail);

        try
        {
            await LuuTepAsync(anhGoc, tepAnhGoc, cancellationToken);
            await LuuTepAsync(anhThuNho, tepThumbnail, cancellationToken);
        }
        catch
        {
            XoaNeuTonTai(tepAnhGoc);
            XoaNeuTonTai(tepThumbnail);
            throw;
        }

        var duongDanCongKhai = $"/uploads/live-chat/{thuMucTheoNgay.Replace('\\', '/')}";
        var tenTepGoc = Path.GetFileName(anhGoc.FileName);
        if (tenTepGoc.Length > 255) tenTepGoc = tenTepGoc[..255];
        return new LiveChatStoredImage(tenTepGoc, mimeAnhGoc, anhGoc.Length,
            $"{duongDanCongKhai}/{tenAnhGoc}", $"{duongDanCongKhai}/{tenThumbnail}");
    }

    public Task XoaAsync(LiveChatStoredImage anh, CancellationToken cancellationToken = default)
    {
        XoaDuongDanCongKhai(anh.DuongDanGoc);
        XoaDuongDanCongKhai(anh.DuongDanThumbnail);
        return Task.CompletedTask;
    }

    private static async Task<(string DuoiTep, string Mime)> KiemTraAsync(IFormFile tep, long dungLuongToiDa, CancellationToken cancellationToken)
    {
        if (tep.Length is < 1 || tep.Length > dungLuongToiDa)
            throw new ArgumentException($"Ảnh phải có dung lượng từ 1 byte đến {dungLuongToiDa / 1024 / 1024.0:0.#} MB.");

        var dauTep = new byte[16];
        await using var stream = tep.OpenReadStream();
        var soByte = await stream.ReadAsync(dauTep.AsMemory(0, dauTep.Length), cancellationToken);
        if (soByte >= 3 && dauTep[0] == 0xFF && dauTep[1] == 0xD8 && dauTep[2] == 0xFF) return (".jpg", "image/jpeg");
        if (soByte >= 8 && dauTep.AsSpan(0, 8).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A })) return (".png", "image/png");
        if (soByte >= 12 && dauTep.AsSpan(0, 4).SequenceEqual("RIFF"u8) && dauTep.AsSpan(8, 4).SequenceEqual("WEBP"u8)) return (".webp", "image/webp");
        if (soByte >= 6 && (dauTep.AsSpan(0, 6).SequenceEqual("GIF87a"u8) || dauTep.AsSpan(0, 6).SequenceEqual("GIF89a"u8))) return (".gif", "image/gif");
        if (soByte >= 4 && (dauTep.AsSpan(0, 4).SequenceEqual(new byte[] { 0x49, 0x49, 0x2A, 0x00 })
            || dauTep.AsSpan(0, 4).SequenceEqual(new byte[] { 0x4D, 0x4D, 0x00, 0x2A })))
        {
            var laDng = string.Equals(Path.GetExtension(tep.FileName), ".dng", StringComparison.OrdinalIgnoreCase);
            return laDng ? (".dng", "image/x-adobe-dng") : (".tiff", "image/tiff");
        }
        if (soByte >= 12 && dauTep.AsSpan(4, 4).SequenceEqual("ftyp"u8))
        {
            var thuongHieu = System.Text.Encoding.ASCII.GetString(dauTep, 8, 4);
            if (thuongHieu is "heic" or "heix" or "hevc" or "hevx") return (".heic", "image/heic");
            if (thuongHieu is "mif1" or "msf1") return (".heif", "image/heif");
        }
        throw new ArgumentException("Tệp không phải ảnh JPG, PNG, WEBP, GIF, HEIC, HEIF, TIFF hoặc DNG hợp lệ.");
    }

    private static async Task LuuTepAsync(IFormFile tep, string duongDan, CancellationToken cancellationToken)
    {
        await using var dich = new FileStream(duongDan, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true);
        await tep.CopyToAsync(dich, cancellationToken);
    }

    private void XoaDuongDanCongKhai(string duongDan)
    {
        var duongDanTuongDoi = duongDan.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var duongDanVatLy = Path.GetFullPath(Path.Combine(_moiTruong.WebRootPath, duongDanTuongDoi));
        var thuMucGoc = Path.GetFullPath(Path.Combine(_moiTruong.WebRootPath, "uploads", "live-chat"));
        if (duongDanVatLy.StartsWith(thuMucGoc + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) XoaNeuTonTai(duongDanVatLy);
    }

    private static void XoaNeuTonTai(string duongDan) { if (File.Exists(duongDan)) File.Delete(duongDan); }
}
