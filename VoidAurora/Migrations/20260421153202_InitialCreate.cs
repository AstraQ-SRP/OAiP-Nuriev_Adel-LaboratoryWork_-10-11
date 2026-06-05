using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VoidAurora.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Brands",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Brands", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MaterialColors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ColorName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ColorCode = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialColors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ShortDescription = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    LongDescription = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    ProductTypeId = table.Column<int>(type: "int", nullable: false),
                    MaterialColorId = table.Column<int>(type: "int", nullable: true),
                    BrandId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.CheckConstraint("CK_Product_Price", "Price >= 0");
                    table.CheckConstraint("CK_Product_Stock", "StockQuantity >= 0");
                    table.ForeignKey(
                        name: "FK_Products_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Products_MaterialColors_MaterialColorId",
                        column: x => x.MaterialColorId,
                        principalTable: "MaterialColors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Products_ProductTypes_ProductTypeId",
                        column: x => x.ProductTypeId,
                        principalTable: "ProductTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    AddedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.Id);
                    table.CheckConstraint("CK_CartItem_Quantity", "Quantity > 0");
                    table.ForeignKey(
                        name: "FK_CartItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItems_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FavoriteItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    AddedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FavoriteItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FavoriteItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FavoriteItems_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Pending"),
                    ShippingAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.CheckConstraint("CK_Order_TotalAmount", "TotalAmount >= 0");
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.CheckConstraint("CK_OrderItem_Quantity", "Quantity > 0");
                    table.CheckConstraint("CK_OrderItem_UnitPrice", "UnitPrice >= 0");
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Brands",
                columns: new[] { "Id", "Country", "Name" },
                values: new object[,]
                {
                    { 1, "Japan", "Casio" },
                    { 2, "Japan", "Seiko" },
                    { 3, "Switzerland", "Hamilton" },
                    { 4, "Switzerland", "Tissot" },
                    { 5, "Switzerland", "Audemars Piguet" },
                    { 6, "Switzerland", "Patek Philipp" },
                    { 7, "Switzerland", "Rolex" }
                });

            migrationBuilder.InsertData(
                table: "MaterialColors",
                columns: new[] { "Id", "ColorCode", "ColorName" },
                values: new object[,]
                {
                    { 1, "#FF0000", "Красный" },
                    { 2, "#0000FF", "Синий" },
                    { 3, "#00FF00", "Зеленый" },
                    { 4, "#000000", "Черный" },
                    { 5, "#FFFFFF", "Белый" }
                });

            migrationBuilder.InsertData(
                table: "ProductTypes",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Серьги" },
                    { 2, "Кольца" },
                    { 3, "Браслеты" },
                    { 4, "Колье" },
                    { 5, "Часы" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Admin" },
                    { 2, "User" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "BrandId", "ImageUrl", "IsAvailable", "LongDescription", "MaterialColorId", "Name", "Price", "ProductTypeId", "ShortDescription", "StockQuantity" },
                values: new object[,]
                {
                    { 1, null, "/Images/EarringsImages/BlueEsSaphire.jpg", true, "Серьги из белого золота 585 пробы с натуральными сапфирами. Изящное ювелирное изделие для женщин, выполненное в классическом, но при этом выразительном дизайне. Серьги изготовлены из высокопробного белого золота 585 пробы — сплава, обеспечивающего благородный холодный блеск, прочность и гипоаллергенность (благодаря содержанию палладия или никеля в лигатуре). Масса драгоценного металла составляет 4,31 грамма, что дарит изделию ощутимую «дорогую» тяжесть и стабильную посадку в ухе без перегрузки мочки.", 2, "Серьги из белого золота с сапфирами", 109190m, 1, "Изысканные серьги из белого золота 585 пробы с натуральными сапфирами", 10 },
                    { 2, null, "/Images/EarringsImages/RedEsPomegranate.jpg", true, "Серьги из красного золота 585 пробы с натуральными гранатами. Элегантное ювелирное изделие для женщин, выполненное в тёплой, благородной гамме. Серьги изготовлены из красного золота 585 пробы — сплава, в котором медь придаёт металлу характерный насыщенный розово-красный оттенок, подчёркивающий глубину вставок. Благодаря значительной массе драгоценного металла — 6,02 грамма — изделие обладает ощутимой «дорогой» весомостью, устойчивостью при носке и превосходно драпируется в ухе, не перегружая мочку, но даря чувство надёжности и статусности.", 1, "Серьги из золота с гранатами", 80590m, 1, "Элегантные серьги из красного золота 585 пробы с натуральными гранатами", 10 },
                    { 3, null, "/Images/EarringsImages/BlackEsPantera.jpg", true, "Серьги из красного золота 585 пробы с чёрными бриллиантами и изумрудом. Роскошное, драматичное и архитектурно-выразительное ювелирное изделие для женщин, которые выбирают смелые, контрастные и статусные украшения. Серьги выполнены из красного золота 585 пробы — сплава с высоким содержанием меди, придающего металлу тёплый, глубокий розово-красный оттенок. Масса драгоценного металла составляет 5,81 грамма — это ощутимая, «взрослая» весомость, которая обеспечивает благородное прилегание серьги к мочке и подчёркивает премиальность изделия.", 4, "Серьги из золота с бриллиантами и изумрудами", 155990m, 1, "Роскошные серьги из красного золота с чёрными бриллиантами и изумрудом", 10 },
                    { 4, null, "/Images/EarringsImages/WhiteEsM.jpg", true, "Серьги из серебра 925 пробы с натуральным жемчугом и миксом драгоценных камней. Родиевое покрытие. Изысканное, многосоставное и визуально богатое ювелирное изделие для женщин, ценящих классическую элегантность в сочетании с декоративной щедростью. Серьги изготовлены из серебра 925 пробы — сплава, признанного мировым стандартом для ювелирного серебра благодаря оптимальному соотношению чистоты металла (92,5% чистого серебра) и механической прочности (добавка меди). Масса изделия составляет внушительные 14,04 грамма — это заметный, «люксовый» вес, который придаёт серьгам статусность, устойчивое положение в ухе и ощущение дорогой фундаментальности.", 5, "Серьги из серебра с миксом камней", 9510m, 1, "Изысканные серьги из серебра 925 пробы с натуральным жемчугом и миксом драгоценных камней", 10 },
                    { 5, null, "/Images/EarringsImages/GreenEsK.jpg", true, "Серьги из белого золота 585 пробы с лабораторно выращенными бриллиантами и лабораторно выращенным изумрудом огранки «Колумбия». Изысканное, технологичное и экологически ответственное ювелирное изделие для женщин, которые ценят безупречную эстетику, прозрачность происхождения камней и премиальный внешний вид без компромиссов. Серьги изготовлены из белого золота 585 пробы — благородного сплава с добавлением палладия или никеля, обеспечивающих холодный, сияющий белый цвет, прочность и гипоаллергенные свойства. Масса драгоценного металла составляет 5,46 грамма — это оптимальный «золотой» вес, при котором серьги ощущаются дорогими, устойчивыми в ухе, но не перегружают мочку даже при длительной носке.", 3, "Серьги из белого золота с бриллиантами и выращенным изумрудом", 140000m, 1, "Серьги из белого золота 585 пробы с лабораторно выращенными бриллиантами и изумрудом", 10 },
                    { 6, null, "/Images/RingsImages/RedRingG.jpg", true, "Кольцо из серебра 925 пробы с натуральным гранатом. Родиевое покрытие. Изысканное, лаконичное и выразительное ювелирное изделие для женщин, ценящих классическую эстетику, яркий цветовой акцент и доступную роскошь. Кольцо изготовлено из серебра 925 пробы — мирового стандарта ювелирного серебра, содержащего 92,5% чистого металла и 7,5% лигатуры (обычно меди) для придания прочности. Масса изделия составляет 2,92 грамма — это лёгкое, комфортное кольцо, которое не ощущается на пальце, но при этом имеет достаточную конструктивную жёсткость благодаря массивной вставке.", 1, "Кольцо из серебра с натуральным гранатом", 6430m, 2, "Изысканное кольцо из серебра 925 пробы с натуральным гранатом", 10 },
                    { 7, null, "/Images/RingsImages/BlueRingS.jpg", true, "Кольцо из белого золота 585 пробы с натуральным сапфиром и бриллиантами. Изысканное, благородное и визуально сбалансированное ювелирное изделие для женщин, которые ценят классическую триадную композицию: центральный цветной камень в обрамлении сияющих бриллиантов. Кольцо изготовлено из белого золота 585 пробы — сплава с добавлением палладия или никеля, обеспечивающих холодный, зеркально-белый блеск, высокую прочность и гипоаллергенные свойства. Масса изделия составляет 3,42 грамма — это лёгкое, изящное кольцо, которое комфортно сидит на пальце, не перегружая руку, но при этом выглядит дорого и статусно благодаря крупному центральному сапфиру.", 2, "Кольцо из белого золота с бриллиантами и сапфиром", 123200m, 2, "Изысканное кольцо из белого золота 585 пробы с натуральным сапфиром и бриллиантами", 10 },
                    { 8, null, "/Images/RingsImages/BlackRingP.jpg", true, "Кольцо из красного золота 585 пробы с чёрным агатом и чёрными фианитами. Смелое, графичное и минималистично-элегантное ювелирное изделие для женщин, которые предпочитают монохромную эстетику, контрастные решения и украшения с ярко выраженным характером. Кольцо изготовлено из красного золота 585 пробы — сплава с высоким содержанием меди, придающего металлу тёплый, глубокий розово-красный оттенок. Масса изделия составляет всего 1,72 грамма — это невероятно лёгкое, практически «невесомое» кольцо, которое идеально подходит для ежедневной носки, не ощущается на пальце и подходит даже для очень тонких и изящных женских рук.", 4, "Кольцо из золота с чёрным агатом и чёрными фианитами", 20400m, 2, "Смелое кольцо из красного золота 585 пробы с чёрным агатом и чёрными фианитами", 10 },
                    { 9, null, "/Images/BraceletsImages/GreenBraceletsE.jpg", true, "Браслет из красного золота 585 пробы с натуральными изумрудами. Величественное, роскошное и по-королевски щедрое ювелирное изделие для женщин, которые ценят драгоценные камни высшей пробы, массивные украшения с историей и непреходящую ценность природных изумрудов. Браслет изготовлен из красного золота 585 пробы — благородного сплава с высоким содержанием меди, придающего металлу тёплый, глубокий розово-красный оттенок, который идеально гармонирует с зелёной гаммой изумрудов. Масса изделия составляет внушительные 8,74 грамма — это весомый, статусный браслет, который ощущается на руке как драгоценная реликвия, свидетельствуя о серьёзности украшения и его высокой ювелирной ценности.", 3, "Браслет из золота с изумрудами", 256000m, 3, "Величественный браслет из красного золота 585 пробы с натуральными изумрудами", 10 },
                    { 10, null, "/Images/NecklaceImages/WhiteNecklaceN.jpg", true, "Колье из серебра 925 пробы с натуральным жемчугом и фианитами. Родиевое покрытие. Величественное, сияющее и по-королевски элегантное ювелирное изделие для женщин, которые ценят классическую красоту натурального жемчуга, искристую россыпь фианитов и благородный блеск родированного серебра. Колье изготовлено из серебра 925 пробы — мирового стандарта ювелирного серебра, содержащего 92,5% чистого металла и 7,5% лигатуры для придания прочности. Масса изделия составляет 10,72 грамма — это весомое, статусное колье, которое ощущается на шее как драгоценное ожерелье, свидетельствуя о высоком качестве и основательности украшения.", 5, "Колье из серебра с жемчугом и фианитами", 9230m, 4, "Величественное колье из серебра 925 пробы с натуральным жемчугом и фианитами", 10 },
                    { 11, null, "/Images/NecklaceImages/BlackNecklaceC.jpg", true, "Колье из красного золота 585 пробы с чёрным и бесцветным бриллиантами. Миниатюрное, изящное и концептуально смелое ювелирное изделие для женщин, которые ценят тонкую эстетику, символический подтекст и контрастные решения в рамках «малых форм». Колье изготовлено из красного золота 585 пробы — сплава с добавлением меди, придающего металлу тёплый, благородный розово-красный оттенок. Масса изделия составляет всего 0,65 грамма — это сверхлёгкое, практически невесомое колье, которое идеально подходит для ежедневной носки, не ощущается на шее и подходит для самых минималистичных, аскетичных образов.", 4, "Колье из золота с бесцветным и чёрным бриллиантами", 17044m, 4, "Миниатюрное колье из красного золота 585 пробы с чёрным и бесцветным бриллиантами", 10 },
                    { 12, 1, "/Images/WatchImages/CasioWatch.jpg", true, "Наручные часы Casio — модель с руководством 5553. Надёжные, функциональные и визуально выразительные наручные часы для активных мужчин и женщин, ценящих японское качество, продуманную эргономику и спортивно-утверждённый стиль. Изделие представляет собой классический образец «инструментальных часов» — тех, которые созданы не столько для украшения запястья, сколько для выполнения конкретных задач в экстремальных и повседневных условиях.", null, "Casio Наручные часы — модель с руководством 5553", 29990m, 5, "Надёжные наручные часы Casio с руководством 5553", 10 },
                    { 13, 2, "/Images/WatchImages/SeikoWatch.png", true, "Наручные часы на автоматическом калибре 6L35 — классическая японская механика в корпусе из нержавеющей стали. Элегантные, технически совершенные и безупречно исполненные наручные часы для мужчин и женщин, ценящих надёжную автоматическую механику, сдержанную эстетику и высочайшее качество сборки, характерное для премиального японского часового производства. Изделие представляет собой образец классического «повседневного» (dress-watch) или «универсального» (GADA — Go Anywhere, Do Anything) часового инструмента, сочетающего в себе изящные пропорции, современные материалы и проверенную временем конструкцию.", null, "Seiko Наручные часы на автоматическом калибре 6L35", 289990m, 5, "Элегантные японские часы Seiko на автоматическом калибре 6L35", 10 },
                    { 14, 3, "/Images/WatchImages/HamiltonWatch.jpg", true, "Hamilton Ventura H24655331 — икона дизайна с 80-часовым запасом хода. Культовые, дерзкие и технически совершенные наручные часы для мужчин, которые не боятся выделяться. Hamilton Ventura — это не просто хронометр, а настоящая легенда. Именно эта модель в нестандартном корпусе «щит» (или треугольный асимметричный корпус) появилась на запястье Элвиса Пресли в фильме «Голубые Гавайи» (1961), а позже — у агента Малдера в «Секретных материалах». Современная версия Ventura сочетает ретро-футуристический дизайн 1950-х с передовыми технологиями 2020-х.", null, "Hamilton Ventura H24655331", 189200m, 5, "Культовые часы Hamilton Ventura с 80-часовым запасом хода", 10 },
                    { 15, 4, "/Images/WatchImages/TissotWatch.jpg", true, "Tissot PRX T137.210.11.081.00 — современная классика в зелёном цвете. Швейцарские кварцевые часы Tissot PRX (произносится «Пи-Ар-Икс») — это одна из самых громких и успешных перезагрузок последних лет. Оригинальный дизайн 1978 года с интегрированным браслетом, корпусом «тонно» (бочонок со срезанными углами) и безупречным качеством сборки вернулся в обновлённом виде. Модель с зелёным циферблатом T137.210.11.081.00 — это идеальный баланс винтажной эстетики, современной цветовой гаммы и доступной швейцарской надёжности.", null, "Tissot PRX T137", 58400m, 5, "Швейцарские кварцевые часы Tissot PRX в зелёном цвете", 10 },
                    { 16, 5, "/Images/WatchImages/AudemarsPiguetWatch.jpg", true, "Audemars Piguet Royal Oak Perpetual Calendar Openworked \"150th Anniversary\". Перед вами не просто часы, а ювелирно-инженерный манифест одного из величайших часовых домов современности. Модель Audemars Pulsar Royal Oak Perpetual Calendar Openworked выпущена ограниченным тиражом в честь 150-летия марки (1875–2025). Это редчайшая итерация культового «королевского дуба», где архитектура вечного календаря полностью обнажена и превращена в трёхмерную скульптуру. Корпус, браслет и калибр выполнены из титана, что делает суперсложные часы удивительно лёгкими на руке, а скелетонизированный циферблат открывает взгляду сложнейший механизм, словно парящий в воздухе.", null, "Audemars Piguet Royal Oak Perpetual Calendar Openworked", 47790000m, 5, "Эксклюзивные часы Audemars Piguet Royal Oak с вечным календарём", 10 },
                    { 17, 6, "/Images/WatchImages/PatekPhilippeWatch.jpg", true, "Patek Philippe Aquanaut 40 mm 5167R-001. Patek Philippe Aquanaut — это младший, но ничуть не менее харизматичный брат легендарного Nautilus. Созданный в 1997 году (к 20-летию Nautilus), Aquanaut быстро обрёл собственный язык: более молодой, спортивный, утилитарный, но при этом не утративший ни грамма женевской утончённости. Модель 5167R-001 в корпусе из розового золота 18 карат с коричневым циферблатом и каучуковым ремешком — это идеальный баланс между статусом роскоши и духом приключений. Часы, которые одинаково уместны и на яхте в Карибском море, и в ложе театра Ла Скала.", null, "Patek Philippe Aquanaut 40 mm 5167R-001", 9315000m, 5, "Роскошные часы Patek Philippe Aquanaut в корпусе из розового золота", 10 },
                    { 18, 7, "/Images/WatchImages/RolexWatch.jpg", true, "Rolex GMT-Master II Sprite \"Left-Handed\" 40 mm. Rolex GMT-Master II — это легенда, родившаяся в 1955 году для пилотов авиакомпании Pan Am. Модель с двунаправленным безелем и дополнительной часовой стрелкой (GMT) позволяла отслеживать время двух часовых поясов одновременно. Спустя почти 70 лет Rolex впервые в истории серийного производства выпустил версию с заводной головкой слева — так называемый «левый» или «левша-часы». Модель 126720VTNR-002 с зелёно-чёрным безелем (Sprite — «Спрайт», в честь персонажа комиксов с зелёными волосами) стала настоящей сенсацией. Это не просто новые часы — это новый взгляд на эргономику и дизайн, брошенный вызов традиции.", null, "Rolex GMT-Master II Sprite", 1741500m, 5, "Легендарные часы Rolex GMT-Master II Sprite \"Left-Handed\"", 10 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Brands_Name",
                table: "Brands",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_ProductId",
                table: "CartItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_UserId_ProductId",
                table: "CartItems",
                columns: new[] { "UserId", "ProductId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FavoriteItems_ProductId",
                table: "FavoriteItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_FavoriteItems_UserId_ProductId",
                table: "FavoriteItems",
                columns: new[] { "UserId", "ProductId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MaterialColors_ColorName",
                table: "MaterialColors",
                column: "ColorName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ProductId",
                table: "OrderItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_BrandId",
                table: "Products",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_MaterialColorId",
                table: "Products",
                column: "MaterialColorId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_ProductTypeId",
                table: "Products",
                column: "ProductTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductTypes_Name",
                table: "ProductTypes",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleId",
                table: "Users",
                column: "RoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CartItems");

            migrationBuilder.DropTable(
                name: "FavoriteItems");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Brands");

            migrationBuilder.DropTable(
                name: "MaterialColors");

            migrationBuilder.DropTable(
                name: "ProductTypes");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
