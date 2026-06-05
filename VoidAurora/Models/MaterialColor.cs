namespace VoidAurora.Models;

public class MaterialColor
{
    public int Id { get; set; }
    public string ColorName { get; set; } = string.Empty;
    public string ColorCode { get; set; } = string.Empty;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
