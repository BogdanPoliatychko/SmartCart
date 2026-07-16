using SmartCart.Models;
using System.Collections.Generic;
using System.Linq;

namespace SmartCart.Helpers
{
    public static class ShoppingListCalculator
    {
        // calculate total price using shopping list items and products
        public static decimal CalculateShoppingListTotalPrice(List<ShoppingListItemModel> shoppingListItems,
            List<ProductModel> products)
        {
            if (shoppingListItems == null || products == null)
                return 0;

            decimal totalPrice = 0;

            // go through all shopping list items
            foreach (ShoppingListItemModel shoppingListItem in shoppingListItems)
            {
                ProductModel product = products.FirstOrDefault(p =>
                    p.ID == shoppingListItem.ProductID);

                if (product == null)
                    continue;

                // add product total price to shopping list total price
                totalPrice += product.GetActualPrice() * shoppingListItem.Quantity;
            }

            return totalPrice;
        }
    }
}
