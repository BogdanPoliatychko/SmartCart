using System;
using System.Windows.Forms;

namespace SmartCart
{
    public partial class MainWindow
    {
        // logic after MainWindow loaded
        private void MainWindow_Load(object sender, EventArgs e)
        {
            // change font and icon size of FontAwesome.Sharp.IconButton to fix scaling issue
            ChangeAllIconButtonsIconSize();

            // fit selected market button width to its text
            FitSelectedMarketButtonWidth();

            // hide and sentralize desktop message
            HideDesktopMessage();

            // centralizing search bar inside panel
            CentralizeSearchBar();

            // hide current user profile picture image
            if (Properties.Settings.Default.KeepLogin != true)
                roundedPictureBoxProfilePicture.Visible = false;

            // open markets on start
            IconButtonMarkets_Click(iconButtonMarkets, null);
        }

        // logic after MainWindow is shown
        private void MainWindow_Shown(object sender, EventArgs e)
        {
            // if current user wanted to stay logged in
            if (Properties.Settings.Default.KeepLogin == true)
                LoginUserManually();
        }

        // scaling and sentralizing on window resize
        private void MainWindow_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized)
                return;

            RoundedPictureBoxProfilePicturePosition();
            SentralizeDesktopMessage();
            CentralizeSearchBar();

            if (currentSortTarget == SortTarget.ShoppingList)
                QueueShoppingListSortComboBoxAlignment();

            if (currentSortTarget == SortTarget.Products)
                AlignProductMarketScopeButtonToSortComboBox();
        }
    }
}
