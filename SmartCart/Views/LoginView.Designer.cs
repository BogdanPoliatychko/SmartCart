namespace SmartCart
{
    partial class LoginView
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
            this.panelLoginDisplay = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // panelLoginDisplay
            // 
            this.panelLoginDisplay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLoginDisplay.Location = new System.Drawing.Point(0, 0);
            this.panelLoginDisplay.Margin = new System.Windows.Forms.Padding(2);
            this.panelLoginDisplay.Name = "panelLoginDisplay";
            this.panelLoginDisplay.Size = new System.Drawing.Size(609, 705);
            this.panelLoginDisplay.TabIndex = 16;
            // 
            // LoginView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(609, 705);
            this.Controls.Add(this.panelLoginDisplay);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "LoginView";
            this.Text = "Login View";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panelLoginDisplay;
    }
}