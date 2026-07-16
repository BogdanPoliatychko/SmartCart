using SmartCart.Components;
using SmartCart.ViewModels;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SmartCart
{
    public partial class MainWindow
    {
        private const int WM_SETREDRAW = 0x000B; // Windows message to enable or disable control redraw

        private bool isSearchPlaceholderUpdating; // is search placeholder updating from code

        // text box search remove placeholder
        public void RemovePlaceholderTextBoxSearch(object sender, EventArgs e)
        {
            if (textBoxSearch.Text != textBoxSearch.Tag.ToString())
                return;

            isSearchPlaceholderUpdating = true;

            try
            {
                textBoxSearch.Text = string.Empty;
                textBoxSearch.ForeColor = Color.Black;
            }
            finally { isSearchPlaceholderUpdating = false; }
        }

        // text box add placeholder
        public void AddPlaceholderTextBoxSearch(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBoxSearch.Text))
                return;

            isSearchPlaceholderUpdating = true;

            try
            {
                textBoxSearch.Text = textBoxSearch.Tag.ToString();
                textBoxSearch.ForeColor = Color.Gray;
            }
            finally { isSearchPlaceholderUpdating = false; }
        }

        // add placeholder when search box loses focus and is empty
        private void TextBoxSearch_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBoxSearch.Text))
                return;

            AddPlaceholderTextBoxSearch(textBoxSearch, EventArgs.Empty);
        }

        // remove focus from search box when user clicks outside it
        private void RemoveSearchFocusIfNeeded()
        {
            if (!textBoxSearch.Focused)
                return;

            if (string.IsNullOrWhiteSpace(textBoxSearch.Text))
                AddPlaceholderTextBoxSearch(textBoxSearch, EventArgs.Empty);

            panelMenu.Focus();
        }

        // subscribe mouse down event to opened form and all inner controls
        private void SubscribeSearchFocusReset(Control parentControl)
        {
            if (parentControl == null)
                return;

            parentControl.MouseDown -= OpenedFormControl_MouseDown;
            parentControl.MouseDown += OpenedFormControl_MouseDown;

            foreach (Control childControl in parentControl.Controls)
                SubscribeSearchFocusReset(childControl);
        }

        // remove search focus after click on opened form
        private void OpenedFormControl_MouseDown(object sender, MouseEventArgs e)
        {
            RemoveSearchFocusIfNeeded();
        }

        // reset search box to placeholder without running search logic
        private void ResetSearchBarToPlaceholder()
        {
            isSearchPlaceholderUpdating = true;

            try
            {
                textBoxSearch.Text = textBoxSearch.Tag?.ToString();
                textBoxSearch.ForeColor = Color.Gray;
            }
            finally { isSearchPlaceholderUpdating = false; }

            HideDesktopMessage();

            panelMenu.Focus();
        }

        // search bar logic
        private void TextBoxSearch_TextChanged(object sender, EventArgs e)
        {
            if (isSearchPlaceholderUpdating)
                return;

            if (currentOpenedForm == null)
            {
                SentralizeDesktopMessage();
                return;
            }

            string searchText = textBoxSearch.Text.Trim();
            string placeholderText = textBoxSearch.Tag.ToString();

            // check if current search text is placeholder text
            bool isPlaceholderText = !string.IsNullOrWhiteSpace(placeholderText) &&
                string.Equals(searchText, placeholderText, StringComparison.OrdinalIgnoreCase);

            // restore search results if search text is empty or placeholder
            if (string.IsNullOrWhiteSpace(searchText) || isPlaceholderText)
            {
                RestoreSearchResultsAfterEmptySearch();
                return;
            }

            // show form again after empty result search
            if (currentOpenedForm.Visible == false && !isCurrentProductCategoryEmpty)
                currentOpenedForm.Show();

            bool isEmptySearchResult;

            // search markets if ProductView is opened
            if (currentOpenedForm is MarketView)
            {
                isEmptySearchResult = SearchMarketsByName(searchText);

                if (string.IsNullOrWhiteSpace(searchText))
                {
                    RestoreSearchResultsAfterEmptySearch();
                    return;
                }

                if (isEmptySearchResult)
                    ShowProductSearchEmptyResultMessage(searchText);
                else HideDesktopMessage();

                return;
            }

            // search products if market ProductView is opened
            if (currentOpenedForm is ProductView)
            {
                isEmptySearchResult = SearchProductsByNameAndCategory(searchText);

                string marketText = string.IsNullOrWhiteSpace(selectedMarketName)
                    ? AllMarketsText : selectedMarketName;

                if (string.IsNullOrWhiteSpace(searchText))
                {
                    RestoreSearchResultsAfterEmptySearch();
                    return;
                }

                if (isEmptySearchResult)
                    ShowDesktopMessage($"Nothing found for \"{searchText}\"\n" +
                        $"in {selectedProductCategoryDisplayText} for the market {marketText}");
                else HideDesktopMessage();

                return;
            }

            // search shopping list items if ShoppingListView is opened
            if (currentOpenedForm is ShoppingListView)
            {
                isEmptySearchResult = SearchShoppingListItemsByName(searchText);

                if (string.IsNullOrWhiteSpace(searchText))
                {
                    RestoreSearchResultsAfterEmptySearch();
                    return;
                }

                if (isEmptySearchResult)
                    ShowDesktopMessage($"Nothing found for \"{searchText}\"\n" +
                        $"in your shopping list.");
                else HideDesktopMessage();

                return;
            }
        }

        // check if search box contains active user search
        private bool IsSearchActive()
        {
            if (textBoxSearch == null)
                return false;

            string searchText = textBoxSearch.Text.Trim();
            string placeholderText = textBoxSearch.Tag?.ToString();

            return !string.IsNullOrWhiteSpace(searchText) &&
                   !string.Equals(searchText, placeholderText, StringComparison.OrdinalIgnoreCase);
        }

        // show product search empty result message
        private void ShowProductSearchEmptyResultMessage(string searchText)
        {
            string marketText = string.IsNullOrWhiteSpace(selectedMarketName)
                ? AllMarketsText : selectedMarketName;

            ShowDesktopMessage($"Nothing found for \"{searchText}\"\n" +
                $"in {selectedProductCategoryDisplayText} for the market {marketText}");
        }

        // reapply active product search or sorting
        private void ReapplyProductSearchOrSorting()
        {
            string searchText = textBoxSearch.Text.Trim();

            // check if search text is not empty and not placeholder
            bool isSearchActive = !string.IsNullOrWhiteSpace(searchText) &&
                !string.Equals(searchText, textBoxSearch.Tag?.ToString(),
                    StringComparison.OrdinalIgnoreCase);

            // reapply product search if search is active
            if (isSearchActive)
            {
                // search products by name and selected category
                bool isEmptySearchResult = SearchProductsByNameAndCategory(searchText);

                // show empty search message if nothing was found
                if (isEmptySearchResult)
                    ShowProductSearchEmptyResultMessage(searchText);
                else HideDesktopMessage();

                return;
            }

            RestoreProductSearchResults();
            ApplySelectedProductSorting();
        }

        // restore current page after empty search
        private void RestoreSearchResultsAfterEmptySearch()
        {
            HideDesktopMessage();

            if (currentOpenedForm != null && !currentOpenedForm.Visible)
                currentOpenedForm.Show();

            if (currentOpenedForm is ProductView)
            {
                RestoreProductSearchResults();
                return;
            }

            if (currentOpenedForm is MarketView)
            {
                RestoreMarketSearchResults();
                return;
            }

            if (currentOpenedForm is ShoppingListView shoppingListView)
            {
                RestoreShoppingListSearchResults(shoppingListView);
                return;
            }
        }

        // restore product widgets after empty search
        private void RestoreProductSearchResults()
        {
            if (!(currentOpenedForm is ProductView productView))
                return;

            bool isAllMarketsMode = IsAllMarketsMode();

            // get cached product widgets for current product scope
            List<ProductViewModel> sourceProductWidgets =
                productView.GetCachedProductWidgetsForCurrentScope();

            // get product widgets that match selected market and category
            List<ProductViewModel> matchedProductWidgets = sourceProductWidgets
                .Where(productWidget =>
                {
                    // check if product belongs to selected market or all markets mode is active
                    bool isMarketMatched = isAllMarketsMode || productWidget.MarketID == selectedMarketID;

                    // check if product category matches selected category
                    bool isCategoryMatched = string.IsNullOrWhiteSpace(selectedProductCategoryText) ||
                        productWidget.Category.ToString().IndexOf(selectedProductCategoryText,
                            StringComparison.OrdinalIgnoreCase) >= 0;

                    return isMarketMatched && isCategoryMatched;
                }).ToList();

            // display restored product widgets
            productView.DisplayProductWidgets(matchedProductWidgets);

            ApplySelectedProductSorting();

            // if restored category is still empty, keep desktop empty message visible
            if (matchedProductWidgets.Count == 0)
            {
                ShowProductCategoryEmptyResultMessage();
                return;
            }

            ShowProductCategoryResultForm();
        }

        // restore all market widgets after empty search
        private void RestoreMarketSearchResults()
        {
            FlowLayoutPanel flowLayoutPanelMarketsDisplay =
                GetFlowLayoutPanelFromDesktop("flowLayoutPanelMarketsDisplay");

            if (flowLayoutPanelMarketsDisplay == null)
                return;

            flowLayoutPanelMarketsDisplay.SuspendLayout();

            try
            {
                foreach (Control control in flowLayoutPanelMarketsDisplay.Controls)
                    control.Visible = true;
            }
            finally { flowLayoutPanelMarketsDisplay.ResumeLayout(true); }

            ApplySelectedMarketSorting();
        }

        // restore all shopping list widgets after empty search
        private void RestoreShoppingListSearchResults(ShoppingListView shoppingListView)
        {
            FlowLayoutPanel flowLayoutPanelShoppingListItemsDisplay =
                GetFlowLayoutPanelFromDesktop("flowLayoutPanelShoppingListItemsDisplay");

            if (flowLayoutPanelShoppingListItemsDisplay == null)
                return;

            flowLayoutPanelShoppingListItemsDisplay.SuspendLayout();

            try
            {
                foreach (Control control in flowLayoutPanelShoppingListItemsDisplay.Controls)
                    control.Visible = true;
            }
            finally { flowLayoutPanelShoppingListItemsDisplay.ResumeLayout(true); }

            shoppingListView.RefreshShoppingListLayoutAfterSearch();

            ApplySelectedShoppingListSorting();
        }

        // search markets by name
        private bool SearchMarketsByName(string searchText)
        {
            FlowLayoutPanel flowLayoutPanelMarketsDisplay =
                GetFlowLayoutPanelFromDesktop("flowLayoutPanelMarketsDisplay");

            if (flowLayoutPanelMarketsDisplay == null)
                return false;

            bool isEmptySearchResult = true;
            string normalizedSearchText = searchText.ToLower();

            // go through all market widgets
            foreach (Control item in flowLayoutPanelMarketsDisplay.Controls)
            {
                // skip control if it is not market widget
                if (!(item is MarketViewModel marketWidget))
                    continue;

                // show market if title contains search text
                marketWidget.Visible = marketWidget.Title.ToLower()
                    .Contains(normalizedSearchText);

                // if at least one market is visible, search result is not empty
                if (marketWidget.Visible)
                    isEmptySearchResult = false;
            }

            // center market widgets
            if (currentOpenedForm is MarketView marketView)
                marketView.RefreshMarketsGridLayout();

            return isEmptySearchResult;
        }

        // reapply active market search after sorting or restoring market view
        private void ReapplyMarketSearchAfterSorting()
        {
            if (!(currentOpenedForm is MarketView))
                return;

            if (!IsSearchActive())
            {
                HideDesktopMessage();

                if (currentOpenedForm != null && !currentOpenedForm.Visible)
                    currentOpenedForm.Show();

                return;
            }

            string searchText = textBoxSearch.Text.Trim();

            bool isEmptySearchResult = SearchMarketsByName(searchText);

            if (isEmptySearchResult)
            {
                currentOpenedForm.Hide();

                ShowDesktopMessage($"Nothing found for \"{searchText}\"\n" +
                    $"in {currentMenuItem.Text.Trim()}");
            }
            else
            {
                currentOpenedForm.Show();

                HideDesktopMessage();
            }
        }

        // search products by name and selected category
        private bool SearchProductsByNameAndCategory(string searchText)
        {
            if (!(currentOpenedForm is ProductView productView))
                return false;

            string normalizedSearchText = searchText.Trim();

            bool isAllMarketsMode = IsAllMarketsMode();

            // get cached product widgets for current product scope
            List<ProductViewModel> sourceProductWidgets =
                productView.GetCachedProductWidgetsForCurrentScope();

            // get product widgets that match search text, market and category
            List<ProductViewModel> matchedProductWidgets = sourceProductWidgets
                .Where(productWidget =>
                {
                    // check if product belongs to selected market or all markets mode is active
                    bool isMarketMatched = isAllMarketsMode || productWidget.MarketID == selectedMarketID;

                    // check if product name matches search text
                    bool isNameMatched = string.IsNullOrWhiteSpace(normalizedSearchText) ||
                        productWidget.Title.IndexOf(normalizedSearchText,
                            StringComparison.OrdinalIgnoreCase) >= 0;

                    // check if product category matches selected category
                    bool isCategoryMatched = string.IsNullOrWhiteSpace(selectedProductCategoryText) ||
                        productWidget.Category.ToString().IndexOf(selectedProductCategoryText,
                            StringComparison.OrdinalIgnoreCase) >= 0;

                    return isMarketMatched && isNameMatched && isCategoryMatched;
                }).ToList();

            // display only matched product widgets
            productView.DisplayProductWidgets(matchedProductWidgets);

            ApplySelectedProductSorting();

            return matchedProductWidgets.Count == 0;
        }

        // search shopping list items by product name
        private bool SearchShoppingListItemsByName(string searchText)
        {
            FlowLayoutPanel flowLayoutPanelShoppingListItemsDisplay =
                GetFlowLayoutPanelFromDesktop("flowLayoutPanelShoppingListItemsDisplay");

            if (flowLayoutPanelShoppingListItemsDisplay == null)
                return false;

            bool isEmptySearchResult = true;
            string normalizedSearchText = searchText.ToLower();
            bool isRestoringFullShoppingList = string.IsNullOrWhiteSpace(normalizedSearchText);

            ShoppingListView shoppingListView = currentOpenedForm as ShoppingListView;

            if (isRestoringFullShoppingList)
                shoppingListView?.PrepareShoppingListLayoutForFullSearchResult();

            // go through all controls inside shopping list items display panel
            foreach (Control item in flowLayoutPanelShoppingListItemsDisplay.Controls)
            {
                if (!(item is ShoppingListItemViewModel shoppingListItemWidget))
                    continue;

                // show item if its title contains search text
                shoppingListItemWidget.Visible = shoppingListItemWidget.Title.ToLower()
                    .Contains(normalizedSearchText);

                if (shoppingListItemWidget.Visible)
                    isEmptySearchResult = false;
            }

            // apply selected shopping list sorting
            ApplySelectedShoppingListSorting();

            flowLayoutPanelShoppingListItemsDisplay.PerformLayout();

            shoppingListView?.RefreshShoppingListLayoutAfterSearch();

            return isEmptySearchResult;
        }

        // reapply current search or sorting after polling rebuilt widgets
        private void ReapplySearchAndSortingAfterPolling()
        {
            if (currentOpenedForm == null || currentOpenedForm.IsDisposed)
                return;

            string searchText = textBoxSearch.Text.Trim();

            bool isSearchActive = !string.IsNullOrWhiteSpace(searchText) &&
                searchText != textBoxSearch.Tag?.ToString();

            // reapply current search or sorting for products
            if (currentOpenedForm is ProductView)
            {
                ReapplyProductSearchOrSorting();
                return;
            }

            // reapply current search or sorting for markets
            if (currentOpenedForm is MarketView)
            {
                if (isSearchActive)
                {
                    bool isEmptySearchResult = SearchMarketsByName(searchText);

                    if (isEmptySearchResult)
                        ShowDesktopMessage($"Nothing found for \"{searchText}\"\n" +
                            $"in {currentMenuItem.Text.Trim()}");
                    else HideDesktopMessage();
                }
                else ApplySelectedMarketSorting();

                return;
            }

            // reapply current search or sorting for shopping list
            if (currentOpenedForm is ShoppingListView)
            {
                if (isSearchActive)
                {
                    bool isEmptySearchResult = SearchShoppingListItemsByName(searchText);

                    if (isEmptySearchResult)
                        ShowDesktopMessage($"Nothing found for \"{searchText}\"\n" +
                            $"in your shopping list.");
                    else HideDesktopMessage();
                }
                else ApplySelectedShoppingListSorting();
            }
        }

        // get flow layout panel from current desktop form
        private FlowLayoutPanel GetFlowLayoutPanelFromDesktop(string flowLayoutPanelName)
        {
            Control[] foundControls = panelDesktop.Controls.Find(flowLayoutPanelName, true);

            if (foundControls.Length == 0)
                return null;

            return foundControls.FirstOrDefault() as FlowLayoutPanel;
        }

        // send Windows message to control handle
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int message, IntPtr wParam, IntPtr lParam);

        // disable control redraw
        private void SuspendControlRedraw(Control control)
        {
            if (control == null || control.IsDisposed || !control.IsHandleCreated)
                return;

            SendMessage(control.Handle, WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);
        }

        // enable control redraw
        private void ResumeControlRedraw(Control control)
        {
            if (control == null || control.IsDisposed || !control.IsHandleCreated)
                return;

            SendMessage(control.Handle, WM_SETREDRAW, new IntPtr(1), IntPtr.Zero);

            control.Invalidate(true);
            control.Update();
        }
    }
}
