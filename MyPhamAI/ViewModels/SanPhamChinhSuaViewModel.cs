using System.ComponentModel.DataAnnotations;

namespace MyPhamAI.ViewModels;

public class SanPhamChinhSuaViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã sản phẩm.")]
    [MaxLength(50)]
    [Display(Name = "Mã sản phẩm")]
    public string MaSanPham { get; set; } = string.Empty;

    [MaxLength(100)]
    [Display(Name = "Mã vạch")]
    public string? MaVach { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm.")]
    [MaxLength(255)]
    [Display(Name = "Tên sản phẩm")]
    public string TenSanPham { get; set; } = string.Empty;

    [MaxLength(300)]
    [Display(Name = "Đường dẫn")]
    public string? DuongDan { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn danh mục.")]
    [Display(Name = "Danh mục")]
    public int DanhMucId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn thương hiệu.")]
    [Display(Name = "Thương hiệu")]
    public int ThuongHieuId { get; set; }

    [MaxLength(500)]
    [Display(Name = "Mô tả ngắn")]
    public string? MoTaNgan { get; set; }

    [Display(Name = "Mô tả chi tiết")]
    public string? MoTaChiTiet { get; set; }

    [Display(Name = "Thành phần")]
    public string? ThanhPhan { get; set; }

    [Display(Name = "Hướng dẫn sử dụng")]
    public string? HuongDanSuDung { get; set; }

    [MaxLength(150)]
    [Display(Name = "Xuất xứ")]
    public string? XuatXu { get; set; }

    [MaxLength(100)]
    [Display(Name = "Dung tích")]
    public string? DungTich { get; set; }

    [MaxLength(50)]
    [Display(Name = "Đơn vị")]
    public string? DonVi { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Giá bán không hợp lệ.")]
    [Display(Name = "Giá bán")]
    public decimal GiaBan { get; set; }

    [Display(Name = "Giá khuyến mãi")]
    public decimal? GiaKhuyenMai { get; set; }

    [Display(Name = "Giá nhập tham khảo")]
    public decimal? GiaNhapThamKhao { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Mức tồn tối thiểu không hợp lệ.")]
    [Display(Name = "Mức tồn tối thiểu")]
    public int MucTonToiThieu { get; set; }

    [Required]
    [Display(Name = "Trạng thái")]
    public string TrangThai { get; set; } = "DangBan";

    [Display(Name = "Sản phẩm nổi bật")]
    public bool NoiBat { get; set; }

    [Display(Name = "Sản phẩm mới")]
    public bool SanPhamMoi { get; set; }

    public List<int> LoaiDaIds { get; set; } = [];

    public List<int> CongDungIds { get; set; } = [];

    public List<int> ThanhPhanIds { get; set; } = [];
}
