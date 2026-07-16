using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartCart.ViewModel
{
    public partial class ProfileViewModel : UserControl
    {
        public event EventHandler OnLogoutButtonClick; // event for clicking logout button
        // event for shopping list history button click
        public event EventHandler OnShoppingListHistoryButtonClick;

        // constructor
        public ProfileViewModel()
        {
            InitializeComponent();
        }

        // shopping list history button click
        private void ButtonShoppingListHistory_Click(object sender, EventArgs e) =>
            OnShoppingListHistoryButtonClick?.Invoke(this, e);

        // for sending Register button click event to another form
        private void ButtonSendLogout_Click(object sender, EventArgs e) => 
            OnLogoutButtonClick?.Invoke(this, e);

        // change label greeting text for current user
        public void ChangeTextLabelGreetingUser(string userName)
        {
            labelGreetingUser.Text = $"Hello, {userName}!";

            // centralizing labelGreetingUser because name changed text length
            labelGreetingUser.Location = new Point()
            { 
                X = Width / 2 - labelGreetingUser.Width / 2,
                Y = labelGreetingUser.Location.Y
            };
        }
    }
}
