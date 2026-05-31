using Landing.DAL;
using Microsoft.AspNetCore.Mvc;
using Landing.Areas.Admin.ViewModels.Position;
namespace Landing.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class EmployeeController:Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public EmployeeController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }
        public async Task <IActionResult> Index()
        {
            return View();
        }
    }
}
