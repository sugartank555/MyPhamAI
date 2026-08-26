using Microsoft.AspNetCore.Mvc;using MyPhamAI.Interfaces;
namespace MyPhamAI.Controllers;
[Route("san-pham")]
public class SanPhamController:Controller
{
    private readonly ISanPhamCongKhaiService _dichVu;public SanPhamController(ISanPhamCongKhaiService dichVu)=>_dichVu=dichVu;
    [HttpGet("")]public async Task<IActionResult> Index(string? tuKhoa,int? danhMucId,int? thuongHieuId)=>View(await _dichVu.LayDanhSachAsync(tuKhoa,danhMucId,thuongHieuId));
    [HttpGet("{duongDan}")]public async Task<IActionResult> ChiTiet(string duongDan){var sp=await _dichVu.LayChiTietAsync(duongDan);return sp is null?NotFound():View(sp);}
}
