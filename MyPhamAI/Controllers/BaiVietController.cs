using Microsoft.AspNetCore.Mvc;using MyPhamAI.Interfaces;
namespace MyPhamAI.Controllers;
[Route("bai-viet")]public class BaiVietController:Controller{private readonly IBaiVietService _d;public BaiVietController(IBaiVietService d)=>_d=d;[HttpGet("")]public async Task<IActionResult> Index()=>View(await _d.LayCongKhaiAsync());[HttpGet("{duongDan}")]public async Task<IActionResult> ChiTiet(string duongDan){var x=await _d.LayCongKhaiTheoDuongDanAsync(duongDan);return x is null?NotFound():View(x);}}
