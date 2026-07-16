using System;

namespace SmartCart.Models
{
    public class ShoppingListHistoryItemModel
    {
        public string ID { get; set; } // shopping list history item ID

        public string UserID { get; set; } // user who owns shopping list history item

        public string ProductID { get; set; } // original product ID
        public string ProductNameSnapshot { get; set; } // product name at history save moment

        public string ProductImageSnapshot { get; set; } // product image path at save moment

        public string MarketID { get; set; } // original market ID
        public string MarketNameSnapshot { get; set; } // market name at history save moment

        public int Quantity { get; set; } // shopping list item quantity

        public decimal RegularUnitPriceSnapshot { get; set; } // regular product price before discount
        public decimal UnitPriceSnapshot { get; set; } // product price at history save moment
        public decimal TotalPriceSnapshot { get; set; } // total price at history save moment
        public bool HasDiscountSnapshot { get; set; } // discount flag at save moment
        public decimal DiscountPercentSnapshot { get; set; } // discount percent at save moment

        public Categories CategorySnapshot { get; set; } // product category at history save moment

        public ProductUnit UnitSnapshot { get; set; } // product unit at history save moment
        public decimal PackageSizeSnapshot { get; set; } // product package size at history save moment

        public int? CaloriesPer100gSnapshot { get; set; } // calories at history save moment
        public decimal? ProteinsPer100gSnapshot { get; set; } // proteins at save moment
        public decimal? FatsPer100gSnapshot { get; set; } // fats at save moment
        public decimal? CarbohydratesPer100gSnapshot { get; set; } // carbohydrates at save moment

        public string Note { get; set; } // optional shopping list item note

        public DateTime SavedAt { get; set; } // date when item was added to history

        // default constructor
        public ShoppingListHistoryItemModel()
        {
            ID = string.Empty;

            UserID = string.Empty;

            ProductID = string.Empty;
            ProductNameSnapshot = string.Empty;

            ProductImageSnapshot = string.Empty;

            MarketID = string.Empty;
            MarketNameSnapshot = string.Empty;

            Quantity = 1;

            RegularUnitPriceSnapshot = 0;
            UnitPriceSnapshot = 0;
            TotalPriceSnapshot = 0;
            HasDiscountSnapshot = false;
            DiscountPercentSnapshot = 0;

            CategorySnapshot = Categories.Produce;

            UnitSnapshot = ProductUnit.Piece;
            PackageSizeSnapshot = 1;

            CaloriesPer100gSnapshot = null;
            ProteinsPer100gSnapshot = null;
            FatsPer100gSnapshot = null;
            CarbohydratesPer100gSnapshot = null;

            Note = string.Empty;

            SavedAt = DateTime.Now;
        }

        // constructor with product, market and shopping list item data
        public ShoppingListHistoryItemModel(string userID, ProductModel product, MarketModel market,
            ShoppingListItemModel shoppingListItem, DateTime? savedAt = null)
            : this()
        {
            ID = GenerateID();

            UserID = userID ?? string.Empty;

            ProductID = product?.ID ?? string.Empty;
            ProductNameSnapshot = product?.Name ?? string.Empty;

            ProductImageSnapshot = product?.Image ?? string.Empty;

            MarketID = product?.MarketID ?? string.Empty;
            MarketNameSnapshot = market?.Name ?? string.Empty;

            Quantity = shoppingListItem?.Quantity ?? 1;

            decimal regularPrice = product?.Price ?? 0;
            decimal actualPrice = product?.GetActualPrice() ?? 0;

            RegularUnitPriceSnapshot = regularPrice;
            UnitPriceSnapshot = actualPrice;
            TotalPriceSnapshot = actualPrice * Quantity;

            HasDiscountSnapshot = product?.IsDiscountActive() ?? false;
            DiscountPercentSnapshot = HasDiscountSnapshot ? product?.DiscountPercent ?? 0 : 0;

            CategorySnapshot = product != null ? product.Category : Categories.Produce;

            UnitSnapshot = product != null ? product.Unit : ProductUnit.Piece;
            PackageSizeSnapshot = product != null ? product.PackageSize : 1;

            CaloriesPer100gSnapshot = product?.CaloriesPer100g;
            ProteinsPer100gSnapshot = product?.ProteinsPer100g;
            FatsPer100gSnapshot = product?.FatsPer100g;
            CarbohydratesPer100gSnapshot = product?.CarbohydratesPer100g;

            Note = shoppingListItem?.Note ?? string.Empty;

            SavedAt = savedAt ?? DateTime.Now;

            Normalize();
        }

        // full constructor
        public ShoppingListHistoryItemModel(string id, string userID, string productID, string productNameSnapshot,
            string productImageSnapshot, string marketID, string marketNameSnapshot, int quantity,
            decimal regularUnitPriceSnapshot, decimal unitPriceSnapshot, decimal totalPriceSnapshot,
            bool hasDiscountSnapshot, decimal discountPercentSnapshot, Categories categorySnapshot,
            ProductUnit unitSnapshot, decimal packageSizeSnapshot, int? caloriesPer100gSnapshot,
            int? proteinsPer100gSnapshot, int? fatsPer100gSnapshot, int? carbohydratesPer100gSnapshot,
            string note, DateTime savedAt)
        {
            ID = string.IsNullOrWhiteSpace(id) ? GenerateID() : id;

            UserID = userID ?? string.Empty;

            ProductID = productID ?? string.Empty;
            ProductNameSnapshot = productNameSnapshot ?? string.Empty;

            ProductImageSnapshot = productImageSnapshot ?? string.Empty;

            MarketID = marketID ?? string.Empty;
            MarketNameSnapshot = marketNameSnapshot ?? string.Empty;

            Quantity = quantity < 1 ? 1 : quantity;

            RegularUnitPriceSnapshot = regularUnitPriceSnapshot < 0 ? 0 : regularUnitPriceSnapshot;
            UnitPriceSnapshot = unitPriceSnapshot < 0 ? 0 : unitPriceSnapshot;
            TotalPriceSnapshot = totalPriceSnapshot < 0 ? 0 : totalPriceSnapshot;
            HasDiscountSnapshot = hasDiscountSnapshot;
            DiscountPercentSnapshot = discountPercentSnapshot < 0 ? 0 : discountPercentSnapshot;

            CategorySnapshot = categorySnapshot;

            UnitSnapshot = unitSnapshot;
            PackageSizeSnapshot = packageSizeSnapshot <= 0 ? 1 : packageSizeSnapshot;

            CaloriesPer100gSnapshot = caloriesPer100gSnapshot;
            ProteinsPer100gSnapshot = proteinsPer100gSnapshot;
            FatsPer100gSnapshot = fatsPer100gSnapshot;
            CarbohydratesPer100gSnapshot = carbohydratesPer100gSnapshot;

            Note = note ?? string.Empty;

            SavedAt = savedAt == default ? DateTime.Now : savedAt;
        }

        // normalize shopping list history item after loading from database
        public void Normalize()
        {
            ID ??= string.Empty;

            UserID ??= string.Empty;

            ProductID ??= string.Empty;
            ProductNameSnapshot ??= string.Empty;

            ProductImageSnapshot ??= string.Empty;

            MarketID ??= string.Empty;
            MarketNameSnapshot ??= string.Empty;

            if (Quantity < 1)
                Quantity = 1;

            if (RegularUnitPriceSnapshot < 0)
                RegularUnitPriceSnapshot = 0;

            if (UnitPriceSnapshot < 0)
                UnitPriceSnapshot = 0;

            if (TotalPriceSnapshot < 0)
                TotalPriceSnapshot = 0;

            if (DiscountPercentSnapshot < 0)
                DiscountPercentSnapshot = 0;

            if (!HasDiscountSnapshot)
                DiscountPercentSnapshot = 0;

            if (PackageSizeSnapshot <= 0)
                PackageSizeSnapshot = 1;

            Note ??= string.Empty;

            if (SavedAt == default)
                SavedAt = DateTime.Now;
        }

        // recalculate total price from unit price and quantity
        public void RecalculateTotalPrice()
        {
            if (Quantity < 1)
                Quantity = 1;

            if (UnitPriceSnapshot < 0)
                UnitPriceSnapshot = 0;

            TotalPriceSnapshot = UnitPriceSnapshot * Quantity;
        }

        // generate unique shopping list history item ID
        private static string GenerateID() => Guid.NewGuid().ToString("N").Substring(0, 16).ToUpperInvariant();
    }
}
