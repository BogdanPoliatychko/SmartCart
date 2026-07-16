using FontAwesome.Sharp;
using SmartCart.Helpers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SmartCart
{
    public partial class MainWindow
    {
        // change icon size of FontAwesome.Sharp.IconButton to fix scaling issue
        private void ChangeAllIconButtonsIconSize()
        {
            List<IconButton> iconButtons = ControlHelper.FindControlsOfType<IconButton>(
                Controls, "flowLayoutPanelMarketsDisplay", "flowLayoutPanelProductsDisplay");

            IconButtonHelper.ApplyAllIconsSize(iconButtons, DeviceDpi, 26);

            IconButton searchButton = iconButtons.FirstOrDefault(button => button.Name == "iconButtonSearch");
            IconButtonHelper.ApplyIconSize(searchButton, DeviceDpi, 27);

            IconButton marketScopeButton = iconButtons.FirstOrDefault(button => 
                button.Name == "iconButtonProductMarketScope");
            IconButtonHelper.ApplyIconSize(marketScopeButton, DeviceDpi, 30);

            IconButton clearShoppingListButton = iconButtons.FirstOrDefault(button =>
               button.Name == "iconButtonClearShoppingList");
            IconButtonHelper.ApplyIconSize(clearShoppingListButton, DeviceDpi, 23);
        }

        // fit selected market button width to its text
        private void FitSelectedMarketButtonWidth()
        {
            const int minWidth = 55, maxWidth = 438;
            const int iconTextSpacing = 7;
            const int extraPadding = 37;

            string buttonText = iconButtonSelectedMarket.Text?.Trim() ?? string.Empty;

            // calculate text width using current button font
            Size textSize = TextRenderer.MeasureText(buttonText, iconButtonSelectedMarket.Font, Size.Empty,
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);

            // calculate icon width if button has icon
            int iconWidth = iconButtonSelectedMarket.IconChar == IconChar.None
                ? 0 : iconButtonSelectedMarket.IconSize + iconTextSpacing;

            // calculate required button width
            int calculatedWidth = textSize.Width + iconWidth +
                iconButtonSelectedMarket.Padding.Left + iconButtonSelectedMarket.Padding.Right +
                extraPadding;

            // limit button width between minimum and maximum values
            iconButtonSelectedMarket.Width = Math.Max(minWidth, Math.Min(maxWidth, calculatedWidth));
        }

        // handle DPI change when moving window between monitors
        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);

            ChangeAllIconButtonsIconSize();

            if (currentOpenedForm is ProductView productView)
                productView.RefreshProductsGridLayout();

            if (currentOpenedForm is ShoppingListView shoppingListView)
                shoppingListView.PrepareShoppingListLayoutForFullSearchResult();

            RefreshProductMarketScopeButton();
        }
    }
}
