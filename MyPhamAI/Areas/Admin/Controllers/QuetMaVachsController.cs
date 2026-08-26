using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;using MyPhamAI.Interfaces;
namespace MyPhamAI.Areas.Admin.Controllers;
[Area("Admin")][Authorize(Roles="NhanVien,QuanTriVien")]
public class QuetMaVachsController:Controller
{
    private readonly IQuetMaVachService _dichVu;public QuetMaVachsController(IQuetMaVachService dichVu)=>_dichVu=dichVu;
    public IActionResult Index()=>View();
    [HttpGet]public async Task<IActionResult> TimSanPham(string maVach){if(string.IsNullOrWhiteSpace(maVach))return BadRequest(new{loi="Vui lòng nhập mã vạch."});var ketQua=await _dichVu.TimSanPhamAsync(maVach);return ketQua is null?NotFound(new{loi="Không tìm thấy sản phẩm có mã vạch này."}):Ok(ketQua);}
}
