using System;
using System.Windows.Forms;

namespace SmartCart
{
    public partial class MainWindow
    {
        private ShoppingListView shoppingListView; // shopping list view

        // shopping list button on click
        private void IconButtonShoppingList_Click(object sender, EventArgs e)
        {
            ActivateIconButton(sender);

            SetClearProductMarketScopeButtonVisible(false);

            ResetSearchBarToPlaceholder();

            ChangePageTitle(sender);

            // pass the query parameters
            shoppingListView = new ShoppingListView(currentUser);

            // create event on empty shopping list to show a message
            shoppingListView.OnShoppingListEmpty += (s, e) =>
                ShowDesktopMessage($"Your Shopping List is empty.\n" +
                    $"Add products to your Shopping List to see them here.");

            // reapply shopping list sorting after polling rebuilt shopping list widgets
            shoppingListView.OnShoppingListRebuiltAfterPolling += 
                ShoppingListView_OnShoppingListRebuiltAfterPolling;

            // subscribe to shopping list item quantity changed event
            shoppingListView.OnShoppingListItemQuantityChanged += 
                ShoppingListView_OnShoppingListItemQuantityChanged;

            // open export shopping list view after export button click
            shoppingListView.OnExportShoppingListClick += ShoppingListView_OnExportShoppingListClick;

            OpenChildForm(shoppingListView);

            // show loading overlay
            ShowLoadingOverlay("Loading Shopping List...");

            if (!shoppingListView.isServerAvailable) // if URL is unreachable then show message
            {
                HideLoadingOverlayImmediately();
                ShowDesktopServerAPIError();

                return;
            }
            else
            {
                HideDesktopMessage();

                // show form after ShoppingListView loaded all shopping list items
                var shoppingListFirstPaintTimer = new Timer { Interval = 100 };
                shoppingListFirstPaintTimer.Tick += (s, e) =>
                {
                    if (shoppingListView == null)
                    {
                        shoppingListFirstPaintTimer.Stop();
                        shoppingListFirstPaintTimer.Dispose();
                        HideLoadingOverlayImmediately();

                        return;
                    }

                    if (shoppingListView.isInitialShoppingListDisplayReady) // if success
                    {
                        shoppingListFirstPaintTimer.Stop();
                        shoppingListFirstPaintTimer.Dispose();

                        products = shoppingListView.products;
                        currentUser = shoppingListView.currentUser;

                        // hide loading overlay
                        HideLoadingOverlay();

                        // apply selected shopping list sorting
                        ApplySelectedShoppingListSorting();

                        // show desktop empty shopping list message
                        if (currentUser.ShoppingListItems?.Count == null 
                            || currentUser.ShoppingListItems?.Count == 0)
                            ShowDesktopMessage($"Your shopping list is empty.\n" +
                                $"Add products to your shopping list to see them here.");

                        shoppingListView.ShowFlowLayoutPanelShoppingListItemsDisplay();
                        shoppingListView.SetButtonExportShoppingListEnabled(true);
                    }
                    else if (shoppingListView.isProductsNotFound) // if data is null then show message
                    {
                        shoppingListFirstPaintTimer.Stop();
                        shoppingListFirstPaintTimer.Dispose();

                        // hide loading overlay
                        HideLoadingOverlay();

                        ShowDesktopDatabaseError();
                        shoppingListView = null;
                    }
                };
                shoppingListView.SetButtonExportShoppingListEnabled(false);
                shoppingListView.HideFlowLayoutPanelShoppingListItemsDisplay();
                shoppingListFirstPaintTimer.Start();
            }
        }

        // reapply shopping list sorting/search after polling rebuilt shopping list widgets
        private void ShoppingListView_OnShoppingListRebuiltAfterPolling(object sender, EventArgs e)
        {
            if (!(sender is ShoppingListView rebuiltShoppingListView))
                return;

            if (!ReferenceEquals(currentOpenedForm, rebuiltShoppingListView))
                return;

            currentUser = rebuiltShoppingListView.currentUser;
            products = rebuiltShoppingListView.products;

            string searchText = textBoxSearch.Text.Trim();
            bool isSearchActive = !string.IsNullOrWhiteSpace(searchText) 
                && searchText != textBoxSearch.Tag?.ToString();

            // reapply shopping list search
            if (isSearchActive)
            {
                bool isEmptySearchResult = SearchShoppingListItemsByName(searchText);

                if (isEmptySearchResult)
                    ShowDesktopMessage($"Nothing found for \"{searchText}\"\n" +
                        $"in your shopping list.");
                else HideDesktopMessage();

                return;
            }

            // reapply shopping list sorting
            ApplySelectedShoppingListSorting();
        }

        // clear current user shopping list
        private async void IconButtonClearShoppingList_Click(object sender, EventArgs e)
        {
            if (currentUser?.ShoppingListItems == null ||
                currentUser.ShoppingListItems.Count == 0)
                return;

            DialogResult result = MessageBox.Show(
                "Are you sure you want to clear your shopping list?",
                "QUESTION", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            // clear shopping list for user locally
            currentUser.ClearShoppingList();

            // clear shopping list page
            if (currentOpenedForm is ShoppingListView shoppingListView)
                shoppingListView.ClearShoppingListItemsImmediately();

            ShowDesktopMessage("Your shopping list is empty.\n" +
                "Add products to your shopping list to see them here.");

            // queue current user save to ServerAPI after short delay
            QueueCurrentUserSaveToServerAPI();
        }

        // show or hide clear shopping list button
        private void SetClearShoppingListButtonVisible(bool isVisible)
        {
            iconButtonClearShoppingList.Visible = isVisible;

            if (isVisible)
                iconButtonClearShoppingList.BringToFront();
        }

        // shopping list item quantity changed
        private void ShoppingListView_OnShoppingListItemQuantityChanged(object sender, EventArgs e)
        {
            if (currentSortTarget != SortTarget.ShoppingList)
                return;

            if (selectedShoppingListSortOption != ShoppingListSortOption.QuantityHighFirst &&
                selectedShoppingListSortOption != ShoppingListSortOption.TotalCheapFirst &&
                selectedShoppingListSortOption != ShoppingListSortOption.TotalExpensiveFirst)
                return;

            BeginInvoke(new Action(() =>
            {
                if (IsDisposed)
                    return;

                // save and apply selected shopping list sorting
                ApplySelectedSorting();
            }));
        }
    }
}
