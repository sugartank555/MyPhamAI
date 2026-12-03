using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;
namespace MyPhamAI.Areas.Staff.Controllers;
[Area("Staff"),Authorize(Roles="NhanVien,QuanTriVien")]public class TrangChuController:Controller{public IActionResult Index()=>View();}
