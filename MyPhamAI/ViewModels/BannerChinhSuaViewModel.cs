using System.ComponentModel.DataAnnotations;using Microsoft.AspNetCore.Http;
namespace MyPhamAI.ViewModels;
public class BannerChinhSuaViewModel{public int Id{get;set;}[Required,MaxLength(255)]public string TieuDe{get;set;}=string.Empty;[Url,MaxLength(500)]public string? DuongDanLienKet{get;set;}public int ThuTu{get;set;}public bool HienThi{get;set;}=true;public DateTime? NgayBatDau{get;set;}public DateTime? NgayKetThuc{get;set;}public IFormFile? TepAnh{get;set;}public string? HinhAnhHienTai{get;set;}}
