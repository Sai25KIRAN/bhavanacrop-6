namespace WebApplication5.Models
{
    public class StockViewModel
    {
        public string Symbol { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }

    public class PortfolioValueViewModel
    {
        public decimal TotalValue { get; set; }
    }
}
