namespace SmartCart.Views
{
    partial class ProfileView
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelProfileDisplay = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // panelProfileDisplay
            // 
            this.panelProfileDisplay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelProfileDisplay.Location = new System.Drawing.Point(0, 0);
            this.panelProfileDisplay.Margin = new System.Windows.Forms.Padding(2);
            this.panelProfileDisplay.Name = "panelProfileDisplay";
            this.panelProfileDisplay.Size = new System.Drawing.Size(632, 732);
            this.panelProfileDisplay.TabIndex = 18;
            // 
            // ProfileView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(632, 732);
            this.Controls.Add(this.panelProfileDisplay);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ProfileView";
            this.Text = "Profile View";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelProfileDisplay;
    }
}