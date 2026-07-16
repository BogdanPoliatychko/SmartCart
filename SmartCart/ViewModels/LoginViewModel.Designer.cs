namespace SmartCart.ViewModel
{
    partial class LoginViewModel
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
            this.labelTitleLogin = new System.Windows.Forms.Label();
            this.buttonSendLogin = new System.Windows.Forms.Button();
            this.panelTextBoxEmail = new System.Windows.Forms.Panel();
            this.textBoxEmail = new System.Windows.Forms.TextBox();
            this.panelTextBoxPassword = new System.Windows.Forms.Panel();
            this.textBoxPassword = new System.Windows.Forms.TextBox();
            this.labelQuestionAccount = new System.Windows.Forms.Label();
            this.labelRegisterLink = new System.Windows.Forms.Label();
            this.iconButtonShowHidePassword = new FontAwesome.Sharp.IconButton();
            this.iconButtonEmail = new FontAwesome.Sharp.IconButton();
            this.iconButtonPassword = new FontAwesome.Sharp.IconButton();
            this.checkBoxRememberUser = new System.Windows.Forms.CheckBox();
            this.panelTextBoxEmail.SuspendLayout();
            this.panelTextBoxPassword.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelTitleLogin
            // 
            this.labelTitleLogin.AutoSize = true;
            this.labelTitleLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitleLogin.Location = new System.Drawing.Point(206, 24);
            this.labelTitleLogin.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelTitleLogin.Name = "labelTitleLogin";
            this.labelTitleLogin.Size = new System.Drawing.Size(118, 46);
            this.labelTitleLogin.TabIndex = 14;
            this.labelTitleLogin.Text = "Login";
            // 
            // buttonSendLogin
            // 
            this.buttonSendLogin.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.buttonSendLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSendLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSendLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSendLogin.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonSendLogin.Location = new System.Drawing.Point(201, 490);
            this.buttonSendLogin.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonSendLogin.Name = "buttonSendLogin";
            this.buttonSendLogin.Size = new System.Drawing.Size(136, 70);
            this.buttonSendLogin.TabIndex = 15;
            this.buttonSendLogin.Text = "Login";
            this.buttonSendLogin.UseVisualStyleBackColor = false;
            this.buttonSendLogin.Click += new System.EventHandler(this.ButtonSendLogin_Click);
            // 
            // panelTextBoxEmail
            // 
            this.panelTextBoxEmail.BackColor = System.Drawing.SystemColors.Window;
            this.panelTextBoxEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTextBoxEmail.Controls.Add(this.textBoxEmail);
            this.panelTextBoxEmail.Location = new System.Drawing.Point(65, 178);
            this.panelTextBoxEmail.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelTextBoxEmail.Name = "panelTextBoxEmail";
            this.panelTextBoxEmail.Size = new System.Drawing.Size(401, 46);
            this.panelTextBoxEmail.TabIndex = 10;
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
            this.textBoxEmail.Location = new System.Drawing.Point(11, 6);
            this.textBoxEmail.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxEmail.Name = "textBoxEmail";
            this.textBoxEmail.Size = new System.Drawing.Size(379, 30);
            this.textBoxEmail.TabIndex = 8;
            this.textBoxEmail.Tag = "email";
            this.textBoxEmail.Text = "Enter email";
            // 
            // panelTextBoxPassword
            // 
            this.panelTextBoxPassword.BackColor = System.Drawing.SystemColors.Window;
            this.panelTextBoxPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTextBoxPassword.Controls.Add(this.textBoxPassword);
            this.panelTextBoxPassword.Location = new System.Drawing.Point(65, 317);
            this.panelTextBoxPassword.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelTextBoxPassword.Name = "panelTextBoxPassword";
            this.panelTextBoxPassword.Size = new System.Drawing.Size(344, 46);
            this.panelTextBoxPassword.TabIndex = 12;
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
            this.textBoxPassword.Location = new System.Drawing.Point(11, 6);
            this.textBoxPassword.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxPassword.Name = "textBoxPassword";
            this.textBoxPassword.Size = new System.Drawing.Size(322, 30);
            this.textBoxPassword.TabIndex = 8;
            this.textBoxPassword.Tag = "password";
            this.textBoxPassword.Text = "Enter password";
            // 
            // labelQuestionAccount
            // 
            this.labelQuestionAccount.AutoSize = true;
            this.labelQuestionAccount.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelQuestionAccount.Location = new System.Drawing.Point(124, 609);
            this.labelQuestionAccount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelQuestionAccount.Name = "labelQuestionAccount";
            this.labelQuestionAccount.Size = new System.Drawing.Size(167, 31);
            this.labelQuestionAccount.TabIndex = 16;
            this.labelQuestionAccount.Text = "No account?";
            // 
            // labelRegisterLink
            // 
            this.labelRegisterLink.AutoSize = true;
            this.labelRegisterLink.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelRegisterLink.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRegisterLink.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.labelRegisterLink.Location = new System.Drawing.Point(287, 609);
            this.labelRegisterLink.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelRegisterLink.Name = "labelRegisterLink";
            this.labelRegisterLink.Size = new System.Drawing.Size(116, 31);
            this.labelRegisterLink.TabIndex = 17;
            this.labelRegisterLink.Text = "Register";
            this.labelRegisterLink.Click += new System.EventHandler(this.LabelRegisterLink_Click);
            this.labelRegisterLink.MouseEnter += new System.EventHandler(this.LabelRegisterLink_MouseEnter);
            this.labelRegisterLink.MouseLeave += new System.EventHandler(this.LabelRegisterLink_MouseLeave);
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
            this.iconButtonShowHidePassword.Location = new System.Drawing.Point(422, 317);
            this.iconButtonShowHidePassword.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.iconButtonShowHidePassword.Name = "iconButtonShowHidePassword";
            this.iconButtonShowHidePassword.Size = new System.Drawing.Size(44, 46);
            this.iconButtonShowHidePassword.TabIndex = 44;
            this.iconButtonShowHidePassword.UseVisualStyleBackColor = true;
            this.iconButtonShowHidePassword.Click += new System.EventHandler(this.IconButtonShowHidePassword_Click);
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
            this.iconButtonEmail.Location = new System.Drawing.Point(34, 114);
            this.iconButtonEmail.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.iconButtonEmail.Name = "iconButtonEmail";
            this.iconButtonEmail.Padding = new System.Windows.Forms.Padding(26, 0, 0, 0);
            this.iconButtonEmail.Size = new System.Drawing.Size(182, 56);
            this.iconButtonEmail.TabIndex = 9;
            this.iconButtonEmail.Text = " Email";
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
            this.iconButtonPassword.Location = new System.Drawing.Point(34, 256);
            this.iconButtonPassword.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.iconButtonPassword.Name = "iconButtonPassword";
            this.iconButtonPassword.Padding = new System.Windows.Forms.Padding(26, 0, 0, 0);
            this.iconButtonPassword.Size = new System.Drawing.Size(237, 56);
            this.iconButtonPassword.TabIndex = 11;
            this.iconButtonPassword.Text = " Password";
            this.iconButtonPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButtonPassword.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonPassword.UseVisualStyleBackColor = true;
            // 
            // checkBoxRememberUser
            // 
            this.checkBoxRememberUser.AutoSize = true;
            this.checkBoxRememberUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBoxRememberUser.Location = new System.Drawing.Point(70, 404);
            this.checkBoxRememberUser.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.checkBoxRememberUser.Name = "checkBoxRememberUser";
            this.checkBoxRememberUser.Size = new System.Drawing.Size(224, 35);
            this.checkBoxRememberUser.TabIndex = 45;
            this.checkBoxRememberUser.Text = " Remember me";
            this.checkBoxRememberUser.UseVisualStyleBackColor = true;
            // 
            // LoginViewModel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.checkBoxRememberUser);
            this.Controls.Add(this.iconButtonShowHidePassword);
            this.Controls.Add(this.labelTitleLogin);
            this.Controls.Add(this.labelRegisterLink);
            this.Controls.Add(this.panelTextBoxPassword);
            this.Controls.Add(this.iconButtonEmail);
            this.Controls.Add(this.labelQuestionAccount);
            this.Controls.Add(this.buttonSendLogin);
            this.Controls.Add(this.panelTextBoxEmail);
            this.Controls.Add(this.iconButtonPassword);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "LoginViewModel";
            this.Size = new System.Drawing.Size(537, 681);
            this.panelTextBoxEmail.ResumeLayout(false);
            this.panelTextBoxEmail.PerformLayout();
            this.panelTextBoxPassword.ResumeLayout(false);
            this.panelTextBoxPassword.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label labelTitleLogin;
        private System.Windows.Forms.Button buttonSendLogin;
        private FontAwesome.Sharp.IconButton iconButtonEmail;
        private System.Windows.Forms.Panel panelTextBoxEmail;
        private System.Windows.Forms.TextBox textBoxEmail;
        private System.Windows.Forms.Panel panelTextBoxPassword;
        private System.Windows.Forms.TextBox textBoxPassword;
        private FontAwesome.Sharp.IconButton iconButtonPassword;
        private System.Windows.Forms.Label labelQuestionAccount;
        private System.Windows.Forms.Label labelRegisterLink;
        private FontAwesome.Sharp.IconButton iconButtonShowHidePassword;
        private System.Windows.Forms.CheckBox checkBoxRememberUser;
    }
}
