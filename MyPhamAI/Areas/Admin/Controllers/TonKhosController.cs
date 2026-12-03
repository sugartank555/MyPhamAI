using System.Text;using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;using MyPhamAI.Interfaces;
namespace MyPhamAI.Areas.Admin.Controllers;
[Area("Admin")][Authorize(Roles="QuanTriVien,NhanVien")]
public class TonKhosController:Controller
{
    private readonly ITonKhoQuanTriService _dichVu;public TonKhosController(ITonKhoQuanTriService dichVu)=>_dichVu=dichVu;
    public async Task<IActionResult> Index(string? tuKhoa){ViewData["TuKhoa"]=tuKhoa;return View(await _dichVu.LayDanhSachAsync(tuKhoa));}
    [HttpGet]public async Task<IActionResult> TaiCsv(string? tuKhoa){var ds=await _dichVu.LayDanhSachAsync(tuKhoa);var sb=new StringBuilder();sb.AppendLine("Mã sản phẩm,Tên sản phẩm,Số lô,Kho,Số lượng,Tồn tối thiểu,Hạn sử dụng,Trạng thái");foreach(var x in ds)sb.AppendLine($"{Csv(x.MaSanPham)},{Csv(x.TenSanPham)},{Csv(x.SoLo)},{Csv(x.TenKho)},{x.SoLuong},{x.MucTonToiThieu},{x.HanSuDung:yyyy-MM-dd},{Csv(x.TrangThai)}");return File(new UTF8Encoding(true).GetBytes(sb.ToString()),"text/csv; charset=utf-8",$"ton-kho-{DateTime.Now:yyyyMMdd}.csv");}private static string Csv(string? x)=>$"\"{(x??string.Empty).Replace("\"","\"\"")}\"";
}
