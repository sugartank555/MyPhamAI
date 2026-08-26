using System.Security.Claims;using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;using MyPhamAI.Interfaces;
namespace MyPhamAI.Controllers;
[Authorize][Route("don-hang-cua-toi")]public class DonHangCuaToiController:Controller{private readonly IDonHangCuaToiService _dichVu;public DonHangCuaToiController(IDonHangCuaToiService dichVu)=>_dichVu=dichVu;public async Task<IActionResult> Index()=>View(await _dichVu.LayAsync(int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)));}
