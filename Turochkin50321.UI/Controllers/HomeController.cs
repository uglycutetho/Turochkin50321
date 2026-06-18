using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Turochkin50321.UI.Models;

namespace Turochkin50321.UI.Controllers
{
    public class HomeController : Controller
    {

        public IActionResult Index()
        {
            ViewData["TitleText"] = "Лабораторная работа №2";

            var data = new List<ListDemo>
            {
                new ListDemo { Id = 1, Name = "1" },
                new ListDemo { Id = 2, Name = "2" },
                new ListDemo { Id = 3, Name = "3" }
            };

            var model = new IndexViewModel
            {
                Items = new SelectList(data, "Id", "Name")
            };

            return View(model);
        }
    }
}
