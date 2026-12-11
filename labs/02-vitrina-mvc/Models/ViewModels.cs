namespace Vitrina.Models;

public class CatalogViewModel
{
    public List<Product> Products { get; set; } = new();
    public List<string> Tags { get; set; } = new();
    public string? CurrentTag { get; set; }
}

public class CartLine
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Image { get; set; } = "placeholder.svg";
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public decimal Total => Price * Quantity;
}

public class CartViewModel
{
    public List<CartLine> Items { get; set; } = new();
    public decimal TotalAmount => Items.Sum(i => i.Total);
}

public record AlertModel(string Type, string Text, bool AutoHide = false);
