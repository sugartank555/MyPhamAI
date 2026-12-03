using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;using Microsoft.EntityFrameworkCore;using MyPhamAI.Data;
namespace MyPhamAI.Areas.Admin.Controllers;
[Area("Admin"),Authorize(Roles="QuanTriVien")]public class NhatKyHoatDongsController:Controller{private readonly ApplicationDbContext _d;public NhatKyHoatDongsController(ApplicationDbContext d)=>_d=d;public async Task<IActionResult> Index()=>View(await _d.NhatKyHoatDongs.Include(x=>x.NguoiDung).OrderByDescending(x=>x.NgayTao).Take(500).AsNoTracking().ToListAsync());}
