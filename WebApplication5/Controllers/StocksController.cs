using Microsoft.AspNetCore.Mvc;
using WebApplication5.Data;
using WebApplication5.Models;

namespace WebApplication5.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StocksController : ControllerBase
    {
        private readonly StockRepository _repo;

        public StocksController(StockRepository repo) => _repo = repo;

        [HttpPost]
        public IActionResult Add([FromBody] Stock stock)
        {
            _repo.Add(stock);
            return Ok(stock);
        }

        [HttpPut("{symbol}")]
        public IActionResult Update(string symbol, [FromBody] int quantity)
        {
            _repo.UpdateQuantity(symbol, quantity);
            return Ok();
        }

        [HttpGet]
        public IActionResult List()
        {
            var result = _repo.GetAll()
                .Select(s => new
                {
                    s.Symbol,
                    s.Quantity,
                    AverageBuyPrice = s.Price, // simple since we overwrite Price
                    TotalInvested = s.TotalInvested
                });
            return Ok(result);
        }

        [HttpGet("/api/portfolio/value")]
        public IActionResult PortfolioValue()
        {
            return Ok(new { TotalValue = _repo.GetPortfolioValue() });
        }

    }
}
