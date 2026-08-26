using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace MyPhamAI.ViewModels;

public class HinhAnhSanPhamTaiLenViewModel
{
    public int SanPhamId { get; set; }

    [Display(Name = "Các tệp ảnh")]
    public List<IFormFile> TepAnhs { get; set; } = [];
}
