using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication5.Models;

namespace WebApplication5.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient _http;

        public HomeController(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("api");
        }

        public async Task<IActionResult> Index()
        {
            var stocks = await _http.GetFromJsonAsync<IEnumerable<StockViewModel>>("/api/stocks");
            var value = await _http.GetFromJsonAsync<PortfolioValueViewModel>("/api/portfolio/value");
            ViewBag.TotalValue = value?.TotalValue ?? 0;
            return View(stocks);
        }

        [HttpPost]
        public async Task<IActionResult> AddStock(StockViewModel stock)
        {
            await _http.PostAsJsonAsync("/api/stocks", stock);
            return RedirectToAction("Index");
        }
    }
}
