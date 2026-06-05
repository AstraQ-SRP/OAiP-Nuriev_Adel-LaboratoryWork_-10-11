namespace VoidAurora.ViewModels;

public class ProductFilter
{
    public int? ProductTypeId { get; set; }
    public int? MaterialColorId { get; set; }
    public int? BrandId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string SortMode { get; set; } = "Без сортировки";
}
