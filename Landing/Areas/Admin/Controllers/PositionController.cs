using Microsoft.AspNetCore.Mvc;

namespace Landing.Areas.Admin.Controllers
{
    public class PositionController:Controller
    { public IActionResult Index()
        {
            return View();
        }
    }
}
