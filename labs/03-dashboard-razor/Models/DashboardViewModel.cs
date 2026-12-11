namespace DashboardAdmin.Models
{
    // Модель сводки по одному тренду — используется ViewComponent'ом TrendSummary
    public class TrendSummaryItem
    {
        public Trend Trend { get; set; }
        public int Count { get; set; }
        public decimal TotalValue { get; set; }
    }
}
