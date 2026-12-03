using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;using MyPhamAI.Interfaces;
namespace MyPhamAI.Areas.Admin.Controllers;
[Area("Admin"),Authorize(Roles="QuanTriVien")]public class DanhGiasController:Controller{private readonly IDanhGiaQuanTriService _d;public DanhGiasController(IDanhGiaQuanTriService d)=>_d=d;public async Task<IActionResult> Index()=>View(await _d.LayAsync());[HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult> DoiTrangThai(int id){TempData["Loi"]=await _d.DoiTrangThaiAsync(id);return RedirectToAction(nameof(Index));}}
