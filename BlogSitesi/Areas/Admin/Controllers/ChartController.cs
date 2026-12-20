using BlogSitesi.Areas.Admin.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogSitesi.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ChartController : Controller
    {
        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult CategoryChart()
        {
            // Örnek veriler
            var list = new List<CategoryClass>
            {
                new CategoryClass { categoryname = "Teknoloji", categorycount = 10 },
                new CategoryClass { categoryname = "Yazılım", categorycount = 14 },
                new CategoryClass { categoryname = "Spor", categorycount = 5 },
                new CategoryClass { categoryname = "Sinema", categorycount = 2 }
            };

            return Json(new { jsonlist = list });
        }
    }
}
