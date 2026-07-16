namespace SmartCart.ViewModel
{
    partial class RegisterViewModel
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelTitleRegister = new System.Windows.Forms.Label();
            this.labelLoginLink = new System.Windows.Forms.Label();
            this.panelTextBoxPassword = new System.Windows.Forms.Panel();
            this.textBoxPassword = new System.Windows.Forms.TextBox();
            this.labelQuestionAccount = new System.Windows.Forms.Label();
            this.buttonSendRegister = new System.Windows.Forms.Button();
            this.panelTextBoxEmail = new System.Windows.Forms.Panel();
            this.textBoxEmail = new System.Windows.Forms.TextBox();
            this.iconButtonEmail = new FontAwesome.Sharp.IconButton();
            this.iconButtonPassword = new FontAwesome.Sharp.IconButton();
            this.iconButtonFirstName = new FontAwesome.Sharp.IconButton();
            this.paneltextBoxFirstName = new System.Windows.Forms.Panel();
            this.textBoxFirstName = new System.Windows.Forms.TextBox();
            this.iconButtonLastName = new FontAwesome.Sharp.IconButton();
            this.panelTextBoxLastName = new System.Windows.Forms.Panel();
            this.textBoxLastName = new System.Windows.Forms.TextBox();
            this.panelBorderlessDateTimePickerBirthdate = new System.Windows.Forms.Panel();
            this.borderlessDateTimePickerBirthdate = new SmartCart.Controls.BorderlessDateTimePicker();
            this.iconButtonBirthdate = new FontAwesome.Sharp.IconButton();
            this.iconButtonPhone = new FontAwesome.Sharp.IconButton();
            this.panelTextBoxPhone = new System.Windows.Forms.Panel();
            this.textBoxPhone = new System.Windows.Forms.TextBox();
            this.iconButtonAddress = new FontAwesome.Sharp.IconButton();
            this.panelTextBoxAddress = new System.Windows.Forms.Panel();
            this.textBoxStreet = new System.Windows.Forms.TextBox();
            this.panelTextBoxBuilding = new System.Windows.Forms.Panel();
            this.textBoxBuilding = new System.Windows.Forms.TextBox();
            this.panelTextBoxCity = new System.Windows.Forms.Panel();
            this.textBoxCity = new System.Windows.Forms.TextBox();
            this.panelTextBoxCountry = new System.Windows.Forms.Panel();
            this.textBoxCountry = new System.Windows.Forms.TextBox();
            this.panelTextBoxPostalCode = new System.Windows.Forms.Panel();
            this.textBoxPostalCode = new System.Windows.Forms.TextBox();
            this.iconButtonProfilePicture = new FontAwesome.Sharp.IconButton();
            this.panelPictureLocation = new System.Windows.Forms.Panel();
            this.textBoxProfilePictureLocation = new System.Windows.Forms.TextBox();
            this.buttonBrowsePictureLocation = new System.Windows.Forms.Button();
            this.openFileDialogPictureLocation = new System.Windows.Forms.OpenFileDialog();
            this.iconButtonShowHidePassword = new FontAwesome.Sharp.IconButton();
            this.iconButtonRole = new FontAwesome.Sharp.IconButton();
            this.panelBorderlessComboBoxRoles = new System.Windows.Forms.Panel();
            this.borderlessComboBoxRoles = new SmartCart.Components.BorderlessComboBox();
            this.panelTextBoxPassword.SuspendLayout();
            this.panelTextBoxEmail.SuspendLayout();
            this.paneltextBoxFirstName.SuspendLayout();
            this.panelTextBoxLastName.SuspendLayout();
            this.panelBorderlessDateTimePickerBirthdate.SuspendLayout();
            this.panelTextBoxPhone.SuspendLayout();
            this.panelTextBoxAddress.SuspendLayout();
            this.panelTextBoxBuilding.SuspendLayout();
            this.panelTextBoxCity.SuspendLayout();
            this.panelTextBoxCountry.SuspendLayout();
            this.panelTextBoxPostalCode.SuspendLayout();
            this.panelPictureLocation.SuspendLayout();
            this.panelBorderlessComboBoxRoles.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelTitleRegister
            // 
            this.labelTitleRegister.AutoSize = true;
            this.labelTitleRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitleRegister.Location = new System.Drawing.Point(183, 25);
            this.labelTitleRegister.Name = "labelTitleRegister";
            this.labelTitleRegister.Size = new System.Drawing.Size(168, 46);
            this.labelTitleRegister.TabIndex = 22;
            this.labelTitleRegister.Text = "Register";
            // 
            // labelLoginLink
            // 
            this.labelLoginLink.AutoSize = true;
            this.labelLoginLink.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelLoginLink.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLoginLink.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.labelLoginLink.Location = new System.Drawing.Point(338, 1798);
            this.labelLoginLink.Name = "labelLoginLink";
            this.labelLoginLink.Size = new System.Drawing.Size(80, 31);
            this.labelLoginLink.TabIndex = 25;
            this.labelLoginLink.Text = "Login";
            this.labelLoginLink.Click += new System.EventHandler(this.LabelLoginLink_Click);
            this.labelLoginLink.MouseEnter += new System.EventHandler(this.LabelLoginLink_MouseEnter);
            this.labelLoginLink.MouseLeave += new System.EventHandler(this.LabelLoginLink_MouseLeave);
            // 
            // panelTextBoxPassword
            // 
            this.panelTextBoxPassword.BackColor = System.Drawing.SystemColors.Window;
            this.panelTextBoxPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTextBoxPassword.Controls.Add(this.textBoxPassword);
            this.panelTextBoxPassword.Location = new System.Drawing.Point(66, 745);
            this.panelTextBoxPassword.Name = "panelTextBoxPassword";
            this.panelTextBoxPassword.Size = new System.Drawing.Size(344, 47);
            this.panelTextBoxPassword.TabIndex = 21;
            // 
            // textBoxPassword
            // 
            this.textBoxPassword.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxPassword.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxPassword.ForeColor = System.Drawing.Color.Gray;
            this.textBoxPassword.Location = new System.Drawing.Point(12, 6);
            this.textBoxPassword.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxPassword.Name = "textBoxPassword";
            this.textBoxPassword.Size = new System.Drawing.Size(321, 30);
            this.textBoxPassword.TabIndex = 8;
            this.textBoxPassword.Tag = "password";
            this.textBoxPassword.Text = "Enter password";
            // 
            // labelQuestionAccount
            // 
            this.labelQuestionAccount.AutoSize = true;
            this.labelQuestionAccount.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelQuestionAccount.Location = new System.Drawing.Point(109, 1798);
            this.labelQuestionAccount.Name = "labelQuestionAccount";
            this.labelQuestionAccount.Size = new System.Drawing.Size(233, 31);
            this.labelQuestionAccount.TabIndex = 24;
            this.labelQuestionAccount.Text = "Have an account?";
            // 
            // buttonSendRegister
            // 
            this.buttonSendRegister.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.buttonSendRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSendRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSendRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSendRegister.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonSendRegister.Location = new System.Drawing.Point(178, 1675);
            this.buttonSendRegister.Name = "buttonSendRegister";
            this.buttonSendRegister.Size = new System.Drawing.Size(172, 70);
            this.buttonSendRegister.TabIndex = 23;
            this.buttonSendRegister.Text = "Register";
            this.buttonSendRegister.UseVisualStyleBackColor = false;
            this.buttonSendRegister.Click += new System.EventHandler(this.ButtonSendRegister_Click);
            // 
            // panelTextBoxEmail
            // 
            this.panelTextBoxEmail.BackColor = System.Drawing.SystemColors.Window;
            this.panelTextBoxEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTextBoxEmail.Controls.Add(this.textBoxEmail);
            this.panelTextBoxEmail.Location = new System.Drawing.Point(66, 605);
            this.panelTextBoxEmail.Name = "panelTextBoxEmail";
            this.panelTextBoxEmail.Size = new System.Drawing.Size(401, 47);
            this.panelTextBoxEmail.TabIndex = 19;
            // 
            // textBoxEmail
            // 
            this.textBoxEmail.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxEmail.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxEmail.ForeColor = System.Drawing.Color.Gray;
            this.textBoxEmail.Location = new System.Drawing.Point(12, 6);
            this.textBoxEmail.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxEmail.Name = "textBoxEmail";
            this.textBoxEmail.Size = new System.Drawing.Size(378, 30);
            this.textBoxEmail.TabIndex = 8;
            this.textBoxEmail.Tag = "email";
            this.textBoxEmail.Text = "Enter email";
            // 
            // iconButtonEmail
            // 
            this.iconButtonEmail.Cursor = System.Windows.Forms.Cursors.Default;
            this.iconButtonEmail.FlatAppearance.BorderSize = 0;
            this.iconButtonEmail.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Window;
            this.iconButtonEmail.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Window;
            this.iconButtonEmail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.iconButtonEmail.ForeColor = System.Drawing.SystemColors.ControlText;
            this.iconButtonEmail.IconChar = FontAwesome.Sharp.IconChar.Envelope;
            this.iconButtonEmail.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.iconButtonEmail.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconButtonEmail.IconSize = 26;
            this.iconButtonEmail.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButtonEmail.Location = new System.Drawing.Point(34, 542);
            this.iconButtonEmail.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.iconButtonEmail.Name = "iconButtonEmail";
            this.iconButtonEmail.Padding = new System.Windows.Forms.Padding(27, 0, 0, 0);
            this.iconButtonEmail.Size = new System.Drawing.Size(182, 55);
            this.iconButtonEmail.TabIndex = 18;
            this.iconButtonEmail.Text = " Email*";
            this.iconButtonEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButtonEmail.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonEmail.UseVisualStyleBackColor = true;
            // 
            // iconButtonPassword
            // 
            this.iconButtonPassword.Cursor = System.Windows.Forms.Cursors.Default;
            this.iconButtonPassword.FlatAppearance.BorderSize = 0;
            this.iconButtonPassword.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Window;
            this.iconButtonPassword.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Window;
            this.iconButtonPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.iconButtonPassword.ForeColor = System.Drawing.SystemColors.ControlText;
            this.iconButtonPassword.IconChar = FontAwesome.Sharp.IconChar.Key;
            this.iconButtonPassword.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.iconButtonPassword.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonPassword.IconSize = 26;
            this.iconButtonPassword.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButtonPassword.Location = new System.Drawing.Point(34, 683);
            this.iconButtonPassword.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.iconButtonPassword.Name = "iconButtonPassword";
            this.iconButtonPassword.Padding = new System.Windows.Forms.Padding(27, 0, 0, 0);
            this.iconButtonPassword.Size = new System.Drawing.Size(237, 55);
            this.iconButtonPassword.TabIndex = 20;
            this.iconButtonPassword.Text = " Password*";
            this.iconButtonPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButtonPassword.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonPassword.UseVisualStyleBackColor = true;
            // 
            // iconButtonFirstName
            // 
            this.iconButtonFirstName.Cursor = System.Windows.Forms.Cursors.Default;
            this.iconButtonFirstName.FlatAppearance.BorderSize = 0;
            this.iconButtonFirstName.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Window;
            this.iconButtonFirstName.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Window;
            this.iconButtonFirstName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonFirstName.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.iconButtonFirstName.ForeColor = System.Drawing.SystemColors.ControlText;
            this.iconButtonFirstName.IconChar = FontAwesome.Sharp.IconChar.UserAlt;
            this.iconButtonFirstName.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.iconButtonFirstName.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconButtonFirstName.IconSize = 26;
            this.iconButtonFirstName.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButtonFirstName.Location = new System.Drawing.Point(34, 255);
            this.iconButtonFirstName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.iconButtonFirstName.Name = "iconButtonFirstName";
            this.iconButtonFirstName.Padding = new System.Windows.Forms.Padding(27, 0, 0, 0);
            this.iconButtonFirstName.Size = new System.Drawing.Size(237, 55);
            this.iconButtonFirstName.TabIndex = 26;
            this.iconButtonFirstName.Text = " First name*";
            this.iconButtonFirstName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButtonFirstName.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonFirstName.UseVisualStyleBackColor = true;
            // 
            // paneltextBoxFirstName
            // 
            this.paneltextBoxFirstName.BackColor = System.Drawing.SystemColors.Window;
            this.paneltextBoxFirstName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.paneltextBoxFirstName.Controls.Add(this.textBoxFirstName);
            this.paneltextBoxFirstName.Location = new System.Drawing.Point(66, 318);
            this.paneltextBoxFirstName.Name = "paneltextBoxFirstName";
            this.paneltextBoxFirstName.Size = new System.Drawing.Size(401, 47);
            this.paneltextBoxFirstName.TabIndex = 27;
            // 
            // textBoxFirstName
            // 
            this.textBoxFirstName.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxFirstName.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxFirstName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxFirstName.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxFirstName.ForeColor = System.Drawing.Color.Gray;
            this.textBoxFirstName.Location = new System.Drawing.Point(12, 6);
            this.textBoxFirstName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxFirstName.Name = "textBoxFirstName";
            this.textBoxFirstName.Size = new System.Drawing.Size(378, 30);
            this.textBoxFirstName.TabIndex = 8;
            this.textBoxFirstName.Tag = "first name";
            this.textBoxFirstName.Text = "Enter first name";
            // 
            // iconButtonLastName
            // 
            this.iconButtonLastName.Cursor = System.Windows.Forms.Cursors.Default;
            this.iconButtonLastName.FlatAppearance.BorderSize = 0;
            this.iconButtonLastName.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Window;
            this.iconButtonLastName.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Window;
            this.iconButtonLastName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonLastName.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.iconButtonLastName.ForeColor = System.Drawing.SystemColors.ControlText;
            this.iconButtonLastName.IconChar = FontAwesome.Sharp.IconChar.UserAlt;
            this.iconButtonLastName.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.iconButtonLastName.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconButtonLastName.IconSize = 26;
            this.iconButtonLastName.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButtonLastName.Location = new System.Drawing.Point(34, 397);
            this.iconButtonLastName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.iconButtonLastName.Name = "iconButtonLastName";
            this.iconButtonLastName.Padding = new System.Windows.Forms.Padding(27, 0, 0, 0);
            this.iconButtonLastName.Size = new System.Drawing.Size(237, 55);
            this.iconButtonLastName.TabIndex = 28;
            this.iconButtonLastName.Text = " Last name*";
            this.iconButtonLastName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButtonLastName.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonLastName.UseVisualStyleBackColor = true;
            // 
            // panelTextBoxLastName
            // 
            this.panelTextBoxLastName.BackColor = System.Drawing.SystemColors.Window;
            this.panelTextBoxLastName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTextBoxLastName.Controls.Add(this.textBoxLastName);
            this.panelTextBoxLastName.Location = new System.Drawing.Point(66, 462);
            this.panelTextBoxLastName.Name = "panelTextBoxLastName";
            this.panelTextBoxLastName.Size = new System.Drawing.Size(401, 47);
            this.panelTextBoxLastName.TabIndex = 29;
            // 
            // textBoxLastName
            // 
            this.textBoxLastName.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxLastName.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxLastName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxLastName.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxLastName.ForeColor = System.Drawing.Color.Gray;
            this.textBoxLastName.Location = new System.Drawing.Point(12, 6);
            this.textBoxLastName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxLastName.Name = "textBoxLastName";
            this.textBoxLastName.Size = new System.Drawing.Size(378, 30);
            this.textBoxLastName.TabIndex = 8;
            this.textBoxLastName.Tag = "last name";
            this.textBoxLastName.Text = "Enter last name";
            // 
            // panelBorderlessDateTimePickerBirthdate
            // 
            this.panelBorderlessDateTimePickerBirthdate.BackColor = System.Drawing.SystemColors.Window;
            this.panelBorderlessDateTimePickerBirthdate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelBorderlessDateTimePickerBirthdate.Controls.Add(this.borderlessDateTimePickerBirthdate);
            this.panelBorderlessDateTimePickerBirthdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panelBorderlessDateTimePickerBirthdate.Location = new System.Drawing.Point(66, 888);
            this.panelBorderlessDateTimePickerBirthdate.Name = "panelBorderlessDateTimePickerBirthdate";
            this.panelBorderlessDateTimePickerBirthdate.Size = new System.Drawing.Size(401, 47);
            this.panelBorderlessDateTimePickerBirthdate.TabIndex = 31;
            this.panelBorderlessDateTimePickerBirthdate.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PanelBorderlessDateTimePickerBirthdate_MouseDown);
            // 
            // borderlessDateTimePickerBirthdate
            // 
            this.borderlessDateTimePickerBirthdate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.borderlessDateTimePickerBirthdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.borderlessDateTimePickerBirthdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.borderlessDateTimePickerBirthdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.borderlessDateTimePickerBirthdate.Location = new System.Drawing.Point(8, 3);
            this.borderlessDateTimePickerBirthdate.Name = "borderlessDateTimePickerBirthdate";
            this.borderlessDateTimePickerBirthdate.Size = new System.Drawing.Size(390, 37);
            this.borderlessDateTimePickerBirthdate.TabIndex = 32;
            this.borderlessDateTimePickerBirthdate.Tag = "birthdate";
            this.borderlessDateTimePickerBirthdate.Value = new System.DateTime(2025, 1, 1, 0, 0, 0, 0);
            // 
            // iconButtonBirthdate
            // 
            this.iconButtonBirthdate.Cursor = System.Windows.Forms.Cursors.Default;
            this.iconButtonBirthdate.FlatAppearance.BorderSize = 0;
            this.iconButtonBirthdate.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Window;
            this.iconButtonBirthdate.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Window;
            this.iconButtonBirthdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonBirthdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.iconButtonBirthdate.ForeColor = System.Drawing.SystemColors.ControlText;
            this.iconButtonBirthdate.IconChar = FontAwesome.Sharp.IconChar.CalendarDay;
            this.iconButtonBirthdate.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.iconButtonBirthdate.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonBirthdate.IconSize = 26;
            this.iconButtonBirthdate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButtonBirthdate.Location = new System.Drawing.Point(34, 825);
            this.iconButtonBirthdate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.iconButtonBirthdate.Name = "iconButtonBirthdate";
            this.iconButtonBirthdate.Padding = new System.Windows.Forms.Padding(27, 0, 0, 0);
            this.iconButtonBirthdate.Size = new System.Drawing.Size(225, 55);
            this.iconButtonBirthdate.TabIndex = 30;
            this.iconButtonBirthdate.Text = " Birthdate*";
            this.iconButtonBirthdate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButtonBirthdate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonBirthdate.UseVisualStyleBackColor = true;
            // 
            // iconButtonPhone
            // 
            this.iconButtonPhone.Cursor = System.Windows.Forms.Cursors.Default;
            this.iconButtonPhone.FlatAppearance.BorderSize = 0;
            this.iconButtonPhone.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Window;
            this.iconButtonPhone.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Window;
            this.iconButtonPhone.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonPhone.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.iconButtonPhone.ForeColor = System.Drawing.SystemColors.ControlText;
            this.iconButtonPhone.IconChar = FontAwesome.Sharp.IconChar.Phone;
            this.iconButtonPhone.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.iconButtonPhone.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconButtonPhone.IconSize = 26;
            this.iconButtonPhone.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButtonPhone.Location = new System.Drawing.Point(34, 1363);
            this.iconButtonPhone.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.iconButtonPhone.Name = "iconButtonPhone";
            this.iconButtonPhone.Padding = new System.Windows.Forms.Padding(27, 0, 0, 0);
            this.iconButtonPhone.Size = new System.Drawing.Size(198, 55);
            this.iconButtonPhone.TabIndex = 34;
            this.iconButtonPhone.Text = " Phone";
            this.iconButtonPhone.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButtonPhone.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonPhone.UseVisualStyleBackColor = true;
            // 
            // panelTextBoxPhone
            // 
            this.panelTextBoxPhone.BackColor = System.Drawing.SystemColors.Window;
            this.panelTextBoxPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTextBoxPhone.Controls.Add(this.textBoxPhone);
            this.panelTextBoxPhone.Location = new System.Drawing.Point(66, 1426);
            this.panelTextBoxPhone.Name = "panelTextBoxPhone";
            this.panelTextBoxPhone.Size = new System.Drawing.Size(401, 47);
            this.panelTextBoxPhone.TabIndex = 35;
            // 
            // textBoxPhone
            // 
            this.textBoxPhone.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxPhone.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxPhone.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxPhone.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxPhone.ForeColor = System.Drawing.Color.Gray;
            this.textBoxPhone.Location = new System.Drawing.Point(12, 6);
            this.textBoxPhone.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxPhone.Name = "textBoxPhone";
            this.textBoxPhone.Size = new System.Drawing.Size(378, 30);
            this.textBoxPhone.TabIndex = 8;
            this.textBoxPhone.Tag = "phone";
            this.textBoxPhone.Text = "Enter phone";
            // 
            // iconButtonAddress
            // 
            this.iconButtonAddress.Cursor = System.Windows.Forms.Cursors.Default;
            this.iconButtonAddress.FlatAppearance.BorderSize = 0;
            this.iconButtonAddress.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Window;
            this.iconButtonAddress.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Window;
            this.iconButtonAddress.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.iconButtonAddress.ForeColor = System.Drawing.SystemColors.ControlText;
            this.iconButtonAddress.IconChar = FontAwesome.Sharp.IconChar.MapPin;
            this.iconButtonAddress.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.iconButtonAddress.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonAddress.IconSize = 26;
            this.iconButtonAddress.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButtonAddress.Location = new System.Drawing.Point(34, 970);
            this.iconButtonAddress.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.iconButtonAddress.Name = "iconButtonAddress";
            this.iconButtonAddress.Padding = new System.Windows.Forms.Padding(27, 0, 0, 0);
            this.iconButtonAddress.Size = new System.Drawing.Size(225, 55);
            this.iconButtonAddress.TabIndex = 32;
            this.iconButtonAddress.Text = " Address";
            this.iconButtonAddress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButtonAddress.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonAddress.UseVisualStyleBackColor = true;
            // 
            // panelTextBoxAddress
            // 
            this.panelTextBoxAddress.BackColor = System.Drawing.SystemColors.Window;
            this.panelTextBoxAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTextBoxAddress.Controls.Add(this.textBoxStreet);
            this.panelTextBoxAddress.Location = new System.Drawing.Point(66, 1032);
            this.panelTextBoxAddress.Name = "panelTextBoxAddress";
            this.panelTextBoxAddress.Size = new System.Drawing.Size(401, 47);
            this.panelTextBoxAddress.TabIndex = 33;
            // 
            // textBoxStreet
            // 
            this.textBoxStreet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxStreet.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxStreet.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxStreet.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxStreet.ForeColor = System.Drawing.Color.Gray;
            this.textBoxStreet.Location = new System.Drawing.Point(12, 6);
            this.textBoxStreet.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxStreet.Name = "textBoxStreet";
            this.textBoxStreet.Size = new System.Drawing.Size(378, 30);
            this.textBoxStreet.TabIndex = 8;
            this.textBoxStreet.Tag = "street";
            this.textBoxStreet.Text = "Enter street";
            // 
            // panelTextBoxBuilding
            // 
            this.panelTextBoxBuilding.BackColor = System.Drawing.SystemColors.Window;
            this.panelTextBoxBuilding.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTextBoxBuilding.Controls.Add(this.textBoxBuilding);
            this.panelTextBoxBuilding.Location = new System.Drawing.Point(66, 1095);
            this.panelTextBoxBuilding.Name = "panelTextBoxBuilding";
            this.panelTextBoxBuilding.Size = new System.Drawing.Size(401, 47);
            this.panelTextBoxBuilding.TabIndex = 36;
            // 
            // textBoxBuilding
            // 
            this.textBoxBuilding.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxBuilding.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxBuilding.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxBuilding.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxBuilding.ForeColor = System.Drawing.Color.Gray;
            this.textBoxBuilding.Location = new System.Drawing.Point(12, 6);
            this.textBoxBuilding.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxBuilding.Name = "textBoxBuilding";
            this.textBoxBuilding.Size = new System.Drawing.Size(378, 30);
            this.textBoxBuilding.TabIndex = 8;
            this.textBoxBuilding.Tag = "building";
            this.textBoxBuilding.Text = "Enter building";
            // 
            // panelTextBoxCity
            // 
            this.panelTextBoxCity.BackColor = System.Drawing.SystemColors.Window;
            this.panelTextBoxCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTextBoxCity.Controls.Add(this.textBoxCity);
            this.panelTextBoxCity.Location = new System.Drawing.Point(66, 1158);
            this.panelTextBoxCity.Name = "panelTextBoxCity";
            this.panelTextBoxCity.Size = new System.Drawing.Size(401, 47);
            this.panelTextBoxCity.TabIndex = 37;
            // 
            // textBoxCity
            // 
            this.textBoxCity.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxCity.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxCity.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxCity.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxCity.ForeColor = System.Drawing.Color.Gray;
            this.textBoxCity.Location = new System.Drawing.Point(12, 6);
            this.textBoxCity.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxCity.Name = "textBoxCity";
            this.textBoxCity.Size = new System.Drawing.Size(378, 30);
            this.textBoxCity.TabIndex = 8;
            this.textBoxCity.Tag = "city";
            this.textBoxCity.Text = "Enter city";
            // 
            // panelTextBoxCountry
            // 
            this.panelTextBoxCountry.BackColor = System.Drawing.SystemColors.Window;
            this.panelTextBoxCountry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTextBoxCountry.Controls.Add(this.textBoxCountry);
            this.panelTextBoxCountry.Location = new System.Drawing.Point(66, 1283);
            this.panelTextBoxCountry.Name = "panelTextBoxCountry";
            this.panelTextBoxCountry.Size = new System.Drawing.Size(401, 47);
            this.panelTextBoxCountry.TabIndex = 39;
            // 
            // textBoxCountry
            // 
            this.textBoxCountry.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxCountry.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxCountry.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxCountry.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxCountry.ForeColor = System.Drawing.Color.Gray;
            this.textBoxCountry.Location = new System.Drawing.Point(12, 6);
            this.textBoxCountry.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxCountry.Name = "textBoxCountry";
            this.textBoxCountry.Size = new System.Drawing.Size(378, 30);
            this.textBoxCountry.TabIndex = 8;
            this.textBoxCountry.Tag = "country";
            this.textBoxCountry.Text = "Enter country";
            // 
            // panelTextBoxPostalCode
            // 
            this.panelTextBoxPostalCode.BackColor = System.Drawing.SystemColors.Window;
            this.panelTextBoxPostalCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTextBoxPostalCode.Controls.Add(this.textBoxPostalCode);
            this.panelTextBoxPostalCode.Location = new System.Drawing.Point(66, 1220);
            this.panelTextBoxPostalCode.Name = "panelTextBoxPostalCode";
            this.panelTextBoxPostalCode.Size = new System.Drawing.Size(401, 47);
            this.panelTextBoxPostalCode.TabIndex = 38;
            // 
            // textBoxPostalCode
            // 
            this.textBoxPostalCode.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxPostalCode.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxPostalCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxPostalCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxPostalCode.ForeColor = System.Drawing.Color.Gray;
            this.textBoxPostalCode.Location = new System.Drawing.Point(12, 6);
            this.textBoxPostalCode.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxPostalCode.Name = "textBoxPostalCode";
            this.textBoxPostalCode.Size = new System.Drawing.Size(378, 30);
            this.textBoxPostalCode.TabIndex = 8;
            this.textBoxPostalCode.Tag = "postal code";
            this.textBoxPostalCode.Text = "Enter postal code";
            // 
            // iconButtonProfilePicture
            // 
            this.iconButtonProfilePicture.Cursor = System.Windows.Forms.Cursors.Default;
            this.iconButtonProfilePicture.FlatAppearance.BorderSize = 0;
            this.iconButtonProfilePicture.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Window;
            this.iconButtonProfilePicture.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Window;
            this.iconButtonProfilePicture.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonProfilePicture.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.iconButtonProfilePicture.ForeColor = System.Drawing.SystemColors.ControlText;
            this.iconButtonProfilePicture.IconChar = FontAwesome.Sharp.IconChar.Image;
            this.iconButtonProfilePicture.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.iconButtonProfilePicture.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconButtonProfilePicture.IconSize = 26;
            this.iconButtonProfilePicture.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButtonProfilePicture.Location = new System.Drawing.Point(34, 1506);
            this.iconButtonProfilePicture.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.iconButtonProfilePicture.Name = "iconButtonProfilePicture";
            this.iconButtonProfilePicture.Padding = new System.Windows.Forms.Padding(27, 0, 0, 0);
            this.iconButtonProfilePicture.Size = new System.Drawing.Size(279, 55);
            this.iconButtonProfilePicture.TabIndex = 40;
            this.iconButtonProfilePicture.Text = " Profile picture";
            this.iconButtonProfilePicture.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButtonProfilePicture.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonProfilePicture.UseVisualStyleBackColor = true;
            // 
            // panelPictureLocation
            // 
            this.panelPictureLocation.BackColor = System.Drawing.SystemColors.Window;
            this.panelPictureLocation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelPictureLocation.Controls.Add(this.textBoxProfilePictureLocation);
            this.panelPictureLocation.Location = new System.Drawing.Point(66, 1568);
            this.panelPictureLocation.Name = "panelPictureLocation";
            this.panelPictureLocation.Size = new System.Drawing.Size(344, 47);
            this.panelPictureLocation.TabIndex = 41;
            // 
            // textBoxProfilePictureLocation
            // 
            this.textBoxProfilePictureLocation.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxProfilePictureLocation.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxProfilePictureLocation.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxProfilePictureLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxProfilePictureLocation.ForeColor = System.Drawing.Color.Gray;
            this.textBoxProfilePictureLocation.Location = new System.Drawing.Point(12, 6);
            this.textBoxProfilePictureLocation.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxProfilePictureLocation.Name = "textBoxProfilePictureLocation";
            this.textBoxProfilePictureLocation.ReadOnly = true;
            this.textBoxProfilePictureLocation.Size = new System.Drawing.Size(321, 30);
            this.textBoxProfilePictureLocation.TabIndex = 8;
            this.textBoxProfilePictureLocation.Tag = "picture location";
            this.textBoxProfilePictureLocation.Text = "Choose picture location";
            // 
            // buttonBrowsePictureLocation
            // 
            this.buttonBrowsePictureLocation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonBrowsePictureLocation.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.buttonBrowsePictureLocation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBrowsePictureLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonBrowsePictureLocation.Location = new System.Drawing.Point(423, 1568);
            this.buttonBrowsePictureLocation.Name = "buttonBrowsePictureLocation";
            this.buttonBrowsePictureLocation.Size = new System.Drawing.Size(44, 46);
            this.buttonBrowsePictureLocation.TabIndex = 42;
            this.buttonBrowsePictureLocation.Text = "...";
            this.buttonBrowsePictureLocation.UseVisualStyleBackColor = true;
            this.buttonBrowsePictureLocation.Click += new System.EventHandler(this.ButtonBrowsePictureLocation_Click);
            // 
            // openFileDialogPictureLocation
            // 
            this.openFileDialogPictureLocation.FileName = "Profile Picture";
            this.openFileDialogPictureLocation.Title = "Choose Profile Picture";
            // 
            // iconButtonShowHidePassword
            // 
            this.iconButtonShowHidePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.iconButtonShowHidePassword.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.iconButtonShowHidePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonShowHidePassword.IconChar = FontAwesome.Sharp.IconChar.EyeSlash;
            this.iconButtonShowHidePassword.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.iconButtonShowHidePassword.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconButtonShowHidePassword.IconSize = 26;
            this.iconButtonShowHidePassword.Location = new System.Drawing.Point(423, 745);
            this.iconButtonShowHidePassword.Name = "iconButtonShowHidePassword";
            this.iconButtonShowHidePassword.Size = new System.Drawing.Size(44, 46);
            this.iconButtonShowHidePassword.TabIndex = 45;
            this.iconButtonShowHidePassword.UseVisualStyleBackColor = true;
            this.iconButtonShowHidePassword.Click += new System.EventHandler(this.IconButtonShowHidePassword_Click);
            // 
            // iconButtonRole
            // 
            this.iconButtonRole.Cursor = System.Windows.Forms.Cursors.Default;
            this.iconButtonRole.FlatAppearance.BorderSize = 0;
            this.iconButtonRole.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Window;
            this.iconButtonRole.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Window;
            this.iconButtonRole.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonRole.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.iconButtonRole.ForeColor = System.Drawing.SystemColors.ControlText;
            this.iconButtonRole.IconChar = FontAwesome.Sharp.IconChar.Users;
            this.iconButtonRole.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.iconButtonRole.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconButtonRole.IconSize = 26;
            this.iconButtonRole.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButtonRole.Location = new System.Drawing.Point(34, 115);
            this.iconButtonRole.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.iconButtonRole.Name = "iconButtonRole";
            this.iconButtonRole.Padding = new System.Windows.Forms.Padding(27, 0, 0, 0);
            this.iconButtonRole.Size = new System.Drawing.Size(237, 55);
            this.iconButtonRole.TabIndex = 46;
            this.iconButtonRole.Text = " Role*";
            this.iconButtonRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButtonRole.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonRole.UseVisualStyleBackColor = true;
            // 
            // panelBorderlessComboBoxRoles
            // 
            this.panelBorderlessComboBoxRoles.BackColor = System.Drawing.SystemColors.Window;
            this.panelBorderlessComboBoxRoles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelBorderlessComboBoxRoles.Controls.Add(this.borderlessComboBoxRoles);
            this.panelBorderlessComboBoxRoles.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panelBorderlessComboBoxRoles.Location = new System.Drawing.Point(66, 177);
            this.panelBorderlessComboBoxRoles.Name = "panelBorderlessComboBoxRoles";
            this.panelBorderlessComboBoxRoles.Size = new System.Drawing.Size(401, 47);
            this.panelBorderlessComboBoxRoles.TabIndex = 47;
            this.panelBorderlessComboBoxRoles.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PanelBorderlessComboBoxRoles_MouseDown);
            // 
            // borderlessComboBoxRoles
            // 
            this.borderlessComboBoxRoles.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.borderlessComboBoxRoles.Cursor = System.Windows.Forms.Cursors.Hand;
            this.borderlessComboBoxRoles.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.borderlessComboBoxRoles.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.borderlessComboBoxRoles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.borderlessComboBoxRoles.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.borderlessComboBoxRoles.ForeColor = System.Drawing.Color.Black;
            this.borderlessComboBoxRoles.FormattingEnabled = true;
            this.borderlessComboBoxRoles.ItemHeight = 32;
            this.borderlessComboBoxRoles.Location = new System.Drawing.Point(-3, 2);
            this.borderlessComboBoxRoles.Name = "borderlessComboBoxRoles";
            this.borderlessComboBoxRoles.Size = new System.Drawing.Size(400, 38);
            this.borderlessComboBoxRoles.TabIndex = 20;
            this.borderlessComboBoxRoles.SelectedIndexChanged += new System.EventHandler(this.BorderlessComboBoxRoles_SelectedIndexChanged);
            // 
            // RegisterViewModel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.panelBorderlessComboBoxRoles);
            this.Controls.Add(this.iconButtonRole);
            this.Controls.Add(this.iconButtonShowHidePassword);
            this.Controls.Add(this.buttonBrowsePictureLocation);
            this.Controls.Add(this.iconButtonProfilePicture);
            this.Controls.Add(this.panelPictureLocation);
            this.Controls.Add(this.panelTextBoxCountry);
            this.Controls.Add(this.panelTextBoxCity);
            this.Controls.Add(this.panelTextBoxPostalCode);
            this.Controls.Add(this.panelTextBoxBuilding);
            this.Controls.Add(this.iconButtonPhone);
            this.Controls.Add(this.panelTextBoxPhone);
            this.Controls.Add(this.iconButtonAddress);
            this.Controls.Add(this.panelTextBoxAddress);
            this.Controls.Add(this.panelBorderlessDateTimePickerBirthdate);
            this.Controls.Add(this.iconButtonBirthdate);
            this.Controls.Add(this.iconButtonLastName);
            this.Controls.Add(this.panelTextBoxLastName);
            this.Controls.Add(this.iconButtonFirstName);
            this.Controls.Add(this.paneltextBoxFirstName);
            this.Controls.Add(this.labelTitleRegister);
            this.Controls.Add(this.labelLoginLink);
            this.Controls.Add(this.panelTextBoxPassword);
            this.Controls.Add(this.iconButtonEmail);
            this.Controls.Add(this.labelQuestionAccount);
            this.Controls.Add(this.buttonSendRegister);
            this.Controls.Add(this.panelTextBoxEmail);
            this.Controls.Add(this.iconButtonPassword);
            this.Name = "RegisterViewModel";
            this.Size = new System.Drawing.Size(537, 1885);
            this.panelTextBoxPassword.ResumeLayout(false);
            this.panelTextBoxPassword.PerformLayout();
            this.panelTextBoxEmail.ResumeLayout(false);
            this.panelTextBoxEmail.PerformLayout();
            this.paneltextBoxFirstName.ResumeLayout(false);
            this.paneltextBoxFirstName.PerformLayout();
            this.panelTextBoxLastName.ResumeLayout(false);
            this.panelTextBoxLastName.PerformLayout();
            this.panelBorderlessDateTimePickerBirthdate.ResumeLayout(false);
            this.panelTextBoxPhone.ResumeLayout(false);
            this.panelTextBoxPhone.PerformLayout();
            this.panelTextBoxAddress.ResumeLayout(false);
            this.panelTextBoxAddress.PerformLayout();
            this.panelTextBoxBuilding.ResumeLayout(false);
            this.panelTextBoxBuilding.PerformLayout();
            this.panelTextBoxCity.ResumeLayout(false);
            this.panelTextBoxCity.PerformLayout();
            this.panelTextBoxCountry.ResumeLayout(false);
            this.panelTextBoxCountry.PerformLayout();
            this.panelTextBoxPostalCode.ResumeLayout(false);
            this.panelTextBoxPostalCode.PerformLayout();
            this.panelPictureLocation.ResumeLayout(false);
            this.panelPictureLocation.PerformLayout();
            this.panelBorderlessComboBoxRoles.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelTitleRegister;
        private System.Windows.Forms.Label labelLoginLink;
        private System.Windows.Forms.Panel panelTextBoxPassword;
        private System.Windows.Forms.TextBox textBoxPassword;
        private FontAwesome.Sharp.IconButton iconButtonEmail;
        private System.Windows.Forms.Label labelQuestionAccount;
        private System.Windows.Forms.Button buttonSendRegister;
        private System.Windows.Forms.Panel panelTextBoxEmail;
        private System.Windows.Forms.TextBox textBoxEmail;
        private FontAwesome.Sharp.IconButton iconButtonPassword;
        private FontAwesome.Sharp.IconButton iconButtonFirstName;
        private System.Windows.Forms.Panel paneltextBoxFirstName;
        private System.Windows.Forms.TextBox textBoxFirstName;
        private FontAwesome.Sharp.IconButton iconButtonLastName;
        private System.Windows.Forms.Panel panelTextBoxLastName;
        private System.Windows.Forms.TextBox textBoxLastName;
        private System.Windows.Forms.Panel panelBorderlessDateTimePickerBirthdate;
        private FontAwesome.Sharp.IconButton iconButtonBirthdate;
        private Controls.BorderlessDateTimePicker borderlessDateTimePickerBirthdate;
        private FontAwesome.Sharp.IconButton iconButtonPhone;
        private System.Windows.Forms.Panel panelTextBoxPhone;
        private System.Windows.Forms.TextBox textBoxPhone;
        private FontAwesome.Sharp.IconButton iconButtonAddress;
        private System.Windows.Forms.Panel panelTextBoxAddress;
        private System.Windows.Forms.TextBox textBoxStreet;
        private System.Windows.Forms.Panel panelTextBoxBuilding;
        private System.Windows.Forms.TextBox textBoxBuilding;
        private System.Windows.Forms.Panel panelTextBoxCity;
        private System.Windows.Forms.TextBox textBoxCity;
        private System.Windows.Forms.Panel panelTextBoxCountry;
        private System.Windows.Forms.TextBox textBoxCountry;
        private System.Windows.Forms.Panel panelTextBoxPostalCode;
        private System.Windows.Forms.TextBox textBoxPostalCode;
        private FontAwesome.Sharp.IconButton iconButtonProfilePicture;
        private System.Windows.Forms.Panel panelPictureLocation;
        private System.Windows.Forms.TextBox textBoxProfilePictureLocation;
        private System.Windows.Forms.Button buttonBrowsePictureLocation;
        private System.Windows.Forms.OpenFileDialog openFileDialogPictureLocation;
        private FontAwesome.Sharp.IconButton iconButtonShowHidePassword;
        private FontAwesome.Sharp.IconButton iconButtonRole;
        private System.Windows.Forms.Panel panelBorderlessComboBoxRoles;
        private SmartCart.Components.BorderlessComboBox borderlessComboBoxRoles;
    }
}
