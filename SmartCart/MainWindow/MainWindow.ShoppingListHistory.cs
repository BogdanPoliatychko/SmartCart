using FontAwesome.Sharp;
using SmartCart.ViewModel;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartCart
{
    public partial class MainWindow
    {
        private ShoppingListHistoryView shoppingListHistoryView; // shopping list history view

        private Timer shoppingListHistoryLoadingTimer; // shopping list history loading timer
        private bool isShoppingListHistoryOpening = false; // is shopping list history opening

        // open shopping list history from profile button
        public void OpenShoppingListHistoryFromProfileButtonClick()
        {
            Control[] profilePanels = panelDesktop.Controls.Find("panelProfileDisplay", true);

            if (profilePanels == null || profilePanels.Length == 0)
                return;

            if (profilePanels[0].Controls.Count == 0)
                return;

            if (!(profilePanels[0].Controls[0] is ProfileViewModel profileViewModelControl))
                return;

            // prevent duplicate event subscription after returning to profile
            profileViewModelControl.OnShoppingListHistoryButtonClick -= 
                ProfileViewModel_OnShoppingListHistoryButtonClick;
            profileViewModelControl.OnShoppingListHistoryButtonClick += 
                ProfileViewModel_OnShoppingListHistoryButtonClick;
        }

        // open shopping list history view
        private async void OpenShoppingListHistoryView()
        {
            if (isShoppingListHistoryOpening)
                return;

            isShoppingListHistoryOpening = true;
            bool shouldShowShoppingListHistoryPanel = false;
            try
            {
                StopShoppingListHistoryLoadingTimer();
                ResetSearchBarToPlaceholder();
                HideDesktopMessage();

                SetClearShoppingListButtonVisible(false);
                SetClearProductMarketScopeButtonVisible(false);

                ChangePageIcon(IconChar.ClockRotateLeft);
                ChangePageTitle(" Shopping List History");

                ShoppingListHistoryView newShoppingListHistoryView =
                    new ShoppingListHistoryView(currentUser);

                shoppingListHistoryView = newShoppingListHistoryView;

                newShoppingListHistoryView.OnShoppingListHistoryEmpty += (s, e) =>
                    ShowDesktopMessage("Your Shopping List History is empty.\n" +
                        "Export your Shopping List to save it here.");

                newShoppingListHistoryView.HideFlowLayoutPanelShoppingListHistoryItemsDisplay();

                OpenChildForm(newShoppingListHistoryView);

                ShowLoadingOverlay("Loading Shopping List History...");

                await Task.Yield();
                await Task.Delay(150);

                await newShoppingListHistoryView.LoadShoppingListHistoryDataAsync();
                await newShoppingListHistoryView.WaitForInitialShoppingListHistoryDisplayReadyAsync();

                if (currentOpenedForm != newShoppingListHistoryView ||
                    newShoppingListHistoryView.IsDisposed)
                    return;

                currentUser = newShoppingListHistoryView.currentUser;

                if (currentUser.ShoppingListHistoryItems == null ||
                    currentUser.ShoppingListHistoryItems.Count == 0)
                    ShowDesktopMessage("Your Shopping List History is empty.\n" +
                        "Export your Shopping List to save it here.");
                else HideDesktopMessage();

                shouldShowShoppingListHistoryPanel = true;
            }
            finally
            {
                // important: remove spinner before showing the history panel
                HideLoadingOverlayImmediately();
                SetLoadingCursor(false);

                if (shouldShowShoppingListHistoryPanel && shoppingListHistoryView != null &&
                    !shoppingListHistoryView.IsDisposed && currentOpenedForm == shoppingListHistoryView)
                    shoppingListHistoryView.ShowFlowLayoutPanelShoppingListHistoryItemsDisplay();

                isShoppingListHistoryOpening = false;
            }
        }

        // profile shopping list history button click
        private void ProfileViewModel_OnShoppingListHistoryButtonClick(object sender, EventArgs e) => 
            OpenShoppingListHistoryView();

        // stop shopping list history loading timer
        private void StopShoppingListHistoryLoadingTimer()
        {
            if (shoppingListHistoryLoadingTimer == null)
                return;

            shoppingListHistoryLoadingTimer.Stop();
            shoppingListHistoryLoadingTimer.Dispose();
            shoppingListHistoryLoadingTimer = null;
        }
    }
}
