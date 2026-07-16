using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ServerAPI.Models;
using System.Globalization;

namespace ServerAPI.Services.Pdf
{
    public class ShoppingListPdfService(IWebHostEnvironment webHostEnvironment) : IShoppingListPdfService
    {
        private const string SmartCartGreen = "#2E8B57"; // main SmartCart green color
        private const string DiscountRed = "#DC3545"; // discount red color
        private const string BorderColor = "#ACACAC"; // table border color
        private const string TextGray = "#555555"; // secondary text color
        private const string LightGray = "#F7F7F7"; // light background color

        private readonly IWebHostEnvironment webHostEnvironment = webHostEnvironment; // web host environment

        // generate shopping list PDF file
        public byte[] GenerateShoppingListPdf(UserModel user,
            List<ShoppingListHistoryItemModel> shoppingListHistoryItems)
        {
            ArgumentNullException.ThrowIfNull(user);

            if (shoppingListHistoryItems == null || shoppingListHistoryItems.Count == 0)
                throw new ArgumentException("Shopping list is empty.", nameof(shoppingListHistoryItems));

            foreach (ShoppingListHistoryItemModel item in shoppingListHistoryItems)
                item.Normalize();

            decimal totalPrice = shoppingListHistoryItems.Sum(item => item.TotalPriceSnapshot);

            string firstName = string.IsNullOrWhiteSpace(user.FirstName)
                ? "user" : user.FirstName;

            string exportedAt = DateTime.Now.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);

            // create and generate PDF document
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(24);
                    page.DefaultTextStyle(text => text.FontSize(9).FontFamily("Arial"));

                    byte[]? logoBytes = GetAppLogoImageBytes();

                    page.Content().Column(column =>
                    {
                        column.Item().Element(header =>
                            ComposeHeader(header, firstName, exportedAt, logoBytes));

                        column.Item().PaddingTop(14).Element(content =>
                            ComposeShoppingListTable(content, shoppingListHistoryItems, totalPrice));
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.DefaultTextStyle(style => style.FontSize(9));

                        text.Span("Smart Cart · ");
                        text.CurrentPageNumber();
                        text.Span(" / ");
                        text.TotalPages();
                    });
                });
            }).GeneratePdf();
        }

        // compose PDF header
        private static void ComposeHeader(IContainer container, string firstName, string exportedAt,
            byte[]? logoBytes)
        {
            // create header column
            container.Column(column =>
            {
                column.Item().Row(row =>
                {
                    row.ConstantItem(36).Height(36).Element(logo =>
                        ComposeAppLogo(logo, logoBytes));

                    row.RelativeItem().PaddingLeft(10).AlignMiddle().Text("Smart Cart Shopping List")
                        .FontSize(19)
                        .Bold()
                        .FontColor(SmartCartGreen);
                });

                column.Item().PaddingTop(16).Text($"Hello, {firstName}!").FontSize(11);

                column.Item().PaddingTop(4).PaddingBottom(4).Text(text =>
                {
                    text.DefaultTextStyle(style => style.FontSize(10));

                    text.Span("Your shopping list was exported on ");
                    text.Span(exportedAt).Bold();
                });
            });
        }

        // compose SmartCart app logo
        private static void ComposeAppLogo(IContainer container, byte[]? logoBytes)
        {
            if (logoBytes != null && logoBytes.Length > 0)
            {
                container.Image(logoBytes).FitArea();
                return;
            }

            container .Background(SmartCartGreen)
                .AlignCenter().AlignMiddle()
                .Text("SC").FontSize(12).Bold().FontColor(Colors.White);
        }

        // read SmartCart app logo bytes from wwwroot
        private byte[]? GetAppLogoImageBytes()
        {
            return GetImageBytesFromWwwRoot("images/app/SmartCart_Logo.png");
        }

        // compose shopping list table
        private void ComposeShoppingListTable(IContainer container,
            List<ShoppingListHistoryItemModel> shoppingListHistoryItems, decimal totalPrice)
        {
            // create shopping list table
            container.Table(table =>
            {
                // define table columns
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(28);
                    columns.RelativeColumn(6);
                    columns.ConstantColumn(42);
                    columns.ConstantColumn(82);
                    columns.ConstantColumn(82);
                });

                // create table header
                table.Header(header =>
                {
                    header.Cell().Element(HeaderCell).AlignCenter().Text("#").FontSize(10);
                    header.Cell().Element(HeaderCell).Text("Product").FontSize(10);
                    header.Cell().Element(HeaderCell).AlignCenter().Text("Qty").FontSize(10);
                    header.Cell().Element(HeaderCell).AlignRight().Text("Unit price").FontSize(10);
                    header.Cell().Element(HeaderCell).AlignRight().Text("Total").FontSize(10);
                });

                // add shopping list item rows
                int itemNumber = 1;
                foreach (ShoppingListHistoryItemModel item in shoppingListHistoryItems)
                {
                    table.Cell().Element(Cell).AlignCenter().AlignMiddle()
                        .Text(itemNumber.ToString(CultureInfo.InvariantCulture)).FontSize(10);

                    table.Cell().Element(ProductCell).Element(cell =>
                        ComposeProductCell(cell, item));

                    table.Cell().Element(Cell).AlignCenter().AlignMiddle()
                        .Text(item.Quantity.ToString(CultureInfo.InvariantCulture)).FontSize(10);

                    table.Cell().Element(Cell).AlignRight().AlignMiddle()
                        .Element(cell => ComposeUnitPriceCell(cell, item));

                    table.Cell().Element(Cell).AlignRight().AlignMiddle()
                        .Text(FormatPrice(item.TotalPriceSnapshot)).Bold().FontSize(10);

                    itemNumber++;
                }

                // add total nutrition to bottom of table
                table.Cell().ColumnSpan(4).Element(FooterCell).Text(text =>
                {
                    text.DefaultTextStyle(style => style.FontSize(10));

                    text.Span($"Total nutrition:{new(' ', 5)}").Bold();
                    text.Span(CreateNutritionSummaryText(shoppingListHistoryItems));
                });

                // create footer with page numbering
                table.Cell().Element(FooterTotalCell).AlignRight()
                    .Text(FormatPrice(totalPrice)).SemiBold().FontColor(SmartCartGreen).FontSize(10);
            });
        }

        // compose product cell with image and product info
        private void ComposeProductCell(IContainer container, ShoppingListHistoryItemModel item)
        {
            // create product row with image and text info
            container.Row(row =>
            {
                // add product image area
                row.ConstantItem(64).Height(64).Element(image =>
                    ComposeProductImage(image, item));

                // add product text info area
                row.RelativeItem().PaddingLeft(12).Column(column =>
                {
                    column.Item().PaddingTop(4).Text(item.ProductNameSnapshot).SemiBold().FontSize(11);

                    column.Item().PaddingTop(5).Text(
                        $"{item.MarketNameSnapshot} · {FormatCategory(item.CategorySnapshot)}")
                        .FontColor(TextGray);

                    column.Item().PaddingTop(3).Text(CreatePackageInfoText(item))
                        .FontColor(TextGray);

                    column.Item().PaddingTop(3).Text(CreateNutritionPer100gText(item))
                        .FontColor(TextGray);
                });
            });
        }

        // compose product image or placeholder
        private void ComposeProductImage(IContainer container, ShoppingListHistoryItemModel item)
        {
            // get product image bytes
            byte[]? imageBytes = GetProductImageBytes(item.ProductImageSnapshot);

            // show placeholder if product image is missing
            if (imageBytes == null || imageBytes.Length == 0)
            {
                container.Border(0.5f).BorderColor(BorderColor).Background(LightGray)
                    .AlignCenter().AlignMiddle()
                    .Text("No image").FontSize(9).FontColor("#999999");
                return;
            }

            // show product image
            container.Padding(2).Image(imageBytes).FitArea();
        }

        // compose unit price cell with optional discount
        private static void ComposeUnitPriceCell(IContainer container, ShoppingListHistoryItemModel item)
        {
            // check if product has active discount snapshot
            bool hasDiscount = item.HasDiscountSnapshot &&
                item.DiscountPercentSnapshot > 0 &&
                item.RegularUnitPriceSnapshot > item.UnitPriceSnapshot;

            if (!hasDiscount)
            {
                container.Text(FormatPrice(item.UnitPriceSnapshot)).FontSize(10);
                return;
            }

            // show discount, old price and discounted price
            container.Column(column =>
            {
                column.Item().AlignRight().Text($"-{FormatPercent(item.DiscountPercentSnapshot)}")
                    .FontColor(DiscountRed).Bold().FontSize(10);

                column.Item().PaddingTop(2).AlignRight().Text($"Old: {FormatPrice(item.RegularUnitPriceSnapshot)}")
                    .FontColor(TextGray).FontSize(9);

                column.Item().PaddingTop(2).AlignRight().Text(FormatPrice(item.UnitPriceSnapshot))
                    .FontColor(DiscountRed).Bold().FontSize(10);
            });
        }

        // read product image bytes from wwwroot
        private byte[]? GetProductImageBytes(string relativeImagePath)
        {
            return GetImageBytesFromWwwRoot(relativeImagePath);
        }

        // read image bytes from wwwroot by relative path
        private byte[]? GetImageBytesFromWwwRoot(string relativeImagePath)
        {
            if (string.IsNullOrWhiteSpace(relativeImagePath))
                return null;

            // get web root path
            string webRootPath = webHostEnvironment.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRootPath))
                webRootPath = Path.Combine(webHostEnvironment.ContentRootPath, "wwwroot");

            // normalize relative image path
            string normalizedRelativePath = relativeImagePath
                .Replace('/', Path.DirectorySeparatorChar)
                .Replace('\\', Path.DirectorySeparatorChar)
                .TrimStart(Path.DirectorySeparatorChar);

            string fullRootPath = Path.GetFullPath(webRootPath);
            string fullImagePath = Path.GetFullPath(
                Path.Combine(fullRootPath, normalizedRelativePath));

            if (!fullImagePath.StartsWith(fullRootPath, StringComparison.OrdinalIgnoreCase))
                return null;

            if (!File.Exists(fullImagePath))
                return null;

            // read and return image bytes
            return File.ReadAllBytes(fullImagePath);
        }

        // create package and package calories text
        private static string CreatePackageInfoText(ShoppingListHistoryItemModel item)
        {
            string packageSize = FormatPackageSize(item.PackageSizeSnapshot, item.UnitSnapshot);
            int? packageCalories = CalculatePackageCalories(item);

            if (!packageCalories.HasValue)
                return packageSize;

            return $"{packageSize} · {packageCalories.Value} kcal";
        }

        // create nutrition per 100g text
        private static string CreateNutritionPer100gText(ShoppingListHistoryItemModel item)
        {
            // format macros
            string calories = item.CaloriesPer100gSnapshot.HasValue
                ? $"{item.CaloriesPer100gSnapshot.Value} kcal" : "— kcal";
            string proteins = item.ProteinsPer100gSnapshot.HasValue
                ? FormatMacro(item.ProteinsPer100gSnapshot.Value) : "—";
            string fats = item.FatsPer100gSnapshot.HasValue
                ? FormatMacro(item.FatsPer100gSnapshot.Value) : "—";
            string carbs = item.CarbohydratesPer100gSnapshot.HasValue
                ? FormatMacro(item.CarbohydratesPer100gSnapshot.Value) : "—";

            return $"100g: {calories} · P {proteins} · F {fats} · C {carbs}";
        }

        // create nutrition summary text
        private static string CreateNutritionSummaryText(
            List<ShoppingListHistoryItemModel> shoppingListHistoryItems)
        {
            // calculate nutrition
            decimal totalCalories = shoppingListHistoryItems.Sum(item =>
                CalculateTotalNutritionValue(item.CaloriesPer100gSnapshot, item));
            decimal totalProteins = shoppingListHistoryItems.Sum(item =>
                CalculateTotalNutritionValue(item.ProteinsPer100gSnapshot, item));
            decimal totalFats = shoppingListHistoryItems.Sum(item =>
                CalculateTotalNutritionValue(item.FatsPer100gSnapshot, item));
            decimal totalCarbs = shoppingListHistoryItems.Sum(item =>
                CalculateTotalNutritionValue(item.CarbohydratesPer100gSnapshot, item));

            return $"{Math.Round(totalCalories, 0)} kcal  ·  " +
                   $"P {FormatMacro(totalProteins)}  ·  " +
                   $"F {FormatMacro(totalFats)}  ·  " +
                   $"C {FormatMacro(totalCarbs)}";
        }

        // calculate calories for one product package
        private static int? CalculatePackageCalories(ShoppingListHistoryItemModel item)
        {
            if (!item.CaloriesPer100gSnapshot.HasValue)
                return null;

            // calculate package size in 100g units and package calories
            decimal packageSizeIn100g = GetPackageSizeIn100g(item);
            decimal packageCalories = item.CaloriesPer100gSnapshot.Value * packageSizeIn100g;

            return Convert.ToInt32(Math.Round(packageCalories, 0));
        }

        // calculate total nutrition value for all product quantities
        private static decimal CalculateTotalNutritionValue(decimal? valuePer100g,
            ShoppingListHistoryItemModel item)
        {
            if (!valuePer100g.HasValue)
                return 0;

            // calculate package size in 100g
            decimal packageSizeIn100g = GetPackageSizeIn100g(item);

            // calculate total nutrition value
            return valuePer100g.Value * packageSizeIn100g * item.Quantity;
        }

        // calculate package size in 100g/100ml units
        private static decimal GetPackageSizeIn100g(ShoppingListHistoryItemModel item)
        {
            decimal packageSize = item.PackageSizeSnapshot <= 0 ? 1 : item.PackageSizeSnapshot;

            // convert package size to 100g/100ml units
            return item.UnitSnapshot switch
            {
                ProductUnit.Kilogram => packageSize * 10,
                ProductUnit.Liter => packageSize * 10,
                ProductUnit.Gram => packageSize / 100,
                ProductUnit.Milliliter => packageSize / 100,
                _ => packageSize / 100
            };
        }

        // format table header cell
        private static IContainer HeaderCell(IContainer container) =>
            container.Background(SmartCartGreen).Border(0.5f).BorderColor(BorderColor)
                .Padding(7).DefaultTextStyle(text => text.FontColor(Colors.White).Bold());

        // format regular table cell
        private static IContainer Cell(IContainer container) =>
            container.Border(0.5f).BorderColor(BorderColor).Padding(7).MinHeight(64);

        // format product table cell
        private static IContainer ProductCell(IContainer container) =>
            container.Border(0.5f).BorderColor(BorderColor).Padding(7).MinHeight(64);

        // format footer cell
        private static IContainer FooterCell(IContainer container) =>
            container.Border(0.5f).BorderColor(BorderColor).Background(LightGray).Padding(8);

        // format footer total cell
        private static IContainer FooterTotalCell(IContainer container) =>
            container.Border(0.5f).BorderColor(BorderColor).Background(LightGray).Padding(8);

        // format category enum for display
        private static string FormatCategory(Categories category)
        {
            // return readable category name
            return category switch
            {
                Categories.DryGoods => "Dry Goods",
                Categories.MeatSea => "Meat Sea",
                _ => category.ToString()
            };
        }

        // format package size with product unit
        private static string FormatPackageSize(decimal packageSize, ProductUnit unit)
        {
            // format package size value
            string sizeValue = packageSize.ToString("0.##", CultureInfo.InvariantCulture);

            return unit switch
            {
                ProductUnit.Gram => $"{sizeValue} g",
                ProductUnit.Kilogram => $"{sizeValue} kg",
                ProductUnit.Milliliter => $"{sizeValue} ml",
                ProductUnit.Liter => $"{sizeValue} l",
                ProductUnit.Pack => $"{sizeValue} pack",
                ProductUnit.Bottle => $"{sizeValue} bottle",
                ProductUnit.Box => $"{sizeValue} box",
                _ => $"{sizeValue} pcs"
            };
        }

        // format macro value
        private static string FormatMacro(decimal value) =>
            $"{value.ToString("0.#", CultureInfo.InvariantCulture)}g";

        // format product price
        private static string FormatPrice(decimal price) =>
            $"{price.ToString("0.00", CultureInfo.InvariantCulture)} ₴";

        // format discount percent
        private static string FormatPercent(decimal percent) =>
            percent.ToString("0.#", CultureInfo.InvariantCulture) + "%";
    }
}
