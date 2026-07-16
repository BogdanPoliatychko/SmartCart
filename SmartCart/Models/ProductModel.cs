using System;

namespace SmartCart.Models
{
    public class ProductModel
    {
        public string ID { get; set; } // product ID

        public string MarketID { get; set; } // market ID that owns this product

        public string Name { get; set; } // product name
        public string Description { get; set; } // product description

        public decimal Price { get; set; } // current product price
        public decimal? OldPrice { get; set; } // old product price before discount

        public bool HasDiscount { get; set; } // discount flag
        public decimal DiscountPercent { get; set; } // discount percent
        public DateTime? DiscountStartDate { get; set; } // discount start date
        public DateTime? DiscountEndDate { get; set; } // discount end date

        public string Image { get; set; } // product image file name
        public Categories Category { get; set; } // product category

        public ProductUnit Unit { get; set; } // product measurement unit
        public decimal PackageSize { get; set; } // product package size

        public int? CaloriesPer100g { get; set; } // calories per 100g
        public decimal? ProteinsPer100g { get; set; } // proteins per 100g
        public decimal? FatsPer100g { get; set; } // fats per 100g
        public decimal? CarbohydratesPer100g { get; set; } // carbohydrates per 100g

        public bool IsAvailable { get; set; } // product availability flag
        public int StockQuantity { get; set; } // current stock quantity
        public int MinimumStockQuantity { get; set; } // minimum stock quantity before warning

        public ProductStatus Status { get; set; } // product status

        public DateTime CreatedAt { get; set; } // product creation date
        public DateTime UpdatedAt { get; set; } // product last update date

        public bool IsDeleted { get; set; } // soft delete flag

        // default constructor
        public ProductModel()
        {
            ID = string.Empty;

            MarketID = string.Empty;

            Name = string.Empty;
            Description = string.Empty;

            Price = 0;
            OldPrice = null;

            HasDiscount = false;
            DiscountPercent = 0;
            DiscountStartDate = null;
            DiscountEndDate = null;

            Image = string.Empty;
            Category = Categories.Produce;

            Unit = ProductUnit.Piece;
            PackageSize = 1;

            CaloriesPer100g = null;
            ProteinsPer100g = null;
            FatsPer100g = null;
            CarbohydratesPer100g = null;

            IsAvailable = true;
            StockQuantity = 0;
            MinimumStockQuantity = 0;

            Status = ProductStatus.Active;

            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;

            IsDeleted = false;
        }

        // constructor with double price and generated ID
        public ProductModel(string marketID, string name, double price, string image, Categories category)
            : this(marketID, name, Convert.ToDecimal(price), image, category) { }

        // constructor with decimal price and generated ID
        public ProductModel(string marketID, string name, decimal price, string image, Categories category)
            : this(GenerateID(), marketID, name, string.Empty, price, null, false, 0, null, null, image, category,
                  ProductUnit.Piece, 1, null, null, null, null, true, 0, 0, ProductStatus.Active, 
                  DateTime.Now, DateTime.Now, false) { }

        // constructor with double price and custom ID
        public ProductModel(string id, string marketID, string name, double price, string image, Categories category)
            : this(id, marketID, name, Convert.ToDecimal(price), image, category) { }

        // constructor with decimal price and custom ID
        public ProductModel(string id, string marketID, string name, decimal price, string image, Categories category)
            : this(id, marketID, name, string.Empty, price, null, false, 0, null, null, image, category,
                  ProductUnit.Piece, 1, null, null, null, null, true, 0, 0, ProductStatus.Active,
                  DateTime.Now, DateTime.Now, false) { }

        // constructor with full product data
        public ProductModel(string id, string marketID, string name, string description, decimal price,
            decimal? oldPrice, bool hasDiscount, decimal discountPercent, DateTime? discountStartDate, 
            DateTime? discountEndDate, string image, Categories category, ProductUnit unit, decimal packageSize,
            int? caloriesPer100g, decimal? proteinsPer100g, decimal? fatsPer100g, decimal? carbohydratesPer100g,
            bool isAvailable, int stockQuantity, int minimumStockQuantity, ProductStatus status,
            DateTime createdAt, DateTime updatedAt, bool isDeleted)
        {
            ID = string.IsNullOrWhiteSpace(id) ? GenerateID() : id;

            MarketID = marketID ?? string.Empty;

            Name = name ?? string.Empty;
            Description = description ?? string.Empty;

            Price = price;
            OldPrice = oldPrice;

            HasDiscount = hasDiscount;
            DiscountPercent = discountPercent;
            DiscountStartDate = discountStartDate;
            DiscountEndDate = discountEndDate;

            Image = image ?? string.Empty;
            Category = category;

            Unit = unit;
            PackageSize = packageSize <= 0 ? 1 : packageSize;

            CaloriesPer100g = caloriesPer100g;
            ProteinsPer100g = proteinsPer100g;
            FatsPer100g = fatsPer100g;
            CarbohydratesPer100g = carbohydratesPer100g;

            IsAvailable = isAvailable;
            StockQuantity = stockQuantity;
            MinimumStockQuantity = minimumStockQuantity;

            Status = status;

            CreatedAt = createdAt == default ? DateTime.Now : createdAt;
            UpdatedAt = updatedAt == default ? DateTime.Now : updatedAt;

            IsDeleted = isDeleted;
        }

        // normalize product data after loading from database
        public void Normalize()
        {
            ID ??= string.Empty;

            MarketID ??= string.Empty;

            Name ??= string.Empty;
            Description ??= string.Empty;

            Image ??= string.Empty;

            // set default package size if value is invalid
            if (PackageSize <= 0)
                PackageSize = 1;

            // set creation date if it was not loaded
            if (CreatedAt == default)
                CreatedAt = DateTime.Now;

            // set update date if it was not loaded
            if (UpdatedAt == default)
                UpdatedAt = DateTime.Now;
        }

        // check if product discount is currently active
        public bool IsDiscountActive()
        {
            // return false if discount is disabled
            if (!HasDiscount)
                return false;

            // return false if discount percent is invalid
            if (DiscountPercent <= 0)
                return false;

            DateTime now = DateTime.Now;

            // return false if discount has not started yet
            if (DiscountStartDate.HasValue && now < DiscountStartDate.Value)
                return false;

            // return false if discount has already ended
            if (DiscountEndDate.HasValue && now > DiscountEndDate.Value)
                return false;

            return true;
        }

        // get actual product price with discount
        public decimal GetActualPrice()
        {
            // return regular price if discount is not active
            if (!IsDiscountActive())
                return Price;

            // calculate discount value
            decimal discountValue = Price * DiscountPercent / 100;

            // return discounted price
            return Price - discountValue;
        }

        // check if price is valid
        public bool IsValidPrice(decimal price)
        {
            if (price < 0)
                return false;

            return true;
        }

        // check if product stock is running out
        public bool IsRunningOut()
        {
            return IsAvailable && StockQuantity > 0 && MinimumStockQuantity > 0 &&
                   StockQuantity <= MinimumStockQuantity;
        }

        // check if product should be visible for customers
        public bool IsVisibleForCustomers() => !IsDeleted && Status == ProductStatus.Active && IsAvailable;

        // generate unique product ID
        private static string GenerateID() => Guid.NewGuid().ToString("N").Substring(0, 16).ToUpperInvariant();
    }
}
