using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;

namespace Landing.Areas.Admin.Controllers
{
    public class EmployeeController:Controller
    { public IActionResult Index()
        {
            return View();
        }
    }
}
