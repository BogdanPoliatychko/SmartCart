using SmartCart.Components;
using SmartCart.Models;
using SmartCart.ViewModels;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SmartCart
{
    public partial class MainWindow
    {
        private SortTarget currentSortTarget = SortTarget.None; // current selected sorting target

        // selected product sorting option
        private ProductSortOption selectedProductSortOption = ProductSortOption.Default;
        // selected market sorting option
        private MarketSortOption selectedMarketSortOption = MarketSortOption.Default;
        // selected shopping list sorting options
        private ShoppingListSortOption selectedShoppingListSortOption = ShoppingListSortOption.Default;

        private bool isSortComboBoxUpdating; // is sort ComboBox updating from code
        // should reopen sort ComboBox after separator click
        private bool shouldReopenSortComboBoxAfterSeparatorClick;

        private bool isDefaultSortComboBoxLayoutSaved; // is default sort ComboBox layout saved
        private int defaultSortComboBoxRightMargin; // default right margin of sort ComboBox panel
        private int defaultSortComboBoxTop; // default top position of sort ComboBox panel
        private int defaultSortComboBoxWidth; // default sort ComboBox panel width
        private AnchorStyles defaultSortComboBoxAnchor; // default sort ComboBox anchor

        private const int marketsSortComboBoxWidth = 224; // market sort ComboBox width
        private const int productsSortComboBoxWidth = 240; // product sort ComboBox width
        private const int shoppingListSortComboBoxWidth = 301; // shopping list sort ComboBox width

        // sorting ComboBox item model
        private class SortComboBoxItem
        {
            public string Text { get; set; } = string.Empty; // displayed item text
            public object Value { get; set; } // item value
            public bool IsSeparator { get; set; } // is item separator

            // return displayed item text
            public override string ToString() { return Text; }
        }

        // create sorting ComboBox item
        private SortComboBoxItem CreateSortItem(string text, object value)
        {
            return new SortComboBoxItem
            {
                Text = text,
                Value = value,
                IsSeparator = false
            };
        }

        // create sorting ComboBox separator item
        private SortComboBoxItem CreateSortSeparator()
        {
            return new SortComboBoxItem
            {
                Text = GetSortComboBoxSeparatorText(),
                Value = null,
                IsSeparator = true
            };
        }

        // sorting target type
        private enum SortTarget
        {
            None,
            Markets,
            Products,
            ShoppingList
        }

        // market sorting options
        private enum MarketSortOption
        {
            Default,
            MarketName,

            Rating
        }

        // product sorting options
        private enum ProductSortOption
        {
            Default,
            ProductName,
            MarketName,

            CheapFirst,
            ExpensiveFirst,
            DiscountedFirst,

            LowCalories,
            HighProtein,
            LowFat,
            LowCarbs
        }

        // shopping list sorting options
        public enum ShoppingListSortOption
        {
            Default,
            ProductName,
            MarketName,

            CheapFirst,
            TotalCheapFirst,
            ExpensiveFirst,
            TotalExpensiveFirst,
            DiscountedFirst,
            QuantityHighFirst,

            LowCalories,
            HighProtein,
            LowFat,
            LowCarbs
        }

        // configure sorting combo box
        private void ConfigureSortComboBox()
        {
            SaveDefaultSortComboBoxLayout();

            panelBorderlessComboBoxSort.Visible = false;
        }

        // open sort combo box when user clicks panel
        private void PanelBorderlessComboBoxSort_MouseDown(object sender, MouseEventArgs e)
        {
            if (!panelBorderlessComboBoxSort.Visible)
                return;

            borderlessComboBoxSort.Focus();
            borderlessComboBoxSort.DroppedDown = true;
        }

        // hide sort combo box
        private void HideSortComboBox()
        {
            isSortComboBoxUpdating = true;

            currentSortTarget = SortTarget.None;

            borderlessComboBoxSort.DroppedDown = false;
            borderlessComboBoxSort.Items.Clear();

            panelBorderlessComboBoxSort.Visible = false;

            isSortComboBoxUpdating = false;
        }

        // product sorting combo box option changed
        private void BorderlessComboBoxSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (borderlessComboBoxSort.SelectedItem is SortComboBoxItem selectedItem &&
                selectedItem.IsSeparator)
            {
                shouldReopenSortComboBoxAfterSeparatorClick = true;

                int previousSelectedIndex = GetCurrentSortComboBoxSelectedIndex();

                isSortComboBoxUpdating = true;

                try
                {
                    if (previousSelectedIndex >= 0 &&
                        previousSelectedIndex < borderlessComboBoxSort.Items.Count)
                        borderlessComboBoxSort.SelectedIndex = previousSelectedIndex;
                }
                finally { isSortComboBoxUpdating = false; }

                // reopen sorting combo box if clicked on separator
                BeginInvoke(new Action(() =>
                {
                    if (!shouldReopenSortComboBoxAfterSeparatorClick)
                        return;

                    shouldReopenSortComboBoxAfterSeparatorClick = false;

                    if (!panelBorderlessComboBoxSort.Visible)
                        return;

                    borderlessComboBoxSort.Focus();
                    borderlessComboBoxSort.DroppedDown = true;
                }));

                return;
            }

            if (isSortComboBoxUpdating)
                return;

            if (borderlessComboBoxSort.SelectedIndex < 0)
                return;

            ApplySelectedSorting();
        }

        // get current selected sort ComboBox item index
        private int GetCurrentSortComboBoxSelectedIndex()
        {
            for (int i = 0; i < borderlessComboBoxSort.Items.Count; i++)
            {
                // skip invalid items and separators
                if (!(borderlessComboBoxSort.Items[i] is SortComboBoxItem item) || item.IsSeparator)
                    continue;

                // return index of selected product sorting option
                if (currentSortTarget == SortTarget.Products &&
                    item.Value is ProductSortOption productSortOption &&
                    productSortOption == selectedProductSortOption)
                    return i;

                // return index of selected market sorting option
                if (currentSortTarget == SortTarget.Markets &&
                    item.Value is MarketSortOption marketSortOption &&
                    marketSortOption == selectedMarketSortOption)
                    return i;

                // return index of selected shopping list sorting option
                if (currentSortTarget == SortTarget.ShoppingList &&
                    item.Value is ShoppingListSortOption shoppingListSortOption &&
                    shoppingListSortOption == selectedShoppingListSortOption)
                    return i;
            }

            return 0;
        }

        // apply selected sorting depending on current target
        private void ApplySelectedSorting()
        {
            switch (currentSortTarget)
            {
                // save selected market sort option
                case SortTarget.Markets:
                    if (borderlessComboBoxSort.SelectedItem is SortComboBoxItem selectedMarketItem
                        && selectedMarketItem.Value is MarketSortOption marketSortOption)
                        selectedMarketSortOption = marketSortOption;
                    ApplySelectedMarketSorting();
                    ReapplyMarketSearchAfterSorting();
                    break;

                // save selected product sort option
                case SortTarget.Products:
                    if (borderlessComboBoxSort.SelectedItem is SortComboBoxItem selectedProductItem
                        && selectedProductItem.Value is ProductSortOption productSortOption)
                        selectedProductSortOption = productSortOption;
                    ApplySelectedProductSorting();
                    break;

                // save selected shopping list sort option
                case SortTarget.ShoppingList:
                    if (borderlessComboBoxSort.SelectedItem is SortComboBoxItem selectedShoppingListItem
                        && selectedShoppingListItem.Value is ShoppingListSortOption shoppingListSortOption)
                        selectedShoppingListSortOption = shoppingListSortOption;
                    ApplySelectedShoppingListSorting();
                    break;
            }
        }

        // show or hide product sorting combo box
        private void SetProductSortComboBoxVisible(bool isVisible)
        {
            if (panelBorderlessComboBoxSort == null)
                return;

            panelBorderlessComboBoxSort.Visible = isVisible;

            if (!isVisible && borderlessComboBoxSort != null)
                borderlessComboBoxSort.DroppedDown = false;

            if (isVisible)
                panelBorderlessComboBoxSort.BringToFront();
        }

        // show market sort combo box
        private void ShowMarketSortComboBox()
        {
            BeginSortComboBoxRebuild();

            RestoreDefaultSortComboBoxLayout();

            SetMarketSortComboBoxWidth();

            currentSortTarget = SortTarget.Markets;

            // set market sorting options
            borderlessComboBoxSort.Items.Clear();
            borderlessComboBoxSort.Items.Add(CreateSortItem("Default",  MarketSortOption.Default));
            borderlessComboBoxSort.Items.Add(CreateSortItem("Market name", MarketSortOption.MarketName));

            borderlessComboBoxSort.Items.Add(CreateSortSeparator());

            borderlessComboBoxSort.Items.Add(CreateSortItem("Rating", MarketSortOption.Rating));

            UpdateSortComboBoxDropDownHeight();

            borderlessComboBoxSort.SelectedIndex = GetCurrentSortComboBoxSelectedIndex();

            EndSortComboBoxRebuild();
        }

        // apply selected market sorting
        private void ApplySelectedMarketSorting()
        {
            if (!(currentOpenedForm is MarketView openedMarketView) || openedMarketView.IsDisposed)
                return;

            if (openedMarketView.markets == null || openedMarketView.markets.Count == 0)
                return;

            // find markets display panel
            if (!(panelDesktop.Controls.Find("flowLayoutPanelMarketsDisplay", true).FirstOrDefault() is
                FlowLayoutPanel flowLayoutPanelMarketsDisplay))
                return;

            // get markets sorted by selected sort option
            List<MarketModel> sortedMarkets = GetSortedMarkets(openedMarketView.markets).ToList();

            // get all market widgets from display panel
            List<MarketViewModel> marketWidgets = flowLayoutPanelMarketsDisplay.Controls
                .OfType<MarketViewModel>().ToList();

            flowLayoutPanelMarketsDisplay.SuspendLayout();

            int marketIndex = 0;

            foreach (MarketModel market in sortedMarkets)
            {
                MarketViewModel marketWidget = marketWidgets
                    .FirstOrDefault(widget => widget.MarketID == market.ID);

                if (marketWidget == null)
                    continue;

                // move market widgets to sorted position
                flowLayoutPanelMarketsDisplay.Controls.SetChildIndex(marketWidget, marketIndex);

                marketIndex++;
            }

            flowLayoutPanelMarketsDisplay.ResumeLayout(true);

            // refresh markets display layout after sorting
            openedMarketView.RefreshMarketsDisplayLayout();
        }

        // get markets sorted by selected option
        private IEnumerable<MarketModel> GetSortedMarkets(List<MarketModel> sourceMarkets)
        {
            MarketSortOption selectedSortOption = selectedMarketSortOption;

            // return markets sorted by selected option
            return selectedSortOption switch
            {
                // sort by market name alphabetically
                MarketSortOption.MarketName => sourceMarkets
                    .OrderBy(market => market.Name, StringComparer.CurrentCultureIgnoreCase)
                    .ThenBy(market => market.Rating),

                // sort by highest rating
                MarketSortOption.Rating => sourceMarkets
                    .OrderByDescending(market => market.Rating)
                    .ThenByDescending(market => market.RatingsCount)
                    .ThenBy(market => market.Name),

                _ => sourceMarkets,
            };
        }

        // show product sort combo box
        private void ShowProductSortComboBox()
        {
            BeginSortComboBoxRebuild();

            RestoreDefaultSortComboBoxLayout();

            SetProductSortComboBoxWidth();

            currentSortTarget = SortTarget.Products;

            // set product sorting options
            borderlessComboBoxSort.Items.Clear();
            borderlessComboBoxSort.Items.Add(CreateSortItem("Default", ProductSortOption.Default));
            borderlessComboBoxSort.Items.Add(CreateSortItem("Product name", ProductSortOption.ProductName));
            if (IsAllMarketsMode()) // show market sorting only in All Markets mode
                borderlessComboBoxSort.Items.Add(CreateSortItem("Market name", ProductSortOption.MarketName));
            else if (selectedProductSortOption == ProductSortOption.MarketName)
                selectedProductSortOption = ProductSortOption.Default;

            borderlessComboBoxSort.Items.Add(CreateSortSeparator());

            borderlessComboBoxSort.Items.Add(CreateSortItem("Cheap first", ProductSortOption.CheapFirst));
            borderlessComboBoxSort.Items.Add(CreateSortItem("Expensive first", ProductSortOption.ExpensiveFirst));
            borderlessComboBoxSort.Items.Add(CreateSortItem("With discount", ProductSortOption.DiscountedFirst));

            borderlessComboBoxSort.Items.Add(CreateSortSeparator());

            borderlessComboBoxSort.Items.Add(CreateSortItem("Low calories", ProductSortOption.LowCalories));
            borderlessComboBoxSort.Items.Add(CreateSortItem("High protein", ProductSortOption.HighProtein));
            borderlessComboBoxSort.Items.Add(CreateSortItem("Low fat", ProductSortOption.LowFat));
            borderlessComboBoxSort.Items.Add(CreateSortItem("Low carbs", ProductSortOption.LowCarbs));

            UpdateSortComboBoxDropDownHeight();

            borderlessComboBoxSort.SelectedIndex = GetCurrentSortComboBoxSelectedIndex();

            EndSortComboBoxRebuild();

            RefreshProductMarketScopeButton();
        }

        // apply selected product sorting
        private void ApplySelectedProductSorting()
        {
            // stop if current opened form is not ProductView or it is disposed
            if (!(currentOpenedForm is ProductView openedProductView) || openedProductView.IsDisposed)
                return;

            // stop if products list is missing or empty
            if (openedProductView.products == null || openedProductView.products.Count == 0)
                return;

            if (!(panelDesktop.Controls.Find("flowLayoutPanelProductsDisplay", true).FirstOrDefault() 
                is FlowLayoutPanel flowLayoutPanelProductsDisplay))
                return;

            // get products sorted by selected sort option
            List<ProductModel> sortedProducts = GetSortedProducts(
                openedProductView.products, openedProductView).ToList();

            flowLayoutPanelProductsDisplay.SuspendLayout();

            int productIndex = 0;

            // go through sorted products
            foreach (ProductModel product in sortedProducts)
            {
                // find widget that belongs to product from sorted
                ProductViewModel productWidget = flowLayoutPanelProductsDisplay.Controls
                    .OfType<ProductViewModel>().FirstOrDefault(widget => widget.ProductID == product.ID);

                // skip product if widget was not found
                if (productWidget == null)
                    continue;

                // move product widgets to sorted position
                flowLayoutPanelProductsDisplay.Controls.SetChildIndex(productWidget, productIndex);

                productIndex++;
            }

            flowLayoutPanelProductsDisplay.ResumeLayout(true);

            // refresh products display layout after sorting
            openedProductView.RefreshProductsDisplayLayout();
        }

        // get products sorted by selected option
        private IEnumerable<ProductModel> GetSortedProducts(List<ProductModel> sourceProducts,
            ProductView openedProductView)
        {
            ProductSortOption selectedSortOption = selectedProductSortOption;

            // return products sorted by selected option
            return selectedSortOption switch
            {
                // sort products from cheapest to most expensive
                ProductSortOption.CheapFirst => sourceProducts
                    .OrderBy(product => product.GetActualPrice())
                    .ThenBy(product => product.Name),

                // sort by product name alphabetically
                ProductSortOption.ProductName => sourceProducts
                    .OrderBy(product => product.Name, StringComparer.CurrentCultureIgnoreCase)
                    .ThenBy(product => product.GetActualPrice()),

                // sort by market name alphabetically
                ProductSortOption.MarketName => sourceProducts
                    .OrderBy(product => GetProductMarketName(product, openedProductView),
                        StringComparer.CurrentCultureIgnoreCase)
                    .ThenBy(product => product.Name, StringComparer.CurrentCultureIgnoreCase)
                    .ThenBy(product => product.GetActualPrice()),

                // sort products from most expensive to cheapest
                ProductSortOption.ExpensiveFirst => sourceProducts
                    .OrderByDescending(product => product.GetActualPrice())
                    .ThenBy(product => product.Name),

                // show discounted products first
                ProductSortOption.DiscountedFirst => sourceProducts
                    .OrderByDescending(product => product.IsDiscountActive())
                    .ThenByDescending(product => product.DiscountPercent)
                    .ThenBy(product => product.GetActualPrice())
                    .ThenBy(product => product.Name),

                // show low calories products first
                ProductSortOption.LowCalories => sourceProducts
                    .OrderBy(product => product.CaloriesPer100g)
                    .ThenBy(product => product.GetActualPrice())
                    .ThenBy(product => product.Name),

                // show high protein products first
                ProductSortOption.HighProtein => sourceProducts
                    .OrderByDescending(product => product.ProteinsPer100g)
                    .ThenBy(product => product.GetActualPrice())
                    .ThenBy(product => product.Name),

                // show low fat products first
                ProductSortOption.LowFat => sourceProducts
                    .OrderBy(product => product.FatsPer100g)
                    .ThenBy(product => product.GetActualPrice())
                    .ThenBy(product => product.Name),

                // show low carbs products first
                ProductSortOption.LowCarbs => sourceProducts
                    .OrderBy(product => product.CarbohydratesPer100g)
                    .ThenBy(product => product.GetActualPrice())
                    .ThenBy(product => product.Name),

                _ => sourceProducts,
            };
        }

        // get product market name by product market ID
        private string GetProductMarketName(ProductModel product, ProductView openedProductView)
        {
            if (product == null)
                return string.Empty;

            MarketModel market = openedProductView.markets?
                .FirstOrDefault(marketItem => marketItem.ID == product.MarketID);

            if (market == null || string.IsNullOrWhiteSpace(market.Name))
                return product.MarketID ?? string.Empty;

            return market.Name;
        }

        // show shopping list sort combo box
        private void ShowShoppingListSortComboBox()
        {
            BeginSortComboBoxRebuild();

            RestoreDefaultSortComboBoxLayout();
            SetShoppingListSortComboBoxWidth();
            AlignShoppingListSortComboBoxToClearButton();

            currentSortTarget = SortTarget.ShoppingList;

            // set shopping list sorting options
            borderlessComboBoxSort.Items.Clear();
            borderlessComboBoxSort.Items.Add(CreateSortItem("Default", ShoppingListSortOption.Default));
            borderlessComboBoxSort.Items.Add(CreateSortItem("Product name", ShoppingListSortOption.ProductName));
            borderlessComboBoxSort.Items.Add(CreateSortItem("Market name", ShoppingListSortOption.MarketName));

            borderlessComboBoxSort.Items.Add(CreateSortSeparator());

            borderlessComboBoxSort.Items.Add(CreateSortItem("Cheap first", ShoppingListSortOption.CheapFirst));
            borderlessComboBoxSort.Items.Add(CreateSortItem("Total cheap first", 
                ShoppingListSortOption.TotalCheapFirst));
            borderlessComboBoxSort.Items.Add(CreateSortItem("Expensive first", 
                ShoppingListSortOption.ExpensiveFirst));
            borderlessComboBoxSort.Items.Add(CreateSortItem("Total expensive first", 
                ShoppingListSortOption.TotalExpensiveFirst));
            borderlessComboBoxSort.Items.Add(CreateSortItem("With discount", 
                ShoppingListSortOption.DiscountedFirst));
            borderlessComboBoxSort.Items.Add(CreateSortItem("Quantity high first", 
                ShoppingListSortOption.QuantityHighFirst));

            borderlessComboBoxSort.Items.Add(CreateSortSeparator());

            borderlessComboBoxSort.Items.Add(CreateSortItem("Low calories", ShoppingListSortOption.LowCalories));
            borderlessComboBoxSort.Items.Add(CreateSortItem("High protein", ShoppingListSortOption.HighProtein));
            borderlessComboBoxSort.Items.Add(CreateSortItem("Low fat", ShoppingListSortOption.LowFat));
            borderlessComboBoxSort.Items.Add(CreateSortItem("Low carbs", ShoppingListSortOption.LowCarbs));

            UpdateSortComboBoxDropDownHeight();

            borderlessComboBoxSort.SelectedIndex = GetCurrentSortComboBoxSelectedIndex();

            EndSortComboBoxRebuild();

            iconButtonClearShoppingList.BringToFront();
        }

        // align shopping list sort combo box to the left of clear shopping list button
        private void AlignShoppingListSortComboBoxToClearButton()
        {
            if (panelBorderlessComboBoxSort == null || iconButtonClearShoppingList == null)
                return;

            if (panelBorderlessComboBoxSort.Parent == null || iconButtonClearShoppingList.Parent == null)
                return;

            const int marginBetweenSortAndClear = 18;

            // find clear shopping list button
            Point clearButtonLocation = panelBorderlessComboBoxSort.Parent.PointToClient(
                iconButtonClearShoppingList.Parent.PointToScreen(iconButtonClearShoppingList.Location));

            int comboBoxLeft = clearButtonLocation.X - panelBorderlessComboBoxSort.Width 
                - marginBetweenSortAndClear;

            int comboBoxTop = clearButtonLocation.Y 
                + (iconButtonClearShoppingList.Height - panelBorderlessComboBoxSort.Height) / 2;

            Point targetLocation = new Point(comboBoxLeft, comboBoxTop);

            // move shopping list sort combo box to the left of clear shopping list button
            if (panelBorderlessComboBoxSort.Location != targetLocation)
                panelBorderlessComboBoxSort.Location = targetLocation;

            panelBorderlessComboBoxSort.BringToFront();
            iconButtonClearShoppingList.BringToFront();
        }

        // align shopping list sort combo box after current layout pass
        private void QueueShoppingListSortComboBoxAlignment()
        {
            if (!IsHandleCreated || IsDisposed)
                return;

            BeginInvoke(new Action(() =>
            {
                if (IsDisposed)
                    return;

                AlignShoppingListSortComboBoxToClearButton();
            }));
        }

        // apply selected shopping list sorting
        private void ApplySelectedShoppingListSorting()
        {
            if (!(currentOpenedForm is ShoppingListView openedShoppingListView) ||
                openedShoppingListView.IsDisposed)
                return;

            if (!(panelDesktop.Controls.Find("flowLayoutPanelShoppingListItemsDisplay", true).FirstOrDefault() 
                is FlowLayoutPanel flowLayoutPanelShoppingListItemsDisplay))
                return;

            // get all shopping list item widgets from display panel
            List<ShoppingListItemViewModel> shoppingListItemWidgets =
                flowLayoutPanelShoppingListItemsDisplay.Controls .OfType<ShoppingListItemViewModel>().ToList();

            if (shoppingListItemWidgets.Count == 0)
                return;

            // get shopping list item widgets sorted by selected sort option
            List<ShoppingListItemViewModel> sortedShoppingListItemWidgets =
                GetSortedShoppingListItemWidgets(shoppingListItemWidgets, openedShoppingListView).ToList();
            
            flowLayoutPanelShoppingListItemsDisplay.SuspendLayout();

            // go through sorted shopping list item widgets
            for (int i = 0; i < sortedShoppingListItemWidgets.Count; i++)
                // move shopping list item widget to sorted position
                flowLayoutPanelShoppingListItemsDisplay.Controls
                    .SetChildIndex(sortedShoppingListItemWidgets[i], i);

            flowLayoutPanelShoppingListItemsDisplay.ResumeLayout(true);

            openedShoppingListView.RefreshShoppingListLayoutAfterSearch();
        }

        // get shopping list item widgets sorted by selected option
        private IEnumerable<ShoppingListItemViewModel> GetSortedShoppingListItemWidgets(
            List<ShoppingListItemViewModel> sourceShoppingListItemWidgets, 
            ShoppingListView openedShoppingListView)
        {
            ShoppingListSortOption selectedSortOption = selectedShoppingListSortOption;

            return selectedSortOption switch
            {
                // sort items from cheapest to most expensive by one product price
                ShoppingListSortOption.CheapFirst => sourceShoppingListItemWidgets
                    .OrderBy(widget => widget.Price)
                    .ThenBy(widget => widget.Title),

                // sort by product name alphabetically
                ShoppingListSortOption.ProductName => sourceShoppingListItemWidgets
                    .OrderBy(widget => widget.ProductName, StringComparer.CurrentCultureIgnoreCase)
                    .ThenBy(widget => widget.Price),

                // sort by market name alphabetically
                ShoppingListSortOption.MarketName => sourceShoppingListItemWidgets
                    .OrderBy(widget => widget.MarketName, StringComparer.CurrentCultureIgnoreCase)
                    .ThenBy(widget => widget.Title, StringComparer.CurrentCultureIgnoreCase)
                    .ThenBy(widget => widget.Price),

                // sort items from most expensive to cheapest by one product price
                ShoppingListSortOption.ExpensiveFirst => sourceShoppingListItemWidgets
                    .OrderByDescending(widget => widget.Price)
                    .ThenBy(widget => widget.Title),

                // sort items from cheapest to most expensive by total item price
                ShoppingListSortOption.TotalCheapFirst => sourceShoppingListItemWidgets
                    .OrderBy(widget => widget.TotalPrice)
                    .ThenBy(widget => widget.Title),

                // sort items from most expensive to cheapest by total item price
                ShoppingListSortOption.TotalExpensiveFirst => sourceShoppingListItemWidgets
                    .OrderByDescending(widget => widget.TotalPrice)
                    .ThenBy(widget => widget.Title),

                // show items with discount first
                ShoppingListSortOption.DiscountedFirst => sourceShoppingListItemWidgets
                    .OrderByDescending(widget => widget.IsDiscountActive)
                    .ThenByDescending(widget => widget.DiscountPercent)
                    .ThenBy(widget => widget.Price)
                    .ThenBy(widget => widget.Title),

                // show items with highest quantity first
                ShoppingListSortOption.QuantityHighFirst => sourceShoppingListItemWidgets
                    .OrderByDescending(widget => widget.Quantity)
                    .ThenBy(widget => widget.Title),

                // show low calories items first
                ShoppingListSortOption.LowCalories => sourceShoppingListItemWidgets
                    .OrderBy(widget => widget.CaloriesPer100g ?? int.MaxValue)
                    .ThenBy(widget => widget.Price)
                    .ThenBy(widget => widget.Title),

                // show high protein items first
                ShoppingListSortOption.HighProtein => sourceShoppingListItemWidgets
                    .OrderByDescending(widget => widget.ProteinsPer100g ?? 0)
                    .ThenBy(widget => widget.Price)
                    .ThenBy(widget => widget.Title),

                // show low fat items first
                ShoppingListSortOption.LowFat => sourceShoppingListItemWidgets
                    .OrderBy(widget => widget.FatsPer100g ?? decimal.MaxValue)
                    .ThenBy(widget => widget.Price)
                    .ThenBy(widget => widget.Title),

                // show low carbs items first
                ShoppingListSortOption.LowCarbs => sourceShoppingListItemWidgets
                    .OrderBy(widget => widget.CarbohydratesPer100g ?? decimal.MaxValue)
                    .ThenBy(widget => widget.Price)
                    .ThenBy(widget => widget.Title),

                // default shopping list order from current user data
                _ => sourceShoppingListItemWidgets
                    .OrderBy(widget => GetShoppingListItemOriginalIndex(widget, openedShoppingListView)),
            };
        }

        // set sort ComboBox panel width while keeping its right edge fixed
        private void SetSortComboBoxWidth(int targetWidth)
        {
            if (panelBorderlessComboBoxSort == null)
                return;

            if (targetWidth <= 0)
                return;

            int rightEdge = panelBorderlessComboBoxSort.Left + panelBorderlessComboBoxSort.Width;

            if (panelBorderlessComboBoxSort.Width != targetWidth)
                panelBorderlessComboBoxSort.Width = targetWidth;
            panelBorderlessComboBoxSort.Left = rightEdge - targetWidth;
        }

        // set market sort ComboBox width
        private void SetMarketSortComboBoxWidth() => SetSortComboBoxWidth(marketsSortComboBoxWidth);

        // set product sort ComboBox width
        private void SetProductSortComboBoxWidth() => SetSortComboBoxWidth(productsSortComboBoxWidth);

        // set shopping list sort ComboBox width
        private void SetShoppingListSortComboBoxWidth() => SetSortComboBoxWidth(shoppingListSortComboBoxWidth);

        // get original shopping list item index from current user shopping list
        private int GetShoppingListItemOriginalIndex(ShoppingListItemViewModel shoppingListItemWidget,
            ShoppingListView openedShoppingListView)
        {
            if (openedShoppingListView.currentUser?.ShoppingListItems == null)
                return int.MaxValue;

            int itemIndex = openedShoppingListView.currentUser.ShoppingListItems
                .FindIndex(item => item.ProductID == shoppingListItemWidget.ProductID);

            return itemIndex >= 0 ? itemIndex : int.MaxValue;
        }

        // save default sort ComboBox panel layout
        private void SaveDefaultSortComboBoxLayout()
        {
            if (isDefaultSortComboBoxLayoutSaved)
                return;

            if (panelBorderlessComboBoxSort == null ||
                panelBorderlessComboBoxSort.Parent == null)
                return;

            defaultSortComboBoxAnchor = panelBorderlessComboBoxSort.Anchor;
            defaultSortComboBoxTop = panelBorderlessComboBoxSort.Top;
            defaultSortComboBoxWidth = panelBorderlessComboBoxSort.Width;

            defaultSortComboBoxRightMargin = panelBorderlessComboBoxSort.Parent.ClientSize.Width -
                panelBorderlessComboBoxSort.Right;

            isDefaultSortComboBoxLayoutSaved = true;
        }

        // restore default sort ComboBox panel layout
        private void RestoreDefaultSortComboBoxLayout()
        {
            if (panelBorderlessComboBoxSort == null ||
                panelBorderlessComboBoxSort.Parent == null)
                return;

            SaveDefaultSortComboBoxLayout();

            panelBorderlessComboBoxSort.Anchor = defaultSortComboBoxAnchor;
            panelBorderlessComboBoxSort.Width = defaultSortComboBoxWidth;

            int targetLeft = panelBorderlessComboBoxSort.Parent.ClientSize.Width -
                defaultSortComboBoxRightMargin - panelBorderlessComboBoxSort.Width;

            Point targetLocation = new Point(targetLeft, defaultSortComboBoxTop);

            if (panelBorderlessComboBoxSort.Location != targetLocation)
                panelBorderlessComboBoxSort.Location = targetLocation;
        }

        // update sort ComboBox dropdown height according to custom item heights
        private void UpdateSortComboBoxDropDownHeight()
        {
            if (borderlessComboBoxSort == null)
                return;

            const int normalItemHeight = 32;
            const int separatorItemHeight = 25;
            const int dropDownBorderExtraHeight = 2;
            const int maxDropDownHeight = 560;

            int totalHeight = dropDownBorderExtraHeight;

            foreach (object comboBoxItem in borderlessComboBoxSort.Items)
                if (comboBoxItem is SortComboBoxItem sortItem && sortItem.IsSeparator)
                    totalHeight += separatorItemHeight;
                else totalHeight += normalItemHeight;

            borderlessComboBoxSort.IntegralHeight = false;
            borderlessComboBoxSort.DropDownHeight = Math.Min(totalHeight, maxDropDownHeight);
        }

        // get separator text fitted to sort ComboBox width
        private string GetSortComboBoxSeparatorText()
        {
            if (borderlessComboBoxSort == null)
                return "──────────";

            int availableWidth = Math.Max(40, borderlessComboBoxSort.Width);
            string separatorText = "─";

            while (TextRenderer.MeasureText( separatorText + "─", borderlessComboBoxSort.Font,
                Size.Empty, TextFormatFlags.NoPadding).Width < availableWidth)
                separatorText += "─";

            return separatorText;
        }

        // prepare sort ComboBox for layout/items rebuild
        private void BeginSortComboBoxRebuild()
        {
            isSortComboBoxUpdating = true;

            borderlessComboBoxSort.DroppedDown = false;
            borderlessComboBoxSort.BeginUpdate();
        }

        // finish sort ComboBox layout/items rebuild
        private void EndSortComboBoxRebuild()
        {
            borderlessComboBoxSort.EndUpdate();

            SyncSortComboBoxBounds();

            panelBorderlessComboBoxSort.Visible = true;
            panelBorderlessComboBoxSort.BringToFront();

            borderlessComboBoxSort.Invalidate();

            isSortComboBoxUpdating = false;
        }

        // sync inner ComboBox size with its border panel
        private void SyncSortComboBoxBounds()
        {
            if (panelBorderlessComboBoxSort == null || borderlessComboBoxSort == null)
                return;

            borderlessComboBoxSort.Location = new Point(0, 0);

            borderlessComboBoxSort.Size = new Size(panelBorderlessComboBoxSort.ClientSize.Width,
                panelBorderlessComboBoxSort.ClientSize.Height);

            borderlessComboBoxSort.DropDownWidth = borderlessComboBoxSort.Width;

            if (borderlessComboBoxSort is BorderlessComboBox borderlessComboBox)
                borderlessComboBox.RefreshVisualLayout();
        }
    }
}
