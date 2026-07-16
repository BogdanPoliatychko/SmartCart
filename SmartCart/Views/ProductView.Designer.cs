namespace SmartCart
{
    partial class ProductView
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
            this.flowLayoutPanelProductsDisplay = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // flowLayoutPanelProductsDisplay
            // 
            this.flowLayoutPanelProductsDisplay.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanelProductsDisplay.AutoScroll = true;
            this.flowLayoutPanelProductsDisplay.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanelProductsDisplay.Margin = new System.Windows.Forms.Padding(2);
            this.flowLayoutPanelProductsDisplay.Name = "flowLayoutPanelProductsDisplay";
            this.flowLayoutPanelProductsDisplay.Size = new System.Drawing.Size(988, 711);
            this.flowLayoutPanelProductsDisplay.TabIndex = 0;
            this.flowLayoutPanelProductsDisplay.Layout += new System.Windows.Forms.LayoutEventHandler(this.FlowLayoutPanelProductsDisplay_Layout);
            // 
            // ProductView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(988, 711);
            this.Controls.Add(this.flowLayoutPanelProductsDisplay);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "ProductView";
            this.Text = "Product View";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ProductView_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ProductView_FormClosed);
            this.Resize += new System.EventHandler(this.ProductView_Resize);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelProductsDisplay;
    }
}