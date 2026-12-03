using System.ComponentModel.DataAnnotations;
namespace MyPhamAI.ViewModels;
public class DoiMatKhauViewModel{[Required,DataType(DataType.Password)]public string MatKhauHienTai{get;set;}=string.Empty;[Required,MinLength(6),DataType(DataType.Password)]public string MatKhauMoi{get;set;}=string.Empty;[Required,Compare(nameof(MatKhauMoi),ErrorMessage="Xác nhận mật khẩu mới chưa khớp."),DataType(DataType.Password)]public string XacNhanMatKhauMoi{get;set;}=string.Empty;}
