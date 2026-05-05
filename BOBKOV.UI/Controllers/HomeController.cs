using BOBKOV.UI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BOBKOV.UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Ћабораторна€ работа є2";

            var items = new List<ListDemo>
            {
                new ListDemo { Id = 0, Name = "Ёлемент 0 списка" },
                new ListDemo { Id = 1, Name = "Ёлемент 1 списка" },
                new ListDemo { Id = 2, Name = "Ёлемент 2 списка" },
                new ListDemo { Id = 3, Name = "Ёлемент 3 списка" },
                new ListDemo { Id = 4, Name = "Ёлемент 4 списка" }
            };

            ViewBag.ListItems = items;

            var selectList = new SelectList(items, "Id", "Name");
            ViewBag.SelectList = selectList;

            return View();
        }
    }
}