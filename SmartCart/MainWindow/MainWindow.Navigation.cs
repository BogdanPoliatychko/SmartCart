using FontAwesome.Sharp;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartCart
{
    public partial class MainWindow
    {
        // switch view to other form
        private void OpenChildForm(Form childForm, Action beforeShowAction = null)
        {
            currentOpenedForm?.Close();

            currentOpenedForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            childForm.Visible = false;

            panelDesktop.Controls.Add(childForm);
            panelDesktop.Tag = childForm;

            // force final size before first drawing
            childForm.Bounds = panelDesktop.ClientRectangle;
            panelDesktop.PerformLayout();
            childForm.PerformLayout();

            // do centering before first Show()
            beforeShowAction?.Invoke();

            // show child form
            childForm.BringToFront();
            childForm.Show();

            // show clear shopping list button visible if shopping list page opened
            SetClearShoppingListButtonVisible(childForm is ShoppingListView);
            // show back button visible if export page or shopping list history page opened
            SetBackButtonVisible(childForm is ExportShoppingListView ||
                childForm is ShoppingListHistoryView);

            // show or hide sorting for markets and products
            if (childForm is ProductView)
                ShowProductSortComboBox();
            else if (childForm is MarketView)
                ShowMarketSortComboBox();
            else if (childForm is ShoppingListView)
                ShowShoppingListSortComboBox();
            else HideSortComboBox();

            // refresh products panel bounds and center widgets after form is shown
            if (childForm is ProductView productView)
                productView.RefreshProductsDisplayLayout();
            // refresh products panel bounds and center widgets after form is shown
            if (childForm is MarketView marketView)
                marketView.RefreshMarketsDisplayLayout();

            // subscribe mouse down event to opened form and all inner controls
            SubscribeSearchFocusReset(childForm);
        }

        // change page title after switching view to other form
        private void ChangePageTitle(object senderIconButton)
        {
            if (senderIconButton != null)
            {
                iconButtonPage.IconChar = ((IconButton)senderIconButton).IconChar;
                iconButtonPage.Text = ((IconButton)senderIconButton).Text;
            }
        }
        private void ChangePageIcon(IconChar icon) => iconButtonPage.IconChar = icon;
        private void ChangePageTitle(string title) => iconButtonPage.Text = title;

        // menu set select color
        private void ActivateIconButton(object senderIconButton)
        {
            DisableIconButton();

            if (senderIconButton != null)
            {
                currentMenuItem = (IconButton)senderIconButton;
                currentMenuItem.BackColor = Color.SeaGreen;
            }
        }
        private void DisableIconButton()
        {
            if (currentMenuItem != null)
                currentMenuItem.BackColor = Color.MediumSeaGreen;
        }

        // show message when market is not selected
        private void ShowChooseMarketMessage(string categoryName)
        {
            HideSortComboBox();
            SetClearShoppingListButtonVisible(false);

            currentOpenedForm?.Close();
            currentOpenedForm = null;

            ShowDesktopMessage($"Choose the market\nto view {categoryName}");
        }
    }
}
