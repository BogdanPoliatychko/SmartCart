namespace SmartCart.ViewModel
{
    partial class ProfileViewModel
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
            this.labelTitleProfile = new System.Windows.Forms.Label();
            this.buttonSendLogout = new System.Windows.Forms.Button();
            this.labelGreetingUser = new System.Windows.Forms.Label();
            this.buttonShoppingListHistory = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelTitleProfile
            // 
            this.labelTitleProfile.AutoSize = true;
            this.labelTitleProfile.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitleProfile.Location = new System.Drawing.Point(233, 24);
            this.labelTitleProfile.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelTitleProfile.Name = "labelTitleProfile";
            this.labelTitleProfile.Size = new System.Drawing.Size(134, 46);
            this.labelTitleProfile.TabIndex = 23;
            this.labelTitleProfile.Text = "Profile";
            // 
            // buttonSendLogout
            // 
            this.buttonSendLogout.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.buttonSendLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSendLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSendLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSendLogout.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonSendLogout.Location = new System.Drawing.Point(219, 358);
            this.buttonSendLogout.Margin = new System.Windows.Forms.Padding(2);
            this.buttonSendLogout.Name = "buttonSendLogout";
            this.buttonSendLogout.Size = new System.Drawing.Size(155, 70);
            this.buttonSendLogout.TabIndex = 24;
            this.buttonSendLogout.Text = "Logout";
            this.buttonSendLogout.UseVisualStyleBackColor = false;
            this.buttonSendLogout.Click += new System.EventHandler(this.ButtonSendLogout_Click);
            // 
            // labelGreetingUser
            // 
            this.labelGreetingUser.AutoSize = true;
            this.labelGreetingUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelGreetingUser.Location = new System.Drawing.Point(208, 146);
            this.labelGreetingUser.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelGreetingUser.Name = "labelGreetingUser";
            this.labelGreetingUser.Size = new System.Drawing.Size(178, 37);
            this.labelGreetingUser.TabIndex = 25;
            this.labelGreetingUser.Text = "Hello, user!";
            // 
            // buttonShoppingListHistory
            // 
            this.buttonShoppingListHistory.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.buttonShoppingListHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonShoppingListHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonShoppingListHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonShoppingListHistory.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonShoppingListHistory.Location = new System.Drawing.Point(133, 254);
            this.buttonShoppingListHistory.Margin = new System.Windows.Forms.Padding(2);
            this.buttonShoppingListHistory.Name = "buttonShoppingListHistory";
            this.buttonShoppingListHistory.Size = new System.Drawing.Size(326, 70);
            this.buttonShoppingListHistory.TabIndex = 26;
            this.buttonShoppingListHistory.Text = "Shopping List History";
            this.buttonShoppingListHistory.UseVisualStyleBackColor = false;
            this.buttonShoppingListHistory.Click += new System.EventHandler(this.ButtonShoppingListHistory_Click);
            // 
            // ProfileViewModel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.buttonShoppingListHistory);
            this.Controls.Add(this.labelGreetingUser);
            this.Controls.Add(this.buttonSendLogout);
            this.Controls.Add(this.labelTitleProfile);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ProfileViewModel";
            this.Size = new System.Drawing.Size(600, 490);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelTitleProfile;
        private System.Windows.Forms.Button buttonSendLogout;
        private System.Windows.Forms.Label labelGreetingUser;
        private System.Windows.Forms.Button buttonShoppingListHistory;
    }
}
