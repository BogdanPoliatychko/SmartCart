using SmartCart.Helpers;
using SmartCart.Models;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace SmartCart.ViewModel
{
    public partial class RegisterViewModel : UserControl
    {
        public event EventHandler OnRegisterButtonClick; // event for register button click
        public event EventHandler OnLoginLinkClick; // event for login link click

        private Roles _role; // selected user role
        private DateTime _birthdate; // selected user birthdate
        private AddressModel _address; // entered user address

        public Roles Role // selected user role
        {
            get
            {
                // return User role if selected
                if (borderlessComboBoxRoles.Text == Roles.User.ToString())
                    return Roles.User;

                // return Partner role if selected
                if (borderlessComboBoxRoles.Text == Roles.Partner.ToString())
                    return Roles.Partner;

                // return Admin role if selected
                if (borderlessComboBoxRoles.Text == Roles.Admin.ToString())
                    return Roles.Admin;

                // return default role
                return Roles.User;
            }
            set
            {
                _role = value;

                // show selected role in combo box
                borderlessComboBoxRoles.Text = _role.ToString();
            }
        }

        public string FirstName // entered user first name
        {
            get => (textBoxFirstName.Text == "Enter " + textBoxFirstName.Tag)
                ? null : textBoxFirstName.Text.Trim();

            set => textBoxFirstName.Text = value;
        }

        public string LastName // entered user last name
        {
            get => (textBoxLastName.Text == "Enter " + textBoxLastName.Tag)
                ? null : textBoxLastName.Text.Trim();

            set => textBoxLastName.Text = value;
        }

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

        public DateTime Birthdate // selected user birthdate
        {
            get => borderlessDateTimePickerBirthdate.Value;

            set
            {
                _birthdate = value;

                // show selected birthdate in date picker
                borderlessDateTimePickerBirthdate.Value = _birthdate;
            }
        }

        public AddressModel Address // entered user address
        {
            get
            {
                // create address model from address textboxes
                _address = new AddressModel(
                    (textBoxCountry.Text == "Enter " + textBoxCountry.Tag)
                        ? null : textBoxCountry.Text.Trim(),
                    (textBoxCity.Text == "Enter " + textBoxCity.Tag)
                        ? null : textBoxCity.Text.Trim(),
                    (textBoxStreet.Text == "Enter " + textBoxStreet.Tag)
                        ? null : textBoxStreet.Text.Trim(),
                    (textBoxBuilding.Text == "Enter " + textBoxBuilding.Tag)
                        ? null : textBoxBuilding.Text.Trim(),
                    (textBoxPostalCode.Text == "Enter " + textBoxPostalCode.Tag)
                        ? null : textBoxPostalCode.Text.Trim()
                );
                return _address;
            }
            set
            {
                // save entered address
                _address = value;

                // show address data in textboxes
                textBoxCountry.Text = _address.Country;
                textBoxCity.Text = _address.City;
                textBoxStreet.Text = _address.Street;
                textBoxBuilding.Text = _address.Building;
                textBoxPostalCode.Text = _address.PostalCode;
            }
        }

        public string Phone // entered user phone number
        {
            get => (textBoxPhone.Text == "Enter " + textBoxPhone.Tag)
                ? null : textBoxPhone.Text.Trim();

            set => textBoxPhone.Text = value;
        }

        public string ProfilePicture // selected user profile picture location
        {
            get => (textBoxProfilePictureLocation.Text == "Enter " + textBoxProfilePictureLocation.Tag)
                ? null : textBoxProfilePictureLocation.Text.Trim();

            set => textBoxProfilePictureLocation.Text = value;
        }

        // constructor
        public RegisterViewModel()
        {
            InitializeComponent();

            // fill roles combobox
            borderlessComboBoxRoles.Items.Add(Roles.User);
            borderlessComboBoxRoles.Items.Add(Roles.Partner);
            borderlessComboBoxRoles.SelectedIndex = 0;

            // remove and add placeholder
            // first name
            textBoxFirstName.GotFocus += RemovePlaceholderTextBox;
            textBoxFirstName.LostFocus += AddPlaceholderTextBox;
            // fast name
            textBoxLastName.GotFocus += RemovePlaceholderTextBox;
            textBoxLastName.LostFocus += AddPlaceholderTextBox;
            // email
            textBoxEmail.GotFocus += RemovePlaceholderTextBox;
            textBoxEmail.LostFocus += AddPlaceholderTextBox;
            // password
            textBoxPassword.GotFocus += RemovePlaceholderTextBox;
            textBoxPassword.LostFocus += AddPlaceholderTextBox;
            // address
            textBoxCountry.GotFocus += RemovePlaceholderTextBox;
            textBoxCountry.LostFocus += AddPlaceholderTextBox;
            textBoxCity.GotFocus += RemovePlaceholderTextBox;
            textBoxCity.LostFocus += AddPlaceholderTextBox;
            textBoxStreet.GotFocus += RemovePlaceholderTextBox;
            textBoxStreet.LostFocus += AddPlaceholderTextBox;
            textBoxBuilding.GotFocus += RemovePlaceholderTextBox;
            textBoxBuilding.LostFocus += AddPlaceholderTextBox;
            textBoxPostalCode.GotFocus += RemovePlaceholderTextBox;
            textBoxPostalCode.LostFocus += AddPlaceholderTextBox;
            // phone
            textBoxPhone.GotFocus += RemovePlaceholderTextBox;
            textBoxPhone.LostFocus += AddPlaceholderTextBox;
            // avatar pictrure
            textBoxProfilePictureLocation.GotFocus += RemovePlaceholderTextBox;
            textBoxProfilePictureLocation.LostFocus += AddPlaceholderTextBox;
        }

        // for sending Register button click event to another form
        private void ButtonSendRegister_Click(object sender, EventArgs e)
        {
            // validation
            int minAge = 18;
            if (string.IsNullOrWhiteSpace(FirstName)) // if first name is empty
            {
                ShowEmptyFieldErrorMessage(textBoxFirstName.Tag.ToString());
                return;
            }
            if (string.IsNullOrWhiteSpace(LastName)) // if last name is empty
            {
                ShowEmptyFieldErrorMessage(textBoxLastName.Tag.ToString());
                return;
            }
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
            if (!new UserModel().IsValidBirthdate(Birthdate, minAge)) // if birth date is invalid (less than 18 yo)
            {
                ShowInputControlWarningMessage(borderlessDateTimePickerBirthdate.Tag.ToString(), 
                    $"You must be over {minAge} years old");
                return;
            }

            // event for login link click
            OnRegisterButtonClick?.Invoke(this, e); 
        }

        // show text box field warning message box
        private void ShowInputControlWarningMessage(string controlTag, string warningMessage)
        {
            string tagFirstLetterToUpper = char.ToUpper(controlTag[0]) + controlTag.Substring(1);

            MessageBox.Show($"{tagFirstLetterToUpper} is not valid.\n{warningMessage}.",
                "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // show text box empty field error message box
        private void ShowEmptyFieldErrorMessage(string textBoxTag)
        {
            string textBoxTagFirstLetterToUpper = char.ToUpper(textBoxTag[0]) + textBoxTag.Substring(1);
            
            MessageBox.Show($"{textBoxTagFirstLetterToUpper} cannot be empty.",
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

        // for sending Login label click event to another form
        private void LabelLoginLink_Click(object sender, EventArgs e) => 
            OnLoginLinkClick?.Invoke(this, e);

        // open file dialog on browse picture location button click
        private async void ButtonBrowsePictureLocation_Click(object sender, EventArgs e)
        {
            // set image files filter
            openFileDialogPictureLocation.Filter =
                "Image Files (*.jpg; *.jpeg; *.png; *.webp)|*.jpg;*.jpeg;*.png;*.webp";

            // stop if image was not selected
            if (openFileDialogPictureLocation.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                // upload selected product image to ServerAPI
                ImageUploadResponseModel uploadedImage =
                    await ServerImageUploadHelper.UploadImageAsync(
                        "profiles", openFileDialogPictureLocation.FileName);

                // show copied profile picture file name
                textBoxProfilePictureLocation.Text = uploadedImage.RelativePath;
                textBoxProfilePictureLocation.ForeColor = Color.Black;
            }
            catch (Exception ex)
            {
                // show profile picture warning message
                ShowInputControlWarningMessage(textBoxProfilePictureLocation.Tag.ToString(), ex.Message);
            }
        }

        // add underline text of link to Login on hover
        private void LabelLoginLink_MouseEnter(object sender, EventArgs e)
        {
            labelQuestionAccount.Focus();
            labelLoginLink.Font = new Font(labelLoginLink.Font, FontStyle.Underline);
        }
        // remove underline text of link to Login on leave
        private void LabelLoginLink_MouseLeave(object sender, EventArgs e) => 
            labelLoginLink.Font = new Font(labelLoginLink.Font, FontStyle.Regular);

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

        // prevent combobox Roles text selection
        private void BorderlessComboBoxRoles_SelectedIndexChanged(object sender, EventArgs e) => 
            panelBorderlessComboBoxRoles.Select();

        // open roles combo box when user clicks panel
        private void PanelBorderlessComboBoxRoles_MouseDown(object sender, MouseEventArgs e)
        {
            if (!panelBorderlessComboBoxRoles.Visible)
                return;

            borderlessComboBoxRoles.Focus();
            borderlessComboBoxRoles.DroppedDown = true;
        }

        // open product sort combo box when user clicks panel
        private void PanelBorderlessDateTimePickerBirthdate_MouseDown(object sender, MouseEventArgs e)
        {
            if (!panelBorderlessDateTimePickerBirthdate.Visible)
                return;

            borderlessDateTimePickerBirthdate.Focus();
            borderlessDateTimePickerBirthdate.OpenCalendar();
        }
    }
}
