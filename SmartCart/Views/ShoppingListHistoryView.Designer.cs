namespace SmartCart
{
    partial class ShoppingListHistoryView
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
            this.labelShoppingListHistoryTotalPrice = new System.Windows.Forms.Label();
            this.labelShoppingListHistoryTotalNutrition = new System.Windows.Forms.Label();
            this.flowLayoutPanelShoppingListHistoryItemsDisplay = new SmartCart.Components.VerticalOnlyFlowLayoutPanel();
            this.SuspendLayout();
            // 
            // labelShoppingListHistoryTotalPrice
            // 
            this.labelShoppingListHistoryTotalPrice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelShoppingListHistoryTotalPrice.AutoSize = true;
            this.labelShoppingListHistoryTotalPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelShoppingListHistoryTotalPrice.Location = new System.Drawing.Point(30, 636);
            this.labelShoppingListHistoryTotalPrice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelShoppingListHistoryTotalPrice.Name = "labelShoppingListHistoryTotalPrice";
            this.labelShoppingListHistoryTotalPrice.Size = new System.Drawing.Size(245, 32);
            this.labelShoppingListHistoryTotalPrice.TabIndex = 17;
            this.labelShoppingListHistoryTotalPrice.Text = "Total cost:   0.00 ₴";
            // 
            // labelShoppingListHistoryTotalNutrition
            // 
            this.labelShoppingListHistoryTotalNutrition.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.labelShoppingListHistoryTotalNutrition.AutoEllipsis = true;
            this.labelShoppingListHistoryTotalNutrition.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelShoppingListHistoryTotalNutrition.ForeColor = System.Drawing.Color.DimGray;
            this.labelShoppingListHistoryTotalNutrition.Location = new System.Drawing.Point(322, 635);
            this.labelShoppingListHistoryTotalNutrition.Name = "labelShoppingListHistoryTotalNutrition";
            this.labelShoppingListHistoryTotalNutrition.Size = new System.Drawing.Size(610, 30);
            this.labelShoppingListHistoryTotalNutrition.TabIndex = 18;
            this.labelShoppingListHistoryTotalNutrition.Text = "0 kcal  ·  P 0.0g  ·  F 0.0g  ·  C 0.0g";
            this.labelShoppingListHistoryTotalNutrition.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flowLayoutPanelShoppingListHistoryItemsDisplay
            // 
            this.flowLayoutPanelShoppingListHistoryItemsDisplay.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanelShoppingListHistoryItemsDisplay.AutoScroll = true;
            this.flowLayoutPanelShoppingListHistoryItemsDisplay.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanelShoppingListHistoryItemsDisplay.Location = new System.Drawing.Point(22, 0);
            this.flowLayoutPanelShoppingListHistoryItemsDisplay.Margin = new System.Windows.Forms.Padding(2);
            this.flowLayoutPanelShoppingListHistoryItemsDisplay.Name = "flowLayoutPanelShoppingListHistoryItemsDisplay";
            this.flowLayoutPanelShoppingListHistoryItemsDisplay.Size = new System.Drawing.Size(966, 594);
            this.flowLayoutPanelShoppingListHistoryItemsDisplay.TabIndex = 19;
            this.flowLayoutPanelShoppingListHistoryItemsDisplay.WrapContents = false;
            this.flowLayoutPanelShoppingListHistoryItemsDisplay.Resize += new System.EventHandler(this.FlowLayoutPanelShoppingListHistoryItemsDisplay_Resize);
            // 
            // ShoppingListHistoryView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(988, 711);
            this.Controls.Add(this.flowLayoutPanelShoppingListHistoryItemsDisplay);
            this.Controls.Add(this.labelShoppingListHistoryTotalPrice);
            this.Controls.Add(this.labelShoppingListHistoryTotalNutrition);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "ShoppingListHistoryView";
            this.Text = "Shopping List History View";
            this.Shown += new System.EventHandler(this.ShoppingListHistoryView_Shown);
            this.VisibleChanged += new System.EventHandler(this.ShoppingListHistoryView_VisibleChanged);
            this.Resize += new System.EventHandler(this.ShoppingListHistoryView_Resize);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label labelShoppingListHistoryTotalPrice;
        private System.Windows.Forms.Label labelShoppingListHistoryTotalNutrition;
        private SmartCart.Components.VerticalOnlyFlowLayoutPanel flowLayoutPanelShoppingListHistoryItemsDisplay;
    }
}
