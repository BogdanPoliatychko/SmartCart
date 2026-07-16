using SmartCart.Models;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SmartCart
{
    public partial class MainWindow
    {
        // init lists, models and variables
        private void InitializeFields()
        {
            markets = new List<MarketModel>();
            products = new List<ProductModel>();
            users = new List<UserModel>();

            currentUser = new UserModel();

            isCurrentProductCategoryEmpty = false;

            // configure product sorting combo box
            ConfigureSortComboBox();
        }

        // subscribe form control events
        private void SubscribeEvents()
        {
            // remove and add placeholder for search bar
            textBoxSearch.GotFocus += RemovePlaceholderTextBoxSearch;
            textBoxSearch.LostFocus += AddPlaceholderTextBoxSearch;
        }

        // remove search focus when user clicks on main window background
        private void MainWindowBackground_MouseDown(object sender, MouseEventArgs e) => 
            RemoveSearchFocusIfNeeded();

        // centralizing search bar inside panel
        private void CentralizeSearchBar()
        {
            textBoxSearch.Location = new Point()
            {
                X = panelTextBoxSearch.Width / 2 - textBoxSearch.Width / 2,
                Y = panelTextBoxSearch.Height / 2 - textBoxSearch.Height / 2
            };
        }
    }
}
