using FontAwesome.Sharp;
using SmartCart.Models;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SmartCart
{
    public partial class MainWindow : Form
    {
        private Form currentOpenedForm; // current opened form
        private IconButton currentMenuItem; // current opened form menu item

        private List<UserModel> users; // all users
        private UserModel currentUser; // logged in user

        // constructor
        public MainWindow()
        {
            InitializeComponent();

            InitializeLoadingOverlay();
            InitializeFields();
            SubscribeEvents();
        }
    }
}
