namespace SmartCart
{
    partial class ShoppingListView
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
            this.buttonExportShoppingList = new System.Windows.Forms.Button();
            this.labelShoppingListTotalPrice = new System.Windows.Forms.Label();
            this.labelShoppingListTotalNutrition = new System.Windows.Forms.Label();
            this.flowLayoutPanelShoppingListItemsDisplay = new SmartCart.Components.VerticalOnlyFlowLayoutPanel();
            this.SuspendLayout();
            // 
            // buttonExportShoppingList
            // 
            this.buttonExportShoppingList.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonExportShoppingList.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.buttonExportShoppingList.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonExportShoppingList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonExportShoppingList.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonExportShoppingList.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonExportShoppingList.Location = new System.Drawing.Point(778, 616);
            this.buttonExportShoppingList.Margin = new System.Windows.Forms.Padding(2);
            this.buttonExportShoppingList.Name = "buttonExportShoppingList";
            this.buttonExportShoppingList.Size = new System.Drawing.Size(151, 70);
            this.buttonExportShoppingList.TabIndex = 16;
            this.buttonExportShoppingList.Text = "Export";
            this.buttonExportShoppingList.UseVisualStyleBackColor = false;
            this.buttonExportShoppingList.Click += new System.EventHandler(this.ButtonExportShoppingList_Click);
            // 
            // labelShoppingListTotalPrice
            // 
            this.labelShoppingListTotalPrice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelShoppingListTotalPrice.AutoSize = true;
            this.labelShoppingListTotalPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelShoppingListTotalPrice.Location = new System.Drawing.Point(30, 636);
            this.labelShoppingListTotalPrice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelShoppingListTotalPrice.Name = "labelShoppingListTotalPrice";
            this.labelShoppingListTotalPrice.Size = new System.Drawing.Size(245, 32);
            this.labelShoppingListTotalPrice.TabIndex = 17;
            this.labelShoppingListTotalPrice.Text = "Total cost:   0.00 ₴";
            // 
            // labelShoppingListTotalNutrition
            // 
            this.labelShoppingListTotalNutrition.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.labelShoppingListTotalNutrition.AutoEllipsis = true;
            this.labelShoppingListTotalNutrition.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelShoppingListTotalNutrition.ForeColor = System.Drawing.Color.DimGray;
            this.labelShoppingListTotalNutrition.Location = new System.Drawing.Point(322, 635);
            this.labelShoppingListTotalNutrition.Name = "labelShoppingListTotalNutrition";
            this.labelShoppingListTotalNutrition.Size = new System.Drawing.Size(405, 30);
            this.labelShoppingListTotalNutrition.TabIndex = 18;
            this.labelShoppingListTotalNutrition.Text = "0 kcal  ·  P 0.0g  ·  F 0.0g  ·  C 0.0g";
            this.labelShoppingListTotalNutrition.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flowLayoutPanelShoppingListItemsDisplay
            // 
            this.flowLayoutPanelShoppingListItemsDisplay.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanelShoppingListItemsDisplay.AutoScroll = true;
            this.flowLayoutPanelShoppingListItemsDisplay.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanelShoppingListItemsDisplay.Location = new System.Drawing.Point(22, 0);
            this.flowLayoutPanelShoppingListItemsDisplay.Margin = new System.Windows.Forms.Padding(2);
            this.flowLayoutPanelShoppingListItemsDisplay.Name = "flowLayoutPanelShoppingListItemsDisplay";
            this.flowLayoutPanelShoppingListItemsDisplay.Size = new System.Drawing.Size(966, 594);
            this.flowLayoutPanelShoppingListItemsDisplay.TabIndex = 19;
            this.flowLayoutPanelShoppingListItemsDisplay.WrapContents = false;
            this.flowLayoutPanelShoppingListItemsDisplay.Resize += new System.EventHandler(this.FlowLayoutPanelShoppingListItemsDisplay_Resize);
            // 
            // ShoppingListView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(988, 711);
            this.Controls.Add(this.flowLayoutPanelShoppingListItemsDisplay);
            this.Controls.Add(this.labelShoppingListTotalPrice);
            this.Controls.Add(this.labelShoppingListTotalNutrition);
            this.Controls.Add(this.buttonExportShoppingList);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "ShoppingListView";
            this.Text = "Shopping List View";
            this.Shown += new System.EventHandler(this.ShoppingListView_Shown);
            this.VisibleChanged += new System.EventHandler(this.ShoppingListView_VisibleChanged);
            this.Resize += new System.EventHandler(this.ShoppingListView_Resize);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button buttonExportShoppingList;
        private System.Windows.Forms.Label labelShoppingListTotalPrice;
        private System.Windows.Forms.Label labelShoppingListTotalNutrition;
        private SmartCart.Components.VerticalOnlyFlowLayoutPanel flowLayoutPanelShoppingListItemsDisplay;
    }
}