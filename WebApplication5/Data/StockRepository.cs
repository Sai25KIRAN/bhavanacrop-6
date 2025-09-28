using WebApplication5.Models;

namespace WebApplication5.Data
{
    public class StockRepository
    {
        private readonly List<Stock> _stocks = new();

        public IEnumerable<Stock> GetAll() => _stocks;

        public Stock? Get(string symbol) =>
            _stocks.FirstOrDefault(s => s.Symbol.Equals(symbol, StringComparison.OrdinalIgnoreCase));

        public void Add(Stock stock) => _stocks.Add(stock);

        public void UpdateQuantity(string symbol, int newQty)
        {
            var s = Get(symbol);
            if (s != null)
                s.Quantity = newQty;
        }

        public decimal GetMockMarketPrice(string symbol) => symbol switch
        {
            "AAPL" => 180,
            "MSFT" => 320,
            "GOOG" => 2700,
            _ => 100
        };

        public decimal GetPortfolioValue() =>
            _stocks.Sum(s => s.Quantity * GetMockMarketPrice(s.Symbol));
    }
}
