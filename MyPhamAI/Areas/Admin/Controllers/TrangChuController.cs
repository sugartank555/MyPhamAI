using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MyPhamAI.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "QuanTriVien")]
public class TrangChuController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
