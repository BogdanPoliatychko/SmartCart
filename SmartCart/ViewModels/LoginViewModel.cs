using SmartCart.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartCart.ViewModel
{
    public partial class LoginViewModel : UserControl
    {
        public event EventHandler OnLoginButtonClick; // event for login button click
        public event EventHandler OnRegisterLinkClick; // event for register link click

        public string Email // entered user email
        {
            get => (textBoxEmail.Text == "Enter " + textBoxEmail.Tag)
                ? null : textBoxEmail.Text.Trim();

            set => textBoxEmail.Text = value;
        }

        public string Password // entered user password
        {
            get => (textBoxPassword.Text == "Enter " + textBoxPassword.Tag)
                ? null : textBoxPassword.Text.Trim();

            set => textBoxPassword.Text = value;
        }

        // constructor
        public LoginViewModel()
        {
            InitializeComponent();

            // remove and add placeholder
            // email
            textBoxEmail.GotFocus += RemovePlaceholderTextBox;
            textBoxEmail.LostFocus += AddPlaceholderTextBox;
            // password
            textBoxPassword.GotFocus += RemovePlaceholderTextBox;
            textBoxPassword.LostFocus += AddPlaceholderTextBox;
        }

        // for sending Login button click event to another form
        private void ButtonSendLogin_Click(object sender, EventArgs e)
        {
            // validation
            if (!new UserModel().IsValidEmail(Email, out string warningMessage)) // if email is invalid
            {
                ShowInputControlWarningMessage(textBoxEmail.Tag.ToString(), warningMessage);
                return;
            }
            if (!new UserModel().IsValidPassword(Password, out warningMessage)) // if password is invalid
            {
                ShowInputControlWarningMessage(textBoxPassword.Tag.ToString(), warningMessage);
                return;
            }

            // Invoke EventHandler
            OnLoginButtonClick?.Invoke(this, e); 
        }

        // show text box field warning message box
        private void ShowInputControlWarningMessage(string controlTag, string warningMessage)
        {
            string tagFirstLetterToUpper = char.ToUpper(controlTag[0]) + controlTag.Substring(1);

            MessageBox.Show($"{tagFirstLetterToUpper} is not valid.\n{warningMessage}.",
                "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // show and hide password characters
        private void IconButtonShowHidePassword_Click(object sender, EventArgs e)
        {
            if (textBoxPassword.Text == "Enter " + textBoxPassword.Tag) // ignore placeholder
                return;

            if (textBoxPassword.PasswordChar == '•')
            {
                textBoxPassword.PasswordChar = '\0';
                iconButtonShowHidePassword.IconChar = FontAwesome.Sharp.IconChar.Eye;
            }
            else
            {
                textBoxPassword.PasswordChar = '•';
                iconButtonShowHidePassword.IconChar = FontAwesome.Sharp.IconChar.EyeSlash;
            }
        }

        // get remember me checkbox checked value
        public bool GetCheckBoxRememberUserCheckedValue()
        {
            if (checkBoxRememberUser.Checked == true)
                return true;

            return false;
        }

        // for sending Register label click event to another form
        private void LabelRegisterLink_Click(object sender, EventArgs e) => 
            OnRegisterLinkClick?.Invoke(this, e);

        // add underline text of link to Register on hover
        private void LabelRegisterLink_MouseEnter(object sender, EventArgs e) => 
            labelRegisterLink.Font = new Font(labelRegisterLink.Font, FontStyle.Underline);

        // remove underline text of link to Register on leave
        private void LabelRegisterLink_MouseLeave(object sender, EventArgs e) => 
            labelRegisterLink.Font = new Font(labelRegisterLink.Font, FontStyle.Regular);

        // text box remove placeholder
        public void RemovePlaceholderTextBox(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (textBox.Text == "Enter " + textBox.Tag)
            {
                textBox.Text = string.Empty;
                textBox.ForeColor = Color.Black;

                // if textbox has password then hide text
                if (textBox.Tag.ToString() == "password")
                    textBox.PasswordChar = '•';
            }
        }

        // text box add placeholder
        public void AddPlaceholderTextBox(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                textBox.Text = "Enter " + textBox.Tag;
                textBox.ForeColor = Color.Gray;

                // if textbox has password then show text again to show placeholder
                if (textBox.Tag.ToString() == "password")
                    textBox.PasswordChar = '\0';
            }
        }
    }
}
