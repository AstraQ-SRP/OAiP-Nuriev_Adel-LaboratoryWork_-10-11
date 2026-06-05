using Microsoft.EntityFrameworkCore;
using VoidAurora.Data;
using VoidAurora.Models;
using VoidAurora.ViewModels;

namespace VoidAurora.Services;

public static class ShopService
{
    public static List<Product> GetProducts(ProductFilter filter)
    {
        using var context = new ApplicationDbContext();
        var query = context.Products
            .Include(p => p.ProductType)
            .Include(p => p.MaterialColor)
            .Include(p => p.Brand)
            .Where(p => p.IsAvailable)
            .AsQueryable();

        if (filter.ProductTypeId.HasValue)
        {
            query = query.Where(p => p.ProductTypeId == filter.ProductTypeId.Value);
        }

        if (filter.MaterialColorId.HasValue)
        {
            query = query.Where(p => p.MaterialColorId == filter.MaterialColorId.Value);
        }

        if (filter.BrandId.HasValue)
        {
            query = query.Where(p => p.BrandId == filter.BrandId.Value);
        }

        if (filter.MinPrice.HasValue)
        {
            query = query.Where(p => p.Price >= filter.MinPrice.Value);
        }

        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= filter.MaxPrice.Value);
        }

        query = filter.SortMode switch
        {
            "По возрастанию цены" => query.OrderBy(p => p.Price),
            "По убыванию цены" => query.OrderByDescending(p => p.Price),
            _ => query.OrderBy(p => p.Id)
        };

        return query.ToList();
    }

    public static Product GetProductById(int productId)
    {
        using var context = new ApplicationDbContext();
        return context.Products
            .Include(p => p.ProductType)
            .Include(p => p.MaterialColor)
            .Include(p => p.Brand)
            .First(p => p.Id == productId);
    }

    public static List<ProductType> GetProductTypes()
    {
        using var context = new ApplicationDbContext();
        return context.ProductTypes.OrderBy(t => t.Id).ToList();
    }

    public static List<MaterialColor> GetMaterialColors()
    {
        using var context = new ApplicationDbContext();
        return context.MaterialColors.OrderBy(c => c.Id).ToList();
    }

    public static List<Brand> GetBrands()
    {
        using var context = new ApplicationDbContext();
        return context.Brands.OrderBy(b => b.Id).ToList();
    }

    public static void AddToFavorites(int userId, int productId)
    {
        using var context = new ApplicationDbContext();
        var exists = context.FavoriteItems.Any(f => f.UserId == userId && f.ProductId == productId);
        if (exists)
        {
            return;
        }

        context.FavoriteItems.Add(new FavoriteItem
        {
            UserId = userId,
            ProductId = productId,
            AddedAt = DateTime.Now
        });
        context.SaveChanges();
    }

    public static void RemoveFromFavorites(int favoriteItemId)
    {
        using var context = new ApplicationDbContext();
        var item = context.FavoriteItems.FirstOrDefault(f => f.Id == favoriteItemId);
        if (item is null)
        {
            return;
        }

        context.FavoriteItems.Remove(item);
        context.SaveChanges();
    }

    public static void AddToCart(int userId, int productId)
    {
        using var context = new ApplicationDbContext();
        var cartItem = context.CartItems.FirstOrDefault(c => c.UserId == userId && c.ProductId == productId);
        if (cartItem is null)
        {
            context.CartItems.Add(new CartItem
            {
                UserId = userId,
                ProductId = productId,
                Quantity = 1,
                AddedAt = DateTime.Now
            });
        }
        else
        {
            cartItem.Quantity += 1;
        }

        context.SaveChanges();
    }

    public static List<FavoriteDisplayItem> GetFavoriteItems(int userId)
    {
        using var context = new ApplicationDbContext();
        return context.FavoriteItems
            .Include(f => f.Product)
                .ThenInclude(p => p!.ProductType)
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.AddedAt)
            .Select(f => new FavoriteDisplayItem
            {
                FavoriteItemId = f.Id,
                ProductId = f.ProductId,
                ProductName = f.Product!.Name,
                ProductType = f.Product.ProductType!.Name,
                Price = f.Product.Price,
                ImageUrl = f.Product.ImageUrl
            })
            .ToList();
    }

    public static List<CartDisplayItem> GetCartItems(int userId)
    {
        using var context = new ApplicationDbContext();
        return context.CartItems
            .Include(c => c.Product)
                .ThenInclude(p => p!.ProductType)
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.AddedAt)
            .Select(c => new CartDisplayItem
            {
                CartItemId = c.Id,
                ProductId = c.ProductId,
                ProductName = c.Product!.Name,
                ProductType = c.Product.ProductType!.Name,
                UnitPrice = c.Product.Price,
                Quantity = c.Quantity,
                ImageUrl = c.Product.ImageUrl
            })
            .ToList();
    }

    public static void IncreaseCartQuantity(int cartItemId)
    {
        using var context = new ApplicationDbContext();
        var item = context.CartItems.First(c => c.Id == cartItemId);
        item.Quantity += 1;
        context.SaveChanges();
    }

    public static void DecreaseCartQuantity(int cartItemId)
    {
        using var context = new ApplicationDbContext();
        var item = context.CartItems.First(c => c.Id == cartItemId);
        item.Quantity -= 1;
        if (item.Quantity <= 0)
        {
            context.CartItems.Remove(item);
        }

        context.SaveChanges();
    }

    public static void RemoveCartItem(int cartItemId)
    {
        using var context = new ApplicationDbContext();
        var item = context.CartItems.FirstOrDefault(c => c.Id == cartItemId);
        if (item is null)
        {
            return;
        }

        context.CartItems.Remove(item);
        context.SaveChanges();
    }

    public static (int favorites, int cart) GetHeaderCounts(int userId)
    {
        using var context = new ApplicationDbContext();
        var favorites = context.FavoriteItems.Count(f => f.UserId == userId);
        var cart = context.CartItems.Where(c => c.UserId == userId).Sum(c => (int?)c.Quantity) ?? 0;
        return (favorites, cart);
    }

    public static Order CreateOrderFromCart(int userId, string shippingAddress, string paymentMethod)
    {
        using var context = new ApplicationDbContext();
        var cartItems = context.CartItems
            .Include(c => c.Product)
            .Where(c => c.UserId == userId)
            .ToList();

        if (!cartItems.Any())
        {
            throw new InvalidOperationException("Корзина пуста.");
        }

        if (string.IsNullOrWhiteSpace(shippingAddress))
        {
            throw new InvalidOperationException("Укажите адрес доставки.");
        }

        var order = new Order
        {
            UserId = userId,
            OrderDate = DateTime.Now,
            ShippingAddress = shippingAddress.Trim(),
            PaymentMethod = paymentMethod,
            Status = "Ожидает оплаты",
            TotalAmount = cartItems.Sum(c => c.Product!.Price * c.Quantity),
            OrderItems = cartItems.Select(c => new OrderItem
            {
                ProductId = c.ProductId,
                Quantity = c.Quantity,
                UnitPrice = c.Product!.Price
            }).ToList()
        };

        context.Orders.Add(order);
        context.CartItems.RemoveRange(cartItems);
        context.SaveChanges();
        return order;
    }

    public static List<Product> GetAllProductsForAdmin()
    {
        using var context = new ApplicationDbContext();
        return context.Products
            .Include(p => p.ProductType)
            .Include(p => p.MaterialColor)
            .Include(p => p.Brand)
            .OrderBy(p => p.Id)
            .ToList();
    }

    public static void SaveProduct(Product product)
    {
        using var context = new ApplicationDbContext();

        if (product.ProductTypeId == 5)
        {
            product.MaterialColorId = null;
        }
        else
        {
            product.BrandId = null;
        }

        if (product.Id == 0)
        {
            product.CreatedAt = DateTime.Now;
            context.Products.Add(product);
        }
        else
        {
            var existing = context.Products.First(p => p.Id == product.Id);
            existing.Name = product.Name;
            existing.ShortDescription = product.ShortDescription;
            existing.LongDescription = product.LongDescription;
            existing.Price = product.Price;
            existing.ImageUrl = product.ImageUrl;
            existing.StockQuantity = product.StockQuantity;
            existing.IsAvailable = product.IsAvailable;
            existing.ProductTypeId = product.ProductTypeId;
            existing.MaterialColorId = product.MaterialColorId;
            existing.BrandId = product.BrandId;
        }

        context.SaveChanges();
    }

    public static void DeleteProduct(int productId)
    {
        using var context = new ApplicationDbContext();
        var product = context.Products.FirstOrDefault(p => p.Id == productId)
                      ?? throw new InvalidOperationException("Товар не найден.");

        var hasOrders = context.OrderItems.Any(o => o.ProductId == productId);
        if (hasOrders)
        {
            throw new InvalidOperationException("Товар уже участвует в заказах, поэтому его лучше не трогать. Мир и так нестабилен.");
        }

        context.Products.Remove(product);
        context.SaveChanges();
    }

    public static List<User> GetUsersForAdmin()
    {
        using var context = new ApplicationDbContext();
        return context.Users.Include(u => u.Role).OrderBy(u => u.Id).ToList();
    }

    public static void UpdateUserRole(int userId, int roleId)
    {
        using var context = new ApplicationDbContext();
        var user = context.Users.First(u => u.Id == userId);
        user.RoleId = roleId;
        context.SaveChanges();
    }

    public static void DeleteUser(int userId)
    {
        using var context = new ApplicationDbContext();
        var user = context.Users.FirstOrDefault(u => u.Id == userId)
                   ?? throw new InvalidOperationException("Пользователь не найден.");

        if (user.Email == "admin@voidaurora.local")
        {
            throw new InvalidOperationException("Стандартного администратора удалять нельзя.");
        }

        var hasOrders = context.Orders.Any(o => o.UserId == userId);
        if (hasOrders)
        {
            throw new InvalidOperationException("У пользователя есть заказы. Удаление заблокировано.");
        }

        var favoriteItems = context.FavoriteItems.Where(f => f.UserId == userId);
        var cartItems = context.CartItems.Where(c => c.UserId == userId);
        context.FavoriteItems.RemoveRange(favoriteItems);
        context.CartItems.RemoveRange(cartItems);
        context.Users.Remove(user);
        context.SaveChanges();
    }
}
