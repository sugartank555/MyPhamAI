using System.ComponentModel.DataAnnotations;using Microsoft.AspNetCore.Http;
namespace MyPhamAI.ViewModels;
public class BaiVietChinhSuaViewModel{public int Id{get;set;}[Required,MaxLength(255)]public string TieuDe{get;set;}=string.Empty;[Required]public string NoiDung{get;set;}=string.Empty;public bool HienThi{get;set;}=true;public IFormFile? TepAnh{get;set;}public string? AnhDaiDienHienTai{get;set;}}
