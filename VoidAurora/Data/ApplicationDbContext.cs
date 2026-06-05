using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VoidAurora.Models;
using System.Configuration;

namespace VoidAurora.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }
        public DbSet<MaterialColor> MaterialColors { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<FavoriteItem> FavoriteItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        public ApplicationDbContext() { }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString;

                if (string.IsNullOrEmpty(connectionString))
                {
                    connectionString = "Server=(localdb)\\mssqllocaldb;Database=VoidAuroraDB;Trusted_Connection=True;";
                }

                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("Email");

                entity.HasIndex(e => e.Email)
                    .IsUnique();

                entity.Property(e => e.PasswordHash)
                    .IsRequired()
                    .HasMaxLength(255)
                    .HasColumnName("PasswordHash");

                entity.Property(e => e.FullName)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnName("FullName");

                entity.Property(e => e.Phone)
                    .HasMaxLength(20)
                    .HasColumnName("Phone");

                entity.Property(e => e.Address)
                    .HasMaxLength(500)
                    .HasColumnName("Address");

                entity.Property(e => e.CreatedAt)
                    .IsRequired()
                    .HasDefaultValueSql("GETDATE()")
                    .HasColumnName("CreatedAt");

                entity.HasOne(e => e.Role)
                    .WithMany(r => r.Users)
                    .HasForeignKey(e => e.RoleId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("Roles");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("Name");

                entity.HasIndex(e => e.Name)
                    .IsUnique();
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Products");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnName("Name");

                entity.Property(e => e.ShortDescription)
                    .IsRequired()
                    .HasMaxLength(300)
                    .HasColumnName("ShortDescription");

                entity.Property(e => e.LongDescription)
                    .IsRequired()
                    .HasMaxLength(2000)
                    .HasColumnName("LongDescription");

                entity.Property(e => e.Price)
                    .IsRequired()
                    .HasPrecision(18, 2)
                    .HasColumnName("Price");

                entity.Property(e => e.ImageUrl)
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasColumnName("ImageUrl");

                entity.Property(e => e.StockQuantity)
                    .IsRequired()
                    .HasColumnName("StockQuantity");

                entity.Property(e => e.IsAvailable)
                    .IsRequired()
                    .HasDefaultValue(true)
                    .HasColumnName("IsAvailable");

                entity.Property(e => e.CreatedAt)
                    .IsRequired()
                    .HasDefaultValueSql("GETDATE()")
                    .HasColumnName("CreatedAt");

                entity.HasOne(e => e.ProductType)
                    .WithMany(pt => pt.Products)
                    .HasForeignKey(e => e.ProductTypeId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.MaterialColor)
                    .WithMany(mc => mc.Products)
                    .HasForeignKey(e => e.MaterialColorId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Brand)
                    .WithMany(b => b.Products)
                    .HasForeignKey(e => e.BrandId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.ToTable(t => t.HasCheckConstraint("CK_Product_Price", "Price >= 0"));
                entity.ToTable(t => t.HasCheckConstraint("CK_Product_Stock", "StockQuantity >= 0"));
            });

            modelBuilder.Entity<ProductType>(entity =>
            {
                entity.ToTable("ProductTypes");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("Name");

                entity.HasIndex(e => e.Name)
                    .IsUnique();
            });

            modelBuilder.Entity<MaterialColor>(entity =>
            {
                entity.ToTable("MaterialColors");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.ColorName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("ColorName");

                entity.Property(e => e.ColorCode)
                    .IsRequired()
                    .HasMaxLength(7)
                    .HasColumnName("ColorCode");

                entity.HasIndex(e => e.ColorName)
                    .IsUnique();
            });

            modelBuilder.Entity<Brand>(entity =>
            {
                entity.ToTable("Brands");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("Name");

                entity.Property(e => e.Country)
                    .HasMaxLength(100)
                    .HasColumnName("Country");

                entity.HasIndex(e => e.Name)
                    .IsUnique();
            });

            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.ToTable("CartItems");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Quantity)
                    .IsRequired()
                    .HasColumnName("Quantity");

                entity.Property(e => e.AddedAt)
                    .IsRequired()
                    .HasDefaultValueSql("GETDATE()")
                    .HasColumnName("AddedAt");

                entity.HasOne(e => e.User)
                    .WithMany(u => u.CartItems)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Product)
                    .WithMany(p => p.CartItems)
                    .HasForeignKey(e => e.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => new { e.UserId, e.ProductId })
                    .IsUnique();

                entity.ToTable(t => t.HasCheckConstraint("CK_CartItem_Quantity", "Quantity > 0"));
            });

            modelBuilder.Entity<FavoriteItem>(entity =>
            {
                entity.ToTable("FavoriteItems");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.AddedAt)
                    .IsRequired()
                    .HasDefaultValueSql("GETDATE()")
                    .HasColumnName("AddedAt");

                entity.HasOne(e => e.User)
                    .WithMany(u => u.FavoriteItems)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Product)
                    .WithMany(p => p.FavoriteItems)
                    .HasForeignKey(e => e.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => new { e.UserId, e.ProductId })
                    .IsUnique();
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.ToTable("Orders");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.OrderDate)
                    .IsRequired()
                    .HasDefaultValueSql("GETDATE()")
                    .HasColumnName("OrderDate");

                entity.Property(e => e.TotalAmount)
                    .IsRequired()
                    .HasPrecision(18, 2)
                    .HasColumnName("TotalAmount");

                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValue("Pending")
                    .HasColumnName("Status");

                entity.Property(e => e.ShippingAddress)
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasColumnName("ShippingAddress");

                entity.Property(e => e.PaymentMethod)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("PaymentMethod");

                entity.HasOne(e => e.User)
                    .WithMany(u => u.Orders)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.ToTable(t => t.HasCheckConstraint("CK_Order_TotalAmount", "TotalAmount >= 0"));
            });

            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.ToTable("OrderItems");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Quantity)
                    .IsRequired()
                    .HasColumnName("Quantity");

                entity.Property(e => e.UnitPrice)
                    .IsRequired()
                    .HasPrecision(18, 2)
                    .HasColumnName("UnitPrice");

                entity.HasOne(e => e.Order)
                    .WithMany(o => o.OrderItems)
                    .HasForeignKey(e => e.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Product)
                    .WithMany(p => p.OrderItems)
                    .HasForeignKey(e => e.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.ToTable(t => t.HasCheckConstraint("CK_OrderItem_Quantity", "Quantity > 0"));
                entity.ToTable(t => t.HasCheckConstraint("CK_OrderItem_UnitPrice", "UnitPrice >= 0"));
            });

            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Admin" },
                new Role { Id = 2, Name = "User" }
            );

            modelBuilder.Entity<ProductType>().HasData(
                new ProductType { Id = 1, Name = "Серьги" },
                new ProductType { Id = 2, Name = "Кольца" },
                new ProductType { Id = 3, Name = "Браслеты" },
                new ProductType { Id = 4, Name = "Колье" },
                new ProductType { Id = 5, Name = "Часы" }
            );

            modelBuilder.Entity<MaterialColor>().HasData(
                new MaterialColor { Id = 1, ColorName = "Красный", ColorCode = "#FF0000" },
                new MaterialColor { Id = 2, ColorName = "Синий", ColorCode = "#0000FF" },
                new MaterialColor { Id = 3, ColorName = "Зеленый", ColorCode = "#00FF00" },
                new MaterialColor { Id = 4, ColorName = "Черный", ColorCode = "#000000" },
                new MaterialColor { Id = 5, ColorName = "Белый", ColorCode = "#FFFFFF" }
            );

            modelBuilder.Entity<Brand>().HasData(
                new Brand { Id = 1, Name = "Casio", Country = "Japan" },
                new Brand { Id = 2, Name = "Seiko", Country = "Japan" },
                new Brand { Id = 3, Name = "Hamilton", Country = "Switzerland" },
                new Brand { Id = 4, Name = "Tissot", Country = "Switzerland" },
                new Brand { Id = 5, Name = "Audemars Piguet", Country = "Switzerland" },
                new Brand { Id = 6, Name = "Patek Philipp", Country = "Switzerland" },
                new Brand { Id = 7, Name = "Rolex", Country = "Switzerland" }
            );

            modelBuilder.Entity<Product>().HasData(new Product
            {
                Id = 1,
                Name = "Серьги из белого золота с сапфирами",
                ShortDescription = "Изысканные серьги из белого золота 585 пробы с натуральными сапфирами",
                LongDescription = "Серьги из белого золота 585 пробы с натуральными сапфирами. Изящное ювелирное изделие для женщин, выполненное в классическом, но при этом выразительном дизайне. Серьги изготовлены из высокопробного белого золота 585 пробы — сплава, обеспечивающего благородный холодный блеск, прочность и гипоаллергенность (благодаря содержанию палладия или никеля в лигатуре). Масса драгоценного металла составляет 4,31 грамма, что дарит изделию ощутимую «дорогую» тяжесть и стабильную посадку в ухе без перегрузки мочки.",
                Price = 109190m,
                ImageUrl = "/Images/EarringsImages/BlueEsSaphire.jpg",
                StockQuantity = 10,
                IsAvailable = true,
                ProductTypeId = 1,
                MaterialColorId = 2,
                BrandId = null
            });

            modelBuilder.Entity<Product>().HasData(new Product
            {
                Id = 2,
                Name = "Серьги из золота с гранатами",
                ShortDescription = "Элегантные серьги из красного золота 585 пробы с натуральными гранатами",
                LongDescription = "Серьги из красного золота 585 пробы с натуральными гранатами. Элегантное ювелирное изделие для женщин, выполненное в тёплой, благородной гамме. Серьги изготовлены из красного золота 585 пробы — сплава, в котором медь придаёт металлу характерный насыщенный розово-красный оттенок, подчёркивающий глубину вставок. Благодаря значительной массе драгоценного металла — 6,02 грамма — изделие обладает ощутимой «дорогой» весомостью, устойчивостью при носке и превосходно драпируется в ухе, не перегружая мочку, но даря чувство надёжности и статусности.",
                Price = 80590m,
                ImageUrl = "/Images/EarringsImages/RedEsPomegranate.jpg",
                StockQuantity = 10,
                IsAvailable = true,
                ProductTypeId = 1,
                MaterialColorId = 1,
                BrandId = null
            });

            modelBuilder.Entity<Product>().HasData(new Product
            {
                Id = 3,
                Name = "Серьги из золота с бриллиантами и изумрудами",
                ShortDescription = "Роскошные серьги из красного золота с чёрными бриллиантами и изумрудом",
                LongDescription = "Серьги из красного золота 585 пробы с чёрными бриллиантами и изумрудом. Роскошное, драматичное и архитектурно-выразительное ювелирное изделие для женщин, которые выбирают смелые, контрастные и статусные украшения. Серьги выполнены из красного золота 585 пробы — сплава с высоким содержанием меди, придающего металлу тёплый, глубокий розово-красный оттенок. Масса драгоценного металла составляет 5,81 грамма — это ощутимая, «взрослая» весомость, которая обеспечивает благородное прилегание серьги к мочке и подчёркивает премиальность изделия.",
                Price = 155990m,
                ImageUrl = "/Images/EarringsImages/BlackEsPantera.jpg",
                StockQuantity = 10,
                IsAvailable = true,
                ProductTypeId = 1,
                MaterialColorId = 4,
                BrandId = null
            });

            modelBuilder.Entity<Product>().HasData(new Product
            {
                Id = 4,
                Name = "Серьги из серебра с миксом камней",
                ShortDescription = "Изысканные серьги из серебра 925 пробы с натуральным жемчугом и миксом драгоценных камней",
                LongDescription = "Серьги из серебра 925 пробы с натуральным жемчугом и миксом драгоценных камней. Родиевое покрытие. Изысканное, многосоставное и визуально богатое ювелирное изделие для женщин, ценящих классическую элегантность в сочетании с декоративной щедростью. Серьги изготовлены из серебра 925 пробы — сплава, признанного мировым стандартом для ювелирного серебра благодаря оптимальному соотношению чистоты металла (92,5% чистого серебра) и механической прочности (добавка меди). Масса изделия составляет внушительные 14,04 грамма — это заметный, «люксовый» вес, который придаёт серьгам статусность, устойчивое положение в ухе и ощущение дорогой фундаментальности.",
                Price = 9510m,
                ImageUrl = "/Images/EarringsImages/WhiteEsM.jpg",
                StockQuantity = 10,
                IsAvailable = true,
                ProductTypeId = 1,
                MaterialColorId = 5,
                BrandId = null
            });

            modelBuilder.Entity<Product>().HasData(new Product
            {
                Id = 5,
                Name = "Серьги из белого золота с бриллиантами и выращенным изумрудом",
                ShortDescription = "Серьги из белого золота 585 пробы с лабораторно выращенными бриллиантами и изумрудом",
                LongDescription = "Серьги из белого золота 585 пробы с лабораторно выращенными бриллиантами и лабораторно выращенным изумрудом огранки «Колумбия». Изысканное, технологичное и экологически ответственное ювелирное изделие для женщин, которые ценят безупречную эстетику, прозрачность происхождения камней и премиальный внешний вид без компромиссов. Серьги изготовлены из белого золота 585 пробы — благородного сплава с добавлением палладия или никеля, обеспечивающих холодный, сияющий белый цвет, прочность и гипоаллергенные свойства. Масса драгоценного металла составляет 5,46 грамма — это оптимальный «золотой» вес, при котором серьги ощущаются дорогими, устойчивыми в ухе, но не перегружают мочку даже при длительной носке.",
                Price = 140000m,
                ImageUrl = "/Images/EarringsImages/GreenEsK.jpg",
                StockQuantity = 10,
                IsAvailable = true,
                ProductTypeId = 1,
                MaterialColorId = 3,
                BrandId = null
            });

            modelBuilder.Entity<Product>().HasData(new Product
            {
                Id = 6,
                Name = "Кольцо из серебра с натуральным гранатом",
                ShortDescription = "Изысканное кольцо из серебра 925 пробы с натуральным гранатом",
                LongDescription = "Кольцо из серебра 925 пробы с натуральным гранатом. Родиевое покрытие. Изысканное, лаконичное и выразительное ювелирное изделие для женщин, ценящих классическую эстетику, яркий цветовой акцент и доступную роскошь. Кольцо изготовлено из серебра 925 пробы — мирового стандарта ювелирного серебра, содержащего 92,5% чистого металла и 7,5% лигатуры (обычно меди) для придания прочности. Масса изделия составляет 2,92 грамма — это лёгкое, комфортное кольцо, которое не ощущается на пальце, но при этом имеет достаточную конструктивную жёсткость благодаря массивной вставке.",
                Price = 6430m,
                ImageUrl = "/Images/RingsImages/RedRingG.jpg",
                StockQuantity = 10,
                IsAvailable = true,
                ProductTypeId = 2,
                MaterialColorId = 1,
                BrandId = null
            });

            modelBuilder.Entity<Product>().HasData(new Product
            {
                Id = 7,
                Name = "Кольцо из белого золота с бриллиантами и сапфиром",
                ShortDescription = "Изысканное кольцо из белого золота 585 пробы с натуральным сапфиром и бриллиантами",
                LongDescription = "Кольцо из белого золота 585 пробы с натуральным сапфиром и бриллиантами. Изысканное, благородное и визуально сбалансированное ювелирное изделие для женщин, которые ценят классическую триадную композицию: центральный цветной камень в обрамлении сияющих бриллиантов. Кольцо изготовлено из белого золота 585 пробы — сплава с добавлением палладия или никеля, обеспечивающих холодный, зеркально-белый блеск, высокую прочность и гипоаллергенные свойства. Масса изделия составляет 3,42 грамма — это лёгкое, изящное кольцо, которое комфортно сидит на пальце, не перегружая руку, но при этом выглядит дорого и статусно благодаря крупному центральному сапфиру.",
                Price = 123200m,
                ImageUrl = "/Images/RingsImages/BlueRingS.jpg",
                StockQuantity = 10,
                IsAvailable = true,
                ProductTypeId = 2,
                MaterialColorId = 2,
                BrandId = null
            });

            modelBuilder.Entity<Product>().HasData(new Product
            {
                Id = 8,
                Name = "Кольцо из золота с чёрным агатом и чёрными фианитами",
                ShortDescription = "Смелое кольцо из красного золота 585 пробы с чёрным агатом и чёрными фианитами",
                LongDescription = "Кольцо из красного золота 585 пробы с чёрным агатом и чёрными фианитами. Смелое, графичное и минималистично-элегантное ювелирное изделие для женщин, которые предпочитают монохромную эстетику, контрастные решения и украшения с ярко выраженным характером. Кольцо изготовлено из красного золота 585 пробы — сплава с высоким содержанием меди, придающего металлу тёплый, глубокий розово-красный оттенок. Масса изделия составляет всего 1,72 грамма — это невероятно лёгкое, практически «невесомое» кольцо, которое идеально подходит для ежедневной носки, не ощущается на пальце и подходит даже для очень тонких и изящных женских рук.",
                Price = 20400m,
                ImageUrl = "/Images/RingsImages/BlackRingP.jpg",
                StockQuantity = 10,
                IsAvailable = true,
                ProductTypeId = 2,
                MaterialColorId = 4,
                BrandId = null
            });

            modelBuilder.Entity<Product>().HasData(new Product
            {
                Id = 9,
                Name = "Браслет из золота с изумрудами",
                ShortDescription = "Величественный браслет из красного золота 585 пробы с натуральными изумрудами",
                LongDescription = "Браслет из красного золота 585 пробы с натуральными изумрудами. Величественное, роскошное и по-королевски щедрое ювелирное изделие для женщин, которые ценят драгоценные камни высшей пробы, массивные украшения с историей и непреходящую ценность природных изумрудов. Браслет изготовлен из красного золота 585 пробы — благородного сплава с высоким содержанием меди, придающего металлу тёплый, глубокий розово-красный оттенок, который идеально гармонирует с зелёной гаммой изумрудов. Масса изделия составляет внушительные 8,74 грамма — это весомый, статусный браслет, который ощущается на руке как драгоценная реликвия, свидетельствуя о серьёзности украшения и его высокой ювелирной ценности.",
                Price = 256000m,
                ImageUrl = "/Images/BraceletsImages/GreenBraceletsE.jpg",
                StockQuantity = 10,
                IsAvailable = true,
                ProductTypeId = 3,
                MaterialColorId = 3,
                BrandId = null
            });

            modelBuilder.Entity<Product>().HasData(new Product
            {
                Id = 10,
                Name = "Колье из серебра с жемчугом и фианитами",
                ShortDescription = "Величественное колье из серебра 925 пробы с натуральным жемчугом и фианитами",
                LongDescription = "Колье из серебра 925 пробы с натуральным жемчугом и фианитами. Родиевое покрытие. Величественное, сияющее и по-королевски элегантное ювелирное изделие для женщин, которые ценят классическую красоту натурального жемчуга, искристую россыпь фианитов и благородный блеск родированного серебра. Колье изготовлено из серебра 925 пробы — мирового стандарта ювелирного серебра, содержащего 92,5% чистого металла и 7,5% лигатуры для придания прочности. Масса изделия составляет 10,72 грамма — это весомое, статусное колье, которое ощущается на шее как драгоценное ожерелье, свидетельствуя о высоком качестве и основательности украшения.",
                Price = 9230m,
                ImageUrl = "/Images/NecklaceImages/WhiteNecklaceN.jpg",
                StockQuantity = 10,
                IsAvailable = true,
                ProductTypeId = 4,
                MaterialColorId = 5,
                BrandId = null
            });

            modelBuilder.Entity<Product>().HasData(new Product
            {
                Id = 11,
                Name = "Колье из золота с бесцветным и чёрным бриллиантами",
                ShortDescription = "Миниатюрное колье из красного золота 585 пробы с чёрным и бесцветным бриллиантами",
                LongDescription = "Колье из красного золота 585 пробы с чёрным и бесцветным бриллиантами. Миниатюрное, изящное и концептуально смелое ювелирное изделие для женщин, которые ценят тонкую эстетику, символический подтекст и контрастные решения в рамках «малых форм». Колье изготовлено из красного золота 585 пробы — сплава с добавлением меди, придающего металлу тёплый, благородный розово-красный оттенок. Масса изделия составляет всего 0,65 грамма — это сверхлёгкое, практически невесомое колье, которое идеально подходит для ежедневной носки, не ощущается на шее и подходит для самых минималистичных, аскетичных образов.",
                Price = 17044m,
                ImageUrl = "/Images/NecklaceImages/BlackNecklaceC.jpg",
                StockQuantity = 10,
                IsAvailable = true,
                ProductTypeId = 4,
                MaterialColorId = 4,
                BrandId = null
            });

            modelBuilder.Entity<Product>().HasData(new Product
            {
                Id = 12,
                Name = "Casio Наручные часы — модель с руководством 5553",
                ShortDescription = "Надёжные наручные часы Casio с руководством 5553",
                LongDescription = "Наручные часы Casio — модель с руководством 5553. Надёжные, функциональные и визуально выразительные наручные часы для активных мужчин и женщин, ценящих японское качество, продуманную эргономику и спортивно-утверждённый стиль. Изделие представляет собой классический образец «инструментальных часов» — тех, которые созданы не столько для украшения запястья, сколько для выполнения конкретных задач в экстремальных и повседневных условиях.",
                Price = 29990m,
                ImageUrl = "/Images/WatchImages/CasioWatch.jpg",
                StockQuantity = 10,
                IsAvailable = true,
                ProductTypeId = 5,
                MaterialColorId = null,
                BrandId = 1
            });

            modelBuilder.Entity<Product>().HasData(new Product
            {
                Id = 13,
                Name = "Seiko Наручные часы на автоматическом калибре 6L35",
                ShortDescription = "Элегантные японские часы Seiko на автоматическом калибре 6L35",
                LongDescription = "Наручные часы на автоматическом калибре 6L35 — классическая японская механика в корпусе из нержавеющей стали. Элегантные, технически совершенные и безупречно исполненные наручные часы для мужчин и женщин, ценящих надёжную автоматическую механику, сдержанную эстетику и высочайшее качество сборки, характерное для премиального японского часового производства. Изделие представляет собой образец классического «повседневного» (dress-watch) или «универсального» (GADA — Go Anywhere, Do Anything) часового инструмента, сочетающего в себе изящные пропорции, современные материалы и проверенную временем конструкцию.",
                Price = 289990m,
                ImageUrl = "/Images/WatchImages/SeikoWatch.png",
                StockQuantity = 10,
                IsAvailable = true,
                ProductTypeId = 5,
                MaterialColorId = null,
                BrandId = 2
            });

            modelBuilder.Entity<Product>().HasData(new Product
            {
                Id = 14,
                Name = "Hamilton Ventura H24655331",
                ShortDescription = "Культовые часы Hamilton Ventura с 80-часовым запасом хода",
                LongDescription = "Hamilton Ventura H24655331 — икона дизайна с 80-часовым запасом хода. Культовые, дерзкие и технически совершенные наручные часы для мужчин, которые не боятся выделяться. Hamilton Ventura — это не просто хронометр, а настоящая легенда. Именно эта модель в нестандартном корпусе «щит» (или треугольный асимметричный корпус) появилась на запястье Элвиса Пресли в фильме «Голубые Гавайи» (1961), а позже — у агента Малдера в «Секретных материалах». Современная версия Ventura сочетает ретро-футуристический дизайн 1950-х с передовыми технологиями 2020-х.",
                Price = 189200m,
                ImageUrl = "/Images/WatchImages/HamiltonWatch.jpg",
                StockQuantity = 10,
                IsAvailable = true,
                ProductTypeId = 5,
                MaterialColorId = null,
                BrandId = 3
            });

            modelBuilder.Entity<Product>().HasData(new Product
            {
                Id = 15,
                Name = "Tissot PRX T137",
                ShortDescription = "Швейцарские кварцевые часы Tissot PRX в зелёном цвете",
                LongDescription = "Tissot PRX T137.210.11.081.00 — современная классика в зелёном цвете. Швейцарские кварцевые часы Tissot PRX (произносится «Пи-Ар-Икс») — это одна из самых громких и успешных перезагрузок последних лет. Оригинальный дизайн 1978 года с интегрированным браслетом, корпусом «тонно» (бочонок со срезанными углами) и безупречным качеством сборки вернулся в обновлённом виде. Модель с зелёным циферблатом T137.210.11.081.00 — это идеальный баланс винтажной эстетики, современной цветовой гаммы и доступной швейцарской надёжности.",
                Price = 58400m,
                ImageUrl = "/Images/WatchImages/TissotWatch.jpg",
                StockQuantity = 10,
                IsAvailable = true,
                ProductTypeId = 5,
                MaterialColorId = null,
                BrandId = 4
            });

            modelBuilder.Entity<Product>().HasData(new Product
            {
                Id = 16,
                Name = "Audemars Piguet Royal Oak Perpetual Calendar Openworked",
                ShortDescription = "Эксклюзивные часы Audemars Piguet Royal Oak с вечным календарём",
                LongDescription = "Audemars Piguet Royal Oak Perpetual Calendar Openworked \"150th Anniversary\". Перед вами не просто часы, а ювелирно-инженерный манифест одного из величайших часовых домов современности. Модель Audemars Pulsar Royal Oak Perpetual Calendar Openworked выпущена ограниченным тиражом в честь 150-летия марки (1875–2025). Это редчайшая итерация культового «королевского дуба», где архитектура вечного календаря полностью обнажена и превращена в трёхмерную скульптуру. Корпус, браслет и калибр выполнены из титана, что делает суперсложные часы удивительно лёгкими на руке, а скелетонизированный циферблат открывает взгляду сложнейший механизм, словно парящий в воздухе.",
                Price = 47790000m,
                ImageUrl = "/Images/WatchImages/AudemarsPiguetWatch.jpg",
                StockQuantity = 10,
                IsAvailable = true,
                ProductTypeId = 5,
                MaterialColorId = null,
                BrandId = 5
            });

            modelBuilder.Entity<Product>().HasData(new Product
            {
                Id = 17,
                Name = "Patek Philippe Aquanaut 40 mm 5167R-001",
                ShortDescription = "Роскошные часы Patek Philippe Aquanaut в корпусе из розового золота",
                LongDescription = "Patek Philippe Aquanaut 40 mm 5167R-001. Patek Philippe Aquanaut — это младший, но ничуть не менее харизматичный брат легендарного Nautilus. Созданный в 1997 году (к 20-летию Nautilus), Aquanaut быстро обрёл собственный язык: более молодой, спортивный, утилитарный, но при этом не утративший ни грамма женевской утончённости. Модель 5167R-001 в корпусе из розового золота 18 карат с коричневым циферблатом и каучуковым ремешком — это идеальный баланс между статусом роскоши и духом приключений. Часы, которые одинаково уместны и на яхте в Карибском море, и в ложе театра Ла Скала.",
                Price = 9315000m,
                ImageUrl = "/Images/WatchImages/PatekPhilippeWatch.jpg",
                StockQuantity = 10,
                IsAvailable = true,
                ProductTypeId = 5,
                MaterialColorId = null,
                BrandId = 6
            });

            modelBuilder.Entity<Product>().HasData(new Product
            {
                Id = 18,
                Name = "Rolex GMT-Master II Sprite",
                ShortDescription = "Легендарные часы Rolex GMT-Master II Sprite \"Left-Handed\"",
                LongDescription = "Rolex GMT-Master II Sprite \"Left-Handed\" 40 mm. Rolex GMT-Master II — это легенда, родившаяся в 1955 году для пилотов авиакомпании Pan Am. Модель с двунаправленным безелем и дополнительной часовой стрелкой (GMT) позволяла отслеживать время двух часовых поясов одновременно. Спустя почти 70 лет Rolex впервые в истории серийного производства выпустил версию с заводной головкой слева — так называемый «левый» или «левша-часы». Модель 126720VTNR-002 с зелёно-чёрным безелем (Sprite — «Спрайт», в честь персонажа комиксов с зелёными волосами) стала настоящей сенсацией. Это не просто новые часы — это новый взгляд на эргономику и дизайн, брошенный вызов традиции.",
                Price = 1741500m,
                ImageUrl = "/Images/WatchImages/RolexWatch.jpg",
                StockQuantity = 10,
                IsAvailable = true,
                ProductTypeId = 5,
                MaterialColorId = null,
                BrandId = 7
            });
        }
    }
}