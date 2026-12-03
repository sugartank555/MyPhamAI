using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using MyPhamAI.Interfaces;
using MyPhamAI.ViewModels;

namespace MyPhamAI.Services;

public class DeepSeekService : IDeepSeekService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<DeepSeekService> _ghiNhatKy;
    private readonly string? _apiKey;
    private readonly string _model;

    public DeepSeekService(HttpClient httpClient, IConfiguration cauHinh, ILogger<DeepSeekService> ghiNhatKy)
    {
        _httpClient = httpClient;
        _ghiNhatKy = ghiNhatKy;
        _apiKey = Environment.GetEnvironmentVariable("DEEPSEEK_API_KEY")
                  ?? cauHinh["DEEPSEEK_API_KEY"]
                  ?? cauHinh["DeepSeek:ApiKey"];
        _model = cauHinh["DeepSeek:Model"] ?? "deepseek-v4-flash";
    }

    public bool DaCauHinh => !string.IsNullOrWhiteSpace(_apiKey);

    public async Task<string?> TuVanDaAsync(
        string cauHoi,
        string? loaiDa,
        IReadOnlyList<(string VaiTro, string NoiDung)> lichSu,
        IReadOnlyList<(string Ten, string MoTa)> sanPhams,
        CancellationToken cancellationToken = default)
    {
        if (!DaCauHinh) return null;

        var danhSachSanPham = sanPhams.Count == 0
            ? "Cửa hàng chưa có sản phẩm phù hợp để giới thiệu."
            : string.Join("\n", sanPhams.Select((x, i) => $"{i + 1}. {x.Ten}: {x.MoTa}"));
        var systemPrompt = $$"""
            Bạn là MyPhamAI, trợ lý tư vấn chăm sóc da bằng tiếng Việt.
            Hãy trả lời rõ ràng, thân thiện và súc tích, ưu tiên một chu trình sáng/tối dễ thực hiện.
            Không dùng Markdown, dấu **, tiêu đề # hoặc bảng; dùng văn bản thuần và danh sách đánh số ngắn.
            Không chẩn đoán bệnh, không kê đơn, không cam kết chữa khỏi. Nếu có dấu hiệu đau, sưng,
            mưng mủ lan rộng, dị ứng nặng hoặc tình trạng kéo dài, hãy khuyên người dùng gặp bác sĩ da liễu.
            Nhắc thử sản phẩm trên vùng da nhỏ 24–48 giờ, thêm hoạt chất từ từ và dùng chống nắng ban ngày.
            Chỉ nêu tên sản phẩm khi tên đó có trong danh sách cửa hàng bên dưới; không tự bịa sản phẩm.
            Nếu thông tin chưa đủ, hãy hỏi tối đa 2 câu ngắn để làm rõ.

            Loại da người dùng chọn: {{(string.IsNullOrWhiteSpace(loaiDa) ? "Chưa xác định" : loaiDa)}}
            Sản phẩm cửa hàng có thể tham khảo:
            {{danhSachSanPham}}
            """;

        var messages = new List<DeepSeekMessage> { new("system", systemPrompt) };
        messages.AddRange(lichSu.TakeLast(10).Select(x => new DeepSeekMessage(
            x.VaiTro == "KhachHang" ? "user" : "assistant", x.NoiDung)));
        messages.Add(new DeepSeekMessage("user", cauHoi.Trim()));

        var request = new DeepSeekRequest(
            _model, messages, false, 700, new DeepSeekThinking("disabled"));

        try
        {
            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "chat/completions")
            {
                Content = JsonContent.Create(request)
            };
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _ghiNhatKy.LogWarning("DeepSeek trả về HTTP {StatusCode} khi tư vấn da.", (int)response.StatusCode);
                return null;
            }

            var result = await response.Content.ReadFromJsonAsync<DeepSeekResponse>(cancellationToken: cancellationToken);
            var noiDung = result?.Choices.FirstOrDefault()?.Message.Content?.Trim();
            return string.IsNullOrWhiteSpace(noiDung) ? null : noiDung;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            _ghiNhatKy.LogWarning("DeepSeek hết thời gian phản hồi khi tư vấn da.");
            return null;
        }
        catch (Exception ngoaiLe)
        {
            _ghiNhatKy.LogError(ngoaiLe, "Không thể gọi DeepSeek để tư vấn da.");
            return null;
        }
    }

    public async Task<KetQuaTimKiemAIViewModel?> PhanTichTimKiemSanPhamAsync(
        string cauHoi,
        DuLieuTimKiemAIViewModel tuyChons,
        CancellationToken cancellationToken = default)
    {
        if (!DaCauHinh || string.IsNullOrWhiteSpace(cauHoi)) return null;

        static string LietKe(IEnumerable<DanhMucLuaChonViewModel> items) =>
            string.Join(", ", items.Select(x => $"{x.Id}:{x.Ten}"));

        var systemPrompt = $$"""
            Bạn phân tích yêu cầu tìm mỹ phẩm tiếng Việt thành JSON để lọc database.
            Chỉ được dùng ID có trong danh sách. Không đoán hoặc tạo ID mới.
            Quy đổi "nghìn", "k" thành 1.000 VND và "triệu", "tr" thành 1.000.000 VND.
            tuKhoa chỉ chứa tên sản phẩm, thành phần hoặc từ khóa còn lại; bỏ các từ hội thoại dư thừa.
            sapXep chỉ nhận: "gia-tang", "gia-giam", "noi-bat" hoặc null.
            Trả đúng một JSON theo mẫu, mọi trường không xác định phải là null:
            {"tuKhoa":null,"danhMucId":null,"thuongHieuId":null,"loaiDaId":null,"congDungId":null,"giaTu":null,"giaDen":null,"sapXep":null}

            Danh mục: {{LietKe(tuyChons.DanhMucs)}}
            Thương hiệu: {{LietKe(tuyChons.ThuongHieus)}}
            Loại da: {{LietKe(tuyChons.LoaiDas)}}
            Công dụng: {{LietKe(tuyChons.CongDungs)}}
            """;
        var messages = new List<DeepSeekMessage>
        {
            new("system", systemPrompt),
            new("user", cauHoi.Trim())
        };
        var request = new
        {
            model = _model,
            messages,
            stream = false,
            max_tokens = 300,
            thinking = new { type = "disabled" },
            response_format = new { type = "json_object" }
        };

        try
        {
            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "chat/completions")
            {
                Content = JsonContent.Create(request)
            };
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _ghiNhatKy.LogWarning("DeepSeek trả về HTTP {StatusCode} khi AI Search.", (int)response.StatusCode);
                return null;
            }

            var apiResult = await response.Content.ReadFromJsonAsync<DeepSeekResponse>(cancellationToken: cancellationToken);
            var json = apiResult?.Choices.FirstOrDefault()?.Message.Content;
            if (string.IsNullOrWhiteSpace(json)) return null;

            var ketQua = JsonSerializer.Deserialize<KetQuaTimKiemAIViewModel>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (ketQua is null) return null;

            ketQua.DanhMucId = KiemTraId(ketQua.DanhMucId, tuyChons.DanhMucs);
            ketQua.ThuongHieuId = KiemTraId(ketQua.ThuongHieuId, tuyChons.ThuongHieus);
            ketQua.LoaiDaId = KiemTraId(ketQua.LoaiDaId, tuyChons.LoaiDas);
            ketQua.CongDungId = KiemTraId(ketQua.CongDungId, tuyChons.CongDungs);
            ketQua.GiaTu = ChuanHoaGia(ketQua.GiaTu);
            ketQua.GiaDen = ChuanHoaGia(ketQua.GiaDen);
            if (ketQua.GiaTu is not null && ketQua.GiaDen is not null && ketQua.GiaTu > ketQua.GiaDen)
            {
                (ketQua.GiaTu, ketQua.GiaDen) = (ketQua.GiaDen, ketQua.GiaTu);
            }
            if (ketQua.SapXep is not ("gia-tang" or "gia-giam" or "noi-bat")) ketQua.SapXep = null;
            ketQua.TuKhoa = string.IsNullOrWhiteSpace(ketQua.TuKhoa)
                ? null
                : ketQua.TuKhoa.Trim()[..Math.Min(ketQua.TuKhoa.Trim().Length, 100)];
            return ketQua;
        }
        catch (Exception ngoaiLe)
        {
            _ghiNhatKy.LogError(ngoaiLe, "Không thể phân tích AI Search bằng DeepSeek.");
            return null;
        }
    }

    private static int? KiemTraId(int? id, IEnumerable<DanhMucLuaChonViewModel> tuyChons) =>
        id is not null && tuyChons.Any(x => x.Id == id) ? id : null;

    public async Task<string?> PhanTichDuBaoTonKhoAsync(
        IReadOnlyList<DuBaoTonKhoDongViewModel> ketQuas,
        int soNgayDuBao,
        CancellationToken cancellationToken = default)
    {
        if (!DaCauHinh || ketQuas.Count == 0) return null;

        var duLieu = string.Join("\n", ketQuas.Take(50).Select(x =>
            $"- {x.MaSanPham} | {x.TenSanPham} | tồn {x.TonHienTai} | " +
            $"nhu cầu {x.NhuCauDuBao:0.##} | tồn an toàn {x.TonAnToan} | " +
            $"đề xuất nhập {x.SoLuongDeXuatNhap} | cảnh báo {x.MucDoCanhBao}"));
        var systemPrompt = $$"""
            Bạn là trợ lý lập kế hoạch tồn kho mỹ phẩm. Dựa duy nhất vào bảng dự báo đã tính,
            hãy viết tiếng Việt từ 3 đến 5 câu ngắn: nêu rủi ro quan trọng nhất, tối đa 3 sản phẩm
            cần ưu tiên nhập và một hành động đề xuất. Không thay đổi số liệu, không bịa nguyên nhân,
            không dùng Markdown dạng bảng. Đây là gợi ý hỗ trợ quyết định, cần kiểm tra với nhà cung cấp.
            Kỳ dự báo: {{soNgayDuBao}} ngày.

            {{duLieu}}
            """;
        var request = new DeepSeekRequest(
            _model,
            [new DeepSeekMessage("system", systemPrompt), new DeepSeekMessage("user", "Hãy tóm tắt kế hoạch nhập hàng ưu tiên.")],
            false,
            450,
            new DeepSeekThinking("disabled"));

        try
        {
            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "chat/completions")
            {
                Content = JsonContent.Create(request)
            };
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _ghiNhatKy.LogWarning("DeepSeek trả về HTTP {StatusCode} khi phân tích tồn kho.", (int)response.StatusCode);
                return null;
            }

            var result = await response.Content.ReadFromJsonAsync<DeepSeekResponse>(cancellationToken: cancellationToken);
            return result?.Choices.FirstOrDefault()?.Message.Content?.Trim();
        }
        catch (Exception ngoaiLe)
        {
            _ghiNhatKy.LogError(ngoaiLe, "Không thể gọi DeepSeek để phân tích dự báo tồn kho.");
            return null;
        }
    }

    private static decimal? ChuanHoaGia(decimal? gia) =>
        gia is >= 0 and <= 100_000_000 ? decimal.Round(gia.Value, 0) : null;

    private sealed record DeepSeekRequest(
        [property: JsonPropertyName("model")] string Model,
        [property: JsonPropertyName("messages")] IReadOnlyList<DeepSeekMessage> Messages,
        [property: JsonPropertyName("stream")] bool Stream,
        [property: JsonPropertyName("max_tokens")] int MaxTokens,
        [property: JsonPropertyName("thinking")] DeepSeekThinking Thinking);
    private sealed record DeepSeekThinking([property: JsonPropertyName("type")] string Type);
    private sealed record DeepSeekMessage(
        [property: JsonPropertyName("role")] string Role,
        [property: JsonPropertyName("content")] string Content);
    private sealed class DeepSeekResponse
    {
        [JsonPropertyName("choices")] public List<DeepSeekChoice> Choices { get; set; } = [];
    }
    private sealed class DeepSeekChoice
    {
        [JsonPropertyName("message")] public DeepSeekMessage Message { get; set; } = new("assistant", string.Empty);
    }
}
