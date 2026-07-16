namespace SmartCart
{
    partial class MarketView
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
            this.flowLayoutPanelMarketsDisplay = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // flowLayoutPanelMarketsDisplay
            // 
            this.flowLayoutPanelMarketsDisplay.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanelMarketsDisplay.AutoScroll = true;
            this.flowLayoutPanelMarketsDisplay.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanelMarketsDisplay.Margin = new System.Windows.Forms.Padding(2);
            this.flowLayoutPanelMarketsDisplay.Name = "flowLayoutPanelMarketsDisplay";
            this.flowLayoutPanelMarketsDisplay.Size = new System.Drawing.Size(1224, 714);
            this.flowLayoutPanelMarketsDisplay.TabIndex = 3;
            this.flowLayoutPanelMarketsDisplay.Layout += new System.Windows.Forms.LayoutEventHandler(this.FlowLayoutPanelMarketsDisplay_Layout);
            // 
            // MarketView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(1223, 714);
            this.Controls.Add(this.flowLayoutPanelMarketsDisplay);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "MarketView";
            this.Text = "Markets View";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MarketView_FormClosed);
            this.Resize += new System.EventHandler(this.MarketView_Resize);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelMarketsDisplay;
    }
}