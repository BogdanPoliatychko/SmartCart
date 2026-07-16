using FontAwesome.Sharp;
using SmartCart.Components;
using SmartCart.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SmartCart
{
    public partial class MainWindow
    {
        private ProductView productView; // product view

        private List<ProductModel> products; // all products

        private int selectedProductCategoryID = (int)Categories.Produce; // selected product category ID
        // selected product category text
        private string selectedProductCategoryText = Categories.Produce.ToString();
        private string selectedProductCategoryDisplayText = "Produce"; // selected product category display text

        private string selectedMarketID = string.Empty; // ID of market selected by user
        private const string AllMarketsText = "All Markets"; // default name of market selected
        private string selectedMarketName = AllMarketsText; // name of market selected by user
        private ToolTip iconSelectedMarketToolTip = new ToolTip(); // tooltip for selected market

        private string lastSelectedMarketID = string.Empty; // last market selected by user
        private string lastSelectedMarketName = AllMarketsText; // last market name selected by user

        private const int productMarketScopeButtonRightMargin = 17; // right margin of scope button width
        private const int productMarketScopeButtonMinWidth = 150; // minimum width of market scope button 

        private bool isCurrentProductCategoryEmpty; // is empty category output

        // all product categories on click
        private void IconButtonProductCategory_Click(object sender, EventArgs e)
        {
            ActivateIconButton(sender);

            SetClearShoppingListButtonVisible(false);

            NormalizeProductMarketScopeState();

            RefreshProductMarketScopeButton();
            SetClearProductMarketScopeButtonVisible(true);

            ResetSearchBarToPlaceholder();

            ChangePageTitle(sender);

            if (!TryUpdateSelectedProductCategory(sender))
                return;

            // pass the query parameters
            productView = new ProductView(selectedMarketID, selectedProductCategoryID);

            // rebuild products after polling changes reapplying search and sorting
            productView.OnProductsRebuiltAfterPolling += (s, e) =>
            {
                if (ReferenceEquals(currentOpenedForm, productView))
                    ReapplySearchAndSortingAfterPolling();
            };

            // show loading overlay before ProductView is opened
            ShowLoadingOverlay($"Loading {selectedProductCategoryDisplayText} products...");

            OpenChildForm(productView);

            if (!productView.isServerAvailable) // if URL is unreachable then show message
            {
                HideLoadingOverlayImmediately();
                ShowDesktopServerAPIError();

                return;
            }

            // keep ProductView hidden until products are loaded
            productView.Hide();
            HideDesktopMessage();

            // show form after ProductView loaded all products
            Timer productsFirstPaintTimer = new Timer { Interval = 100 };
            productsFirstPaintTimer.Tick += (s, e) =>
            {
                if (productView == null || productView.IsDisposed)
                {
                    productsFirstPaintTimer.Stop();
                    productsFirstPaintTimer.Dispose();

                    HideLoadingOverlayImmediately();

                    return;
                }

                if (productView.isProductsLoaded)
                {
                    productsFirstPaintTimer.Stop();
                    productsFirstPaintTimer.Dispose();

                    products = productView.products;

                    // display products depending on selected category and market
                    DisplaySelectedCategoryProducts();

                    // apply selected product sorting
                    ApplySelectedProductSorting();

                    // subscribe product widget action handlers
                    SubscribeProductWidgetActionHandlers();
                    SubscribeProductWidgetClickHandlers();

                    if (isCurrentProductCategoryEmpty)
                    {
                        HideLoadingOverlayImmediately();
                        return;
                    }

                    if (productView == null ||productView.IsDisposed || currentOpenedForm != productView)
                    {
                        HideLoadingOverlayImmediately();
                        return;
                    }

                    // products are already visible after DisplaySelectedCategoryProducts()
                    productView.BringToFront();

                    // hide loading overlay before extra product layout preparation
                    HideLoadingOverlayBehindCurrentFormImmediately();

                    // do additional layout preparation after loading overlay is already hidden
                    productView.BeginInvoke(new Action(() =>
                    {
                        if (productView == null || productView.IsDisposed || currentOpenedForm != productView)
                            return;

                        productView.PrepareVisibleProductWidgetsForDisplay();
                    }));

                    return;
                }

                if (productView.isNotFound) // if data is null then show message
                {
                    productsFirstPaintTimer.Stop();
                    productsFirstPaintTimer.Dispose();

                    HideLoadingOverlayImmediately();

                    ShowDesktopDatabaseError();
                    productView = null;
                }
            };

            productsFirstPaintTimer.Start();
        }

        // display products depending on menu item 
        private void DisplaySelectedCategoryProducts()
        {
            bool isEmptyOutput = true;

            // find and stop if products display panel was not found
            if (!(panelDesktop.Controls.Find("flowLayoutPanelProductsDisplay", true).FirstOrDefault() 
                is FlowLayoutPanel flowLayoutPanelProductsDisplay))
                return;

            bool isAllMarketsMode = IsAllMarketsMode();

            SuspendControlRedraw(flowLayoutPanelProductsDisplay);
            flowLayoutPanelProductsDisplay.SuspendLayout();

            try
            {
                foreach (var item in panelDesktop.Controls.Find("flowLayoutPanelProductsDisplay", true)
                    .First().Controls)
                {
                    if (!(item is ProductViewModel productViewModel))
                        continue;

                    bool searchQuery = (isAllMarketsMode || productViewModel.MarketID == selectedMarketID) 
                        && productViewModel.Category.ToString().IndexOf(selectedProductCategoryText,
                            StringComparison.OrdinalIgnoreCase) >= 0;

                    if (productViewModel.Visible != searchQuery)
                        productViewModel.Visible = searchQuery;

                    if (searchQuery)
                        isEmptyOutput = false;
                }

                flowLayoutPanelProductsDisplay.PerformLayout();
            }
            finally
            {
                flowLayoutPanelProductsDisplay.ResumeLayout(false);
                ResumeControlRedraw(flowLayoutPanelProductsDisplay);
            }

            // if category has no products then show message
            if (isEmptyOutput)
                ShowProductCategoryEmptyResultMessage();
            else ShowProductCategoryResultForm();
        }

        // show empty product category message
        private void ShowProductCategoryEmptyResultMessage()
        {
            isCurrentProductCategoryEmpty = true;

            if (currentOpenedForm != null && !currentOpenedForm.IsDisposed)
                currentOpenedForm.Hide();

            string marketText = IsAllMarketsMode() ? AllMarketsText : selectedMarketName;

            ShowDesktopMessage($"Nothing found in {selectedProductCategoryDisplayText}\n" +
                $"for the market {marketText}");
        }

        // show product category form with results
        private void ShowProductCategoryResultForm()
        {
            isCurrentProductCategoryEmpty = false;

            if (currentOpenedForm != null && !currentOpenedForm.IsDisposed)
                currentOpenedForm.Show();

            HideDesktopMessage();
        }

        // subscribe product widget action handlers
        private void SubscribeProductWidgetActionHandlers()
        {
            // find products display panel
            Control productsDisplayControl = panelDesktop.Controls
                .Find("flowLayoutPanelProductsDisplay", true).FirstOrDefault();

            if (productsDisplayControl == null)
                return;

            foreach (Control product in productsDisplayControl.Controls)
            {
                // convert control to product widget and skip control if it is not product widget
                if (!(product is ProductViewModel productWidget))
                    continue;

                // prevent duplicate event subscriptions after panel update
                productWidget.OnProductToCartClick -= ProductWidget_ToCartClick;
                productWidget.OnProductToCartClick += ProductWidget_ToCartClick;

                productWidget.OnProductDetailsClick -= ProductWidget_DetailsClick;
                productWidget.OnProductDetailsClick += ProductWidget_DetailsClick;

                // note that MainWindow events subscribed
                productWidget.AreMainWindowEventsSubscribed = true;
            }
        }

        // add product to shopping list by clicking cart button
        private void ProductWidget_ToCartClick(object sender, EventArgs e)
        {
            // stop if selected product widget was not found
            if (!(sender is ProductViewModel productWidgetSelected))
                return;

            // show warning if current user is not logged in
            if (currentUser == null || string.IsNullOrWhiteSpace(currentUser.ID))
            {
                MessageBox.Show($"You need to login to add products to your shopping list.\n" +
                    $"Please login and try again.",
                    "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // find selected product by widget product ID
            ProductModel product = products
                .FirstOrDefault(p => p.ID == productWidgetSelected.ProductID);

            if (product == null)
                return;

            // add product or increase its quantity in current user shopping list
            AddProductToCurrentUserShoppingList(product);

            // save current user to ServerAPI with delay for multiple added products to shopping list
            QueueCurrentUserSaveToServerAPI();

            // animation to attract user attention
            SoftBlinkItem(iconButtonShoppingList, Color.SeaGreen, Color.MediumSeaGreen, 1, true);
        }

        // open product details page
        private void ProductWidget_DetailsClick(object sender, EventArgs e)
        {
            // TODO: open ProductDetailsView in the future
            // OpenChildForm(new ProductDetailsView(productWidgetSelected.ProductID));
        }

        // add product or increase quantity in current user shopping list
        private void AddProductToCurrentUserShoppingList(ProductModel product)
        {
            // create shopping list if current user does not have it yet
            currentUser.ShoppingListItems ??= new List<ShoppingListItemModel>();

            // find product in current user shopping list
            ShoppingListItemModel existingShoppingListItem = currentUser.ShoppingListItems
                .FirstOrDefault(item => item.ProductID == product.ID);

            // increase quantity if product already exists in shopping list
            if (existingShoppingListItem != null)
            {
                existingShoppingListItem.IncreaseQuantity();
                return;
            }

            // add new product to shopping list with quantity 1
            currentUser.ShoppingListItems.Add(new ShoppingListItemModel(product.ID, 1));
        }

        // for update product widget handlers after panel ControlAdded event in productView
        private void SubscribeProductWidgetClickHandlers()
        {
            productView.OnPanelNewControlAdded += (s, e) =>
            {
                // update products list after new product added
                products = productView.products;

                // apply selected product sorting after product list update
                ApplySelectedProductSorting();

                // subscribe product widget action handlers
                SubscribeProductWidgetActionHandlers();
            };
        }

        // switch button between selected market and all markets
        private void IconButtonProductMarketScope_Click(object sender, EventArgs e)
        {
            // selected market -> all markets
            if (!IsAllMarketsMode())
            {
                SetAllMarketsMode();
                ReloadCurrentProductCategoryView();
                return;
            }

            // all markets, but user has never selected market before -> ignore click
            if (!HasLastSelectedMarket())
                return;

            // all markets -> last selected market
            SetSelectedMarketMode(lastSelectedMarketID, lastSelectedMarketName);
            ReloadCurrentProductCategoryView();
        }

        // reload current product category view
        private void ReloadCurrentProductCategoryView()
        {
            if (!(currentOpenedForm is ProductView))
                return;

            productView = new ProductView(selectedMarketID, selectedProductCategoryID);

            // subscribe to products rebuilt after polling event
            productView.OnProductsRebuiltAfterPolling += (s, e) =>
            {
                if (ReferenceEquals(currentOpenedForm, productView))
                    ReapplySearchAndSortingAfterPolling();
            };

            // show loading overlay before ProductView is opened
            ShowLoadingOverlay($"Loading {selectedProductCategoryDisplayText} products...");

            OpenChildForm(productView);
            ShowProductSortComboBox();
            RefreshProductMarketScopeButton();

            if (!productView.isServerAvailable)
            {
                HideLoadingOverlayImmediately();
                ShowDesktopServerAPIError();
                return;
            }

            HideDesktopMessage();

            // keep ProductView hidden until products are loaded
            productView.Hide();

            // check products loading state on timer tick
            Timer reloadProductsTimer = new Timer { Interval = 100 };
            reloadProductsTimer.Tick += (sender, e) =>
            {
                if (productView == null || productView.IsDisposed)
                {
                    reloadProductsTimer.Stop();
                    reloadProductsTimer.Dispose();

                    HideLoadingOverlayImmediately();
                    return;
                }

                if (productView.isProductsLoaded)
                {
                    reloadProductsTimer.Stop();
                    reloadProductsTimer.Dispose();

                    products = productView.products;

                    ReapplyProductSearchOrSorting();
                    SubscribeProductWidgetActionHandlers();
                    SubscribeProductWidgetClickHandlers();

                    if (isCurrentProductCategoryEmpty)
                    {
                        HideLoadingOverlayImmediately();
                        return;
                    }

                    if (productView == null || productView.IsDisposed || currentOpenedForm != productView)
                    {
                        HideLoadingOverlayImmediately();
                        return;
                    }

                    productView.Show();
                    productView.BringToFront();

                    // hide overlay after products become visible
                    HideLoadingOverlayBehindCurrentFormImmediately();

                    // prepare product widgets after overlay is hidden
                    productView.BeginInvoke(new Action(() =>
                    {
                        if (productView == null || productView.IsDisposed || currentOpenedForm != productView)
                            return;

                        productView.PrepareVisibleProductWidgetsForDisplay();
                    }));

                    return;
                }

                if (productView.isNotFound)
                {
                    reloadProductsTimer.Stop();
                    reloadProductsTimer.Dispose();

                    HideLoadingOverlayImmediately();
                    ShowDesktopDatabaseError();

                    productView = null;
                }
            };

            // start waiting for products loading
            reloadProductsTimer.Start();
        }

        // refresh text, icon and layout of switch button between selected market and all markets
        private void RefreshProductMarketScopeButton()
        {
            if (iconButtonProductMarketScope == null)
                return;

            bool isAllMarketsMode = IsAllMarketsMode();
            bool hasLastSelectedMarket = HasLastSelectedMarket();

            string scopeText = isAllMarketsMode ? AllMarketsText : selectedMarketName;

            iconButtonProductMarketScope.Text = $" {scopeText}";

            if (!isAllMarketsMode) // selected market
            {
                iconButtonProductMarketScope.IconChar = IconChar.ToggleOn;
                iconButtonProductMarketScope.IconColor = Color.SeaGreen;
                iconButtonProductMarketScope.ForeColor = Color.Black;
                iconButtonProductMarketScope.Cursor = Cursors.Hand;
                iconSelectedMarketToolTip.SetToolTip(iconButtonProductMarketScope, string.Empty);
            }
            else if (hasLastSelectedMarket) // all markets, but button can return to last selected market
            {
                iconButtonProductMarketScope.IconChar = IconChar.ToggleOff;
                iconButtonProductMarketScope.IconColor = Color.SeaGreen;
                iconButtonProductMarketScope.ForeColor = Color.Black;
                iconButtonProductMarketScope.Cursor = Cursors.Hand;
                iconSelectedMarketToolTip.SetToolTip(iconButtonProductMarketScope, string.Empty);
            }
            else // all markets, no selected market history yet
            {
                iconButtonProductMarketScope.IconChar = IconChar.ToggleOff;
                iconButtonProductMarketScope.IconColor = Color.FromArgb(80, 80, 80);
                iconButtonProductMarketScope.ForeColor = Color.FromArgb(80, 80, 80);
                iconButtonProductMarketScope.Cursor = Cursors.Default;
                iconSelectedMarketToolTip.SetToolTip(iconButtonProductMarketScope, "Select market first");
            }

            FitProductMarketScopeButtonWidth();
            AlignProductMarketScopeButtonToSortComboBox();
        }

        // fit product market scope button width to its text
        private void FitProductMarketScopeButtonWidth()
        {
            if (iconButtonProductMarketScope == null)
                return;

            Size textSize = TextRenderer.MeasureText(iconButtonProductMarketScope.Text,
                iconButtonProductMarketScope.Font);

            int iconWidth = iconButtonProductMarketScope.IconSize;
            int paddingWidth = iconButtonProductMarketScope.Padding.Left + 
                iconButtonProductMarketScope.Padding.Right;

            int extraWidth = 22;

            int targetWidth = Math.Max(productMarketScopeButtonMinWidth,
                textSize.Width + iconWidth + paddingWidth + extraWidth);

            if (iconButtonProductMarketScope.Width != targetWidth)
                iconButtonProductMarketScope.Width = targetWidth;
        }

        // align product market scope button to the left side of sort ComboBox
        private void AlignProductMarketScopeButtonToSortComboBox()
        {
            if (iconButtonProductMarketScope == null || panelBorderlessComboBoxSort == null)
                return;

            if (!iconButtonProductMarketScope.Visible || !panelBorderlessComboBoxSort.Visible)
                return;

            if (iconButtonProductMarketScope.Parent == null || panelBorderlessComboBoxSort.Parent == null)
                return;

            Point sortComboBoxLocation = iconButtonProductMarketScope.Parent.PointToClient(
                panelBorderlessComboBoxSort.Parent.PointToScreen(panelBorderlessComboBoxSort.Location));

            int targetLeft = sortComboBoxLocation.X - iconButtonProductMarketScope.Width -
                productMarketScopeButtonRightMargin;

            int targetTop = sortComboBoxLocation.Y +
                (panelBorderlessComboBoxSort.Height - iconButtonProductMarketScope.Height) / 2;

            Point targetLocation = new Point(Math.Max(0, targetLeft), targetTop);


            // set new location for market scope button
            if (iconButtonProductMarketScope.Location != targetLocation)
                iconButtonProductMarketScope.Location = targetLocation;

            iconButtonProductMarketScope.BringToFront();
        }

        // show or hide switch button between selected market and all markets
        private void SetClearProductMarketScopeButtonVisible(bool isVisible)
        {
            iconButtonProductMarketScope.Visible = isVisible;

            if (!isVisible)
                return;

            RefreshProductMarketScopeButton();
            iconButtonProductMarketScope.BringToFront();
        }

        // check if products are shown for all markets
        private bool IsAllMarketsMode()
        {
            return string.IsNullOrWhiteSpace(selectedMarketID) ||
                string.Equals(selectedMarketName, AllMarketsText, StringComparison.OrdinalIgnoreCase);
        }

        // check if user has selected at least one market before
        private bool HasLastSelectedMarket()
        {
            return !string.IsNullOrWhiteSpace(lastSelectedMarketID);
        }

        // normalize selected market state before opening product category
        private void NormalizeProductMarketScopeState()
        {
            if (selectedMarketID == AllMarketsText)
                selectedMarketID = string.Empty;

            if (string.IsNullOrWhiteSpace(selectedMarketID))
                selectedMarketName = AllMarketsText;
        }

        // update selected product category from clicked category button
        private bool TryUpdateSelectedProductCategory(object sender)
        {
            if (!(sender is IconButton categoryButton))
                return false;

            // get category value from button tag or text
            string rawCategoryText = categoryButton.Tag != null
                ? categoryButton.Tag.ToString() : categoryButton.Text;

            // remove spaces from category text
            rawCategoryText = Regex.Replace(rawCategoryText.Trim(), @"\s+", "");

            // try to parse category as ID
            if (int.TryParse(rawCategoryText, out int categoryID) &&
                Enum.IsDefined(typeof(Categories), categoryID))
            {
                Categories category = (Categories)categoryID;

                selectedProductCategoryID = categoryID;
                selectedProductCategoryText = category.ToString();
                selectedProductCategoryDisplayText = categoryButton.Text.Trim();

                return true;
            }

            // try to parse category as enum name
            if (Enum.TryParse(rawCategoryText, true, out Categories parsedCategory))
            {
                selectedProductCategoryID = (int)parsedCategory;
                selectedProductCategoryText = parsedCategory.ToString();
                selectedProductCategoryDisplayText = categoryButton.Text.Trim();

                return true;
            }

            return false;
        }
    }
}
