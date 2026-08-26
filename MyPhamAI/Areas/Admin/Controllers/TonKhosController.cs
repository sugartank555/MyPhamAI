using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;using MyPhamAI.Interfaces;
namespace MyPhamAI.Areas.Admin.Controllers;
[Area("Admin")][Authorize(Roles="QuanTriVien")]
public class TonKhosController:Controller
{
    private readonly ITonKhoQuanTriService _dichVu;public TonKhosController(ITonKhoQuanTriService dichVu)=>_dichVu=dichVu;
    public async Task<IActionResult> Index(string? tuKhoa){ViewData["TuKhoa"]=tuKhoa;return View(await _dichVu.LayDanhSachAsync(tuKhoa));}
}
