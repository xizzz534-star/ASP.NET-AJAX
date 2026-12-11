using DashboardAdmin.Services;
using Microsoft.AspNetCore.Mvc;

namespace DashboardAdmin.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IDashboardRepository _repository;

        public DashboardController(IDashboardRepository repository)
        {
            _repository = repository;
        }

        // Задание 3 + 6
        public IActionResult Index()
        {
            var cards = _repository.GetAllCards();

            ViewData["Title"] = "Дашборд";
            ViewData["ReportPeriod"] = "Сентябрь 2026";
            ViewBag.Currency = "RUB";

            return View(cards);
        }

        // Доп. задание (средний уровень) — печатная версия без layout навигации/подвала
        public IActionResult Print()
        {
            var cards = _repository.GetAllCards();

            ViewData["Title"] = "Дашборд — печать";
            ViewData["Mode"] = "Print";
            ViewData["ReportPeriod"] = "Сентябрь 2026";
            ViewBag.Currency = "RUB";

            return View("Index", cards);
        }
    }
}
