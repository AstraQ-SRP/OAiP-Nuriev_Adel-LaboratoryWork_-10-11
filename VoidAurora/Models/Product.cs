namespace VoidAurora.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string LongDescription { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    public bool IsAvailable { get; set; }
    public DateTime CreatedAt { get; set; }

    public int ProductTypeId { get; set; }
    public int? MaterialColorId { get; set; }
    public int? BrandId { get; set; }

    public ProductType? ProductType { get; set; }
    public MaterialColor? MaterialColor { get; set; }
    public Brand? Brand { get; set; }
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    public ICollection<FavoriteItem> FavoriteItems { get; set; } = new List<FavoriteItem>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
