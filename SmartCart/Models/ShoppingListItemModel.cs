using System;

namespace SmartCart.Models
{
    public class ShoppingListItemModel
    {
        public string ID { get; set; } // shopping list item ID
        public string ProductID { get; set; } // product ID in shopping list

        public int Quantity { get; set; } // product quantity

        public bool IsChecked { get; set; } // bought / selected flag
        public string Note { get; set; } // optional user note

        public DateTime AddedAt { get; set; } // item added date
        public DateTime UpdatedAt { get; set; } // item last update date

        // default constructor
        public ShoppingListItemModel()
        {
            ID = string.Empty;
            ProductID = string.Empty;

            Quantity = 1;

            IsChecked = false;
            Note = string.Empty;

            AddedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
        }

        // constructor with generated ID
        public ShoppingListItemModel(string productID, int quantity)
            : this(GenerateID(), productID, quantity, false, string.Empty, DateTime.Now, DateTime.Now) { }

        // constructor with custom ID
        public ShoppingListItemModel(string id, string productID, int quantity)
            : this(id, productID, quantity, false, string.Empty, DateTime.Now, DateTime.Now) { }

        // constructor with full shopping list item data
        public ShoppingListItemModel(string id, string productID, int quantity, bool isChecked, string note,
            DateTime addedAt, DateTime updatedAt)
        {
            ID = string.IsNullOrWhiteSpace(id) ? GenerateID() : id;
            ProductID = productID ?? string.Empty;

            Quantity = quantity < 1 ? 1 : quantity;

            IsChecked = isChecked;
            Note = note ?? string.Empty;

            AddedAt = addedAt == default ? DateTime.Now : addedAt;
            UpdatedAt = updatedAt == default ? DateTime.Now : updatedAt;
        }

        // normalize shopping list item data after loading from database
        public void Normalize()
        {
            ID ??= string.Empty;
            ProductID ??= string.Empty;
            Note ??= string.Empty;

            if (Quantity < 1)
                Quantity = 1;

            if (AddedAt == default)
                AddedAt = DateTime.Now;

            if (UpdatedAt == default)
                UpdatedAt = DateTime.Now;
        }

        // update item quantity and modification date
        public void ChangeQuantity(int quantity)
        {
            Quantity = quantity < 1 ? 1 : quantity;
            UpdatedAt = DateTime.Now;
        }

        // increase item quantity by one
        public void IncreaseQuantity()
        {
            Quantity++;
            UpdatedAt = DateTime.Now;
        }

        // update item checked state
        public void ChangeCheckedState(bool isChecked)
        {
            IsChecked = isChecked;
            UpdatedAt = DateTime.Now;
        }

        // update item note
        public void ChangeNote(string note)
        {
            Note = note ?? string.Empty;
            UpdatedAt = DateTime.Now;
        }

        // generate unique shopping list item ID
        private static string GenerateID() => Guid.NewGuid().ToString("N").Substring(0, 16).ToUpperInvariant();
    }
}
