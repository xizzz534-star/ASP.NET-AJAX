using Vitrina.Models;

namespace Vitrina.Services;

// Учебное «хранилище» товаров в памяти
public static class ProductRepository
{
    public static readonly List<Product> All = new()
    {
        new() { Id = 1, Name = "Ноутбук ProBook 15", Tag = "Электроника", Image = "laptop.svg",
                Description = "15.6\" IPS, 16 ГБ ОЗУ, SSD 512 ГБ.", Price = 74990, OldPrice = 89990, Stock = 5, IsHit = true },
        new() { Id = 2, Name = "Беспроводные наушники", Tag = "Электроника", Image = "headphones.svg",
                Description = "Bluetooth 5.3, шумоподавление, 30 ч работы.", Price = 4990, OldPrice = 9990, Stock = 12 },
        new() { Id = 3, Name = "Смарт-часы Fit", Tag = "Электроника", Image = "watch.svg",
                Description = "Пульс, сон, GPS, влагозащита.", Price = 8990, Stock = 0 },
        new() { Id = 4, Name = "Худи оверсайз", Tag = "Одежда", Image = "hoodie.svg",
                Description = "Плотный хлопок, свободный крой.", Price = 3490, OldPrice = 5490, Stock = 20, IsHit = true },
        new() { Id = 5, Name = "Джинсы классические", Tag = "Одежда", Image = "jeans.svg",
                Description = "Прямой крой, средняя посадка.", Price = 4290, Stock = 8 },
        new() { Id = 6, Name = "Кроссовки Run", Tag = "Одежда", Image = "sneakers.svg",
                Description = "Лёгкие кроссовки для бега и города.", Price = 5990, OldPrice = 11990, Stock = 3 },
        new() { Id = 7, Name = "Книга «Чистый код»", Tag = "Книги", Image = "book1.svg",
                Description = "Создание, анализ и рефакторинг кода.", Price = 1290, Stock = 15, IsHit = true },
        new() { Id = 8, Name = "Книга «Приёмы ООП»", Tag = "Книги", Image = "book2.svg",
                Description = "Паттерны проектирования от «банды четырёх».", Price = 1590, OldPrice = 1990, Stock = 7 },
        new() { Id = 9, Name = "Тетрадь-планер", Tag = "Книги", Image = "planner.svg",
                Description = "Недельный планер на 96 листов.", Price = 590, Stock = 0 },
    };

    public static Product? Get(int id) => All.FirstOrDefault(p => p.Id == id);

    public static void Add(Product product)
    {
        product.Id = All.Count == 0 ? 1 : All.Max(p => p.Id) + 1;
        All.Add(product);
    }

    public static bool Update(Product product)
    {
        var existing = Get(product.Id);
        if (existing == null) return false;
        existing.Name = product.Name;
        existing.Description = product.Description;
        existing.Tag = product.Tag;
        existing.Image = product.Image;
        existing.Price = product.Price;
        existing.OldPrice = product.OldPrice;
        existing.Stock = product.Stock;
        existing.IsHit = product.IsHit;
        return true;
    }

    public static bool Delete(int id)
    {
        var existing = Get(id);
        return existing != null && All.Remove(existing);
    }
}
