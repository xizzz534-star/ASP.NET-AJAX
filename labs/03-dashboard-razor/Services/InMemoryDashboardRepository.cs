using DashboardAdmin.Models;

namespace DashboardAdmin.Services
{
    // Задание 1.3 — статическое хранилище из 6 карточек, разные тренды/единицы/значения
    public class InMemoryDashboardRepository : IDashboardRepository
    {
        private static readonly List<DashboardCard> _cards = new()
        {
            new DashboardCard
            {
                Id = 1,
                Title = "Выручка",
                Value = 1_250_000m,
                Trend = Trend.Up,
                Unit = "руб.",
                Description = "Суммарная выручка за текущий месяц"
            },
            new DashboardCard
            {
                Id = 2,
                Title = "Новые клиенты",
                Value = 87,
                Trend = Trend.Up,
                Unit = "шт.",
                Description = "Количество новых клиентов за месяц"
            },
            new DashboardCard
            {
                Id = 3,
                Title = "Отток клиентов",
                Value = -12,
                Trend = Trend.Down,
                Unit = "шт.",
                Description = "Количество ушедших клиентов (отрицательная динамика)"
            },
            new DashboardCard
            {
                Id = 4,
                Title = "Конверсия",
                Value = 3.4m,
                Trend = Trend.Stable,
                Unit = "%",
                Description = "Конверсия посетителей сайта в заказы"
            },
            new DashboardCard
            {
                Id = 5,
                Title = "Средний чек",
                Value = 4_560m,
                Trend = Trend.Down,
                Unit = "руб.",
                Description = "Средняя сумма заказа за месяц"
            },
            new DashboardCard
            {
                Id = 6,
                Title = "Складские остатки",
                Value = 15_800,
                Trend = Trend.Stable,
                Unit = "шт.",
                Description = "Остаток товаров на складе"
            }
        };

        public IEnumerable<DashboardCard> GetAllCards() => _cards;

        public DashboardCard? GetById(int id) =>
            _cards.FirstOrDefault(c => c.Id == id);

        public IEnumerable<DashboardCard> GetLatest(int count) =>
            _cards.OrderByDescending(c => c.Id).Take(count);
    }
}
