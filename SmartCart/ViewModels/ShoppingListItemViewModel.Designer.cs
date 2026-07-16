namespace SmartCart.ViewModels
{
    partial class ShoppingListItemViewModel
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
            this.panelProduct = new System.Windows.Forms.Panel();
            this.pictureBoxMarketIcon = new System.Windows.Forms.PictureBox();
            this.panelQuantity = new System.Windows.Forms.Panel();
            this.iconButtonMinus = new FontAwesome.Sharp.IconButton();
            this.panelTextBoxQuantity = new System.Windows.Forms.Panel();
            this.textBoxQuantity = new System.Windows.Forms.TextBox();
            this.iconButtonPlus = new FontAwesome.Sharp.IconButton();
            this.labelPrice = new System.Windows.Forms.Label();
            this.pictureBoxProductImage = new System.Windows.Forms.PictureBox();
            this.labelTotalPrice = new System.Windows.Forms.Label();
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelDiscountBadge = new System.Windows.Forms.Label();
            this.labelOldPrice = new System.Windows.Forms.Label();
            this.labelMetaInfo = new System.Windows.Forms.Label();
            this.labelPackageSize = new System.Windows.Forms.Label();
            this.labelNutrition = new System.Windows.Forms.Label();
            this.panelProduct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxMarketIcon)).BeginInit();
            this.panelQuantity.SuspendLayout();
            this.panelTextBoxQuantity.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProductImage)).BeginInit();
            this.SuspendLayout();
            // 
            // panelProduct
            // 
            this.panelProduct.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelProduct.Controls.Add(this.pictureBoxMarketIcon);
            this.panelProduct.Controls.Add(this.panelQuantity);
            this.panelProduct.Controls.Add(this.labelPrice);
            this.panelProduct.Controls.Add(this.pictureBoxProductImage);
            this.panelProduct.Controls.Add(this.labelTotalPrice);
            this.panelProduct.Controls.Add(this.labelTitle);
            this.panelProduct.Controls.Add(this.labelDiscountBadge);
            this.panelProduct.Controls.Add(this.labelOldPrice);
            this.panelProduct.Controls.Add(this.labelMetaInfo);
            this.panelProduct.Controls.Add(this.labelPackageSize);
            this.panelProduct.Controls.Add(this.labelNutrition);
            this.panelProduct.Cursor = System.Windows.Forms.Cursors.Default;
            this.panelProduct.Location = new System.Drawing.Point(10, 10);
            this.panelProduct.Margin = new System.Windows.Forms.Padding(2);
            this.panelProduct.Name = "panelProduct";
            this.panelProduct.Size = new System.Drawing.Size(1145, 163);
            this.panelProduct.TabIndex = 1;
            this.panelProduct.Layout += new System.Windows.Forms.LayoutEventHandler(this.PanelProduct_Layout);
            // 
            // pictureBoxMarketIcon
            // 
            this.pictureBoxMarketIcon.BackColor = System.Drawing.Color.Transparent;
            this.pictureBoxMarketIcon.InitialImage = global::SmartCart.Properties.Resources.NoImageAvailable_Market;
            this.pictureBoxMarketIcon.Location = new System.Drawing.Point(59, 0);
            this.pictureBoxMarketIcon.Name = "pictureBoxMarketIcon";
            this.pictureBoxMarketIcon.Size = new System.Drawing.Size(87, 45);
            this.pictureBoxMarketIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxMarketIcon.TabIndex = 55;
            this.pictureBoxMarketIcon.TabStop = false;
            // 
            // panelQuantity
            // 
            this.panelQuantity.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.panelQuantity.Controls.Add(this.iconButtonMinus);
            this.panelQuantity.Controls.Add(this.panelTextBoxQuantity);
            this.panelQuantity.Controls.Add(this.iconButtonPlus);
            this.panelQuantity.Location = new System.Drawing.Point(800, 51);
            this.panelQuantity.Margin = new System.Windows.Forms.Padding(2);
            this.panelQuantity.Name = "panelQuantity";
            this.panelQuantity.Size = new System.Drawing.Size(166, 56);
            this.panelQuantity.TabIndex = 49;
            // 
            // iconButtonMinus
            // 
            this.iconButtonMinus.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.iconButtonMinus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.iconButtonMinus.FlatAppearance.BorderColor = System.Drawing.SystemColors.Window;
            this.iconButtonMinus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonMinus.IconChar = FontAwesome.Sharp.IconChar.Minus;
            this.iconButtonMinus.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.iconButtonMinus.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconButtonMinus.IconSize = 26;
            this.iconButtonMinus.Location = new System.Drawing.Point(6, 5);
            this.iconButtonMinus.Margin = new System.Windows.Forms.Padding(2);
            this.iconButtonMinus.Name = "iconButtonMinus";
            this.iconButtonMinus.Size = new System.Drawing.Size(44, 46);
            this.iconButtonMinus.TabIndex = 45;
            this.iconButtonMinus.UseVisualStyleBackColor = true;
            this.iconButtonMinus.Click += new System.EventHandler(this.IconButtonMinus_Click);
            // 
            // panelTextBoxQuantity
            // 
            this.panelTextBoxQuantity.BackColor = System.Drawing.SystemColors.Window;
            this.panelTextBoxQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTextBoxQuantity.Controls.Add(this.textBoxQuantity);
            this.panelTextBoxQuantity.Location = new System.Drawing.Point(56, 5);
            this.panelTextBoxQuantity.Margin = new System.Windows.Forms.Padding(2);
            this.panelTextBoxQuantity.Name = "panelTextBoxQuantity";
            this.panelTextBoxQuantity.Size = new System.Drawing.Size(55, 46);
            this.panelTextBoxQuantity.TabIndex = 47;
            // 
            // textBoxQuantity
            // 
            this.textBoxQuantity.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxQuantity.BackColor = System.Drawing.SystemColors.Window;
            this.textBoxQuantity.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxQuantity.ForeColor = System.Drawing.SystemColors.ControlText;
            this.textBoxQuantity.Location = new System.Drawing.Point(10, 6);
            this.textBoxQuantity.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxQuantity.Name = "textBoxQuantity";
            this.textBoxQuantity.Size = new System.Drawing.Size(33, 30);
            this.textBoxQuantity.TabIndex = 8;
            this.textBoxQuantity.Tag = "";
            this.textBoxQuantity.Text = "0";
            this.textBoxQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBoxQuantity.TextChanged += new System.EventHandler(this.TextBoxQuantity_TextChanged);
            this.textBoxQuantity.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TextBoxQuantity_KeyPress);
            // 
            // iconButtonPlus
            // 
            this.iconButtonPlus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.iconButtonPlus.FlatAppearance.BorderColor = System.Drawing.SystemColors.Window;
            this.iconButtonPlus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonPlus.IconChar = FontAwesome.Sharp.IconChar.Plus;
            this.iconButtonPlus.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.iconButtonPlus.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconButtonPlus.IconSize = 26;
            this.iconButtonPlus.Location = new System.Drawing.Point(116, 5);
            this.iconButtonPlus.Margin = new System.Windows.Forms.Padding(2);
            this.iconButtonPlus.Name = "iconButtonPlus";
            this.iconButtonPlus.Size = new System.Drawing.Size(44, 46);
            this.iconButtonPlus.TabIndex = 46;
            this.iconButtonPlus.UseVisualStyleBackColor = true;
            this.iconButtonPlus.Click += new System.EventHandler(this.IconButtonPlus_Click);
            // 
            // labelPrice
            // 
            this.labelPrice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelPrice.AutoSize = true;
            this.labelPrice.Cursor = System.Windows.Forms.Cursors.Default;
            this.labelPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPrice.Location = new System.Drawing.Point(616, 64);
            this.labelPrice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(89, 31);
            this.labelPrice.TabIndex = 4;
            this.labelPrice.Text = "0.00 ₴";
            // 
            // pictureBoxProductImage
            // 
            this.pictureBoxProductImage.Cursor = System.Windows.Forms.Cursors.Default;
            this.pictureBoxProductImage.Image = global::SmartCart.Properties.Resources.NoImageAvailable_Product;
            this.pictureBoxProductImage.Location = new System.Drawing.Point(5, 5);
            this.pictureBoxProductImage.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBoxProductImage.Name = "pictureBoxProductImage";
            this.pictureBoxProductImage.Size = new System.Drawing.Size(141, 151);
            this.pictureBoxProductImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxProductImage.TabIndex = 3;
            this.pictureBoxProductImage.TabStop = false;
            // 
            // labelTotalPrice
            // 
            this.labelTotalPrice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelTotalPrice.Cursor = System.Windows.Forms.Cursors.Default;
            this.labelTotalPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalPrice.Location = new System.Drawing.Point(1045, 64);
            this.labelTotalPrice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelTotalPrice.Name = "labelTotalPrice";
            this.labelTotalPrice.Size = new System.Drawing.Size(89, 31);
            this.labelTotalPrice.TabIndex = 2;
            this.labelTotalPrice.Text = "0.00 ₴";
            // 
            // labelTitle
            // 
            this.labelTitle.AutoEllipsis = true;
            this.labelTitle.Cursor = System.Windows.Forms.Cursors.Default;
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.Location = new System.Drawing.Point(162, 13);
            this.labelTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelTitle.MaximumSize = new System.Drawing.Size(192, 34);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(192, 32);
            this.labelTitle.TabIndex = 1;
            this.labelTitle.Text = "Title";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelDiscountBadge
            // 
            this.labelDiscountBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.labelDiscountBadge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelDiscountBadge.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.labelDiscountBadge.ForeColor = System.Drawing.Color.White;
            this.labelDiscountBadge.Location = new System.Drawing.Point(631, 9);
            this.labelDiscountBadge.Name = "labelDiscountBadge";
            this.labelDiscountBadge.Size = new System.Drawing.Size(56, 26);
            this.labelDiscountBadge.TabIndex = 50;
            this.labelDiscountBadge.Text = "-10%";
            this.labelDiscountBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelDiscountBadge.Visible = false;
            // 
            // labelOldPrice
            // 
            this.labelOldPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelOldPrice.ForeColor = System.Drawing.Color.Gray;
            this.labelOldPrice.Location = new System.Drawing.Point(626, 40);
            this.labelOldPrice.Name = "labelOldPrice";
            this.labelOldPrice.Size = new System.Drawing.Size(66, 22);
            this.labelOldPrice.TabIndex = 51;
            this.labelOldPrice.Text = "0.00 ₴";
            this.labelOldPrice.Visible = false;
            this.labelOldPrice.Paint += new System.Windows.Forms.PaintEventHandler(this.LabelOldPrice_Paint);
            // 
            // labelMetaInfo
            // 
            this.labelMetaInfo.AutoEllipsis = true;
            this.labelMetaInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMetaInfo.ForeColor = System.Drawing.Color.DimGray;
            this.labelMetaInfo.Location = new System.Drawing.Point(163, 56);
            this.labelMetaInfo.Name = "labelMetaInfo";
            this.labelMetaInfo.Size = new System.Drawing.Size(626, 27);
            this.labelMetaInfo.TabIndex = 52;
            this.labelMetaInfo.Text = "Market · Category";
            // 
            // labelPackageSize
            // 
            this.labelPackageSize.AutoEllipsis = true;
            this.labelPackageSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPackageSize.ForeColor = System.Drawing.Color.DimGray;
            this.labelPackageSize.Location = new System.Drawing.Point(163, 88);
            this.labelPackageSize.Name = "labelPackageSize";
            this.labelPackageSize.Size = new System.Drawing.Size(627, 27);
            this.labelPackageSize.TabIndex = 53;
            this.labelPackageSize.Text = "0 g";
            // 
            // labelNutrition
            // 
            this.labelNutrition.AutoEllipsis = true;
            this.labelNutrition.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNutrition.ForeColor = System.Drawing.Color.DimGray;
            this.labelNutrition.Location = new System.Drawing.Point(163, 121);
            this.labelNutrition.Name = "labelNutrition";
            this.labelNutrition.Size = new System.Drawing.Size(627, 27);
            this.labelNutrition.TabIndex = 54;
            this.labelNutrition.Text = "0 kcal/100g · P 0.0g · F 0.0g · C 0.0g";
            // 
            // ShoppingListItemViewModel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.panelProduct);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ShoppingListItemViewModel";
            this.Size = new System.Drawing.Size(1166, 184);
            this.panelProduct.ResumeLayout(false);
            this.panelProduct.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxMarketIcon)).EndInit();
            this.panelQuantity.ResumeLayout(false);
            this.panelTextBoxQuantity.ResumeLayout(false);
            this.panelTextBoxQuantity.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProductImage)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelProduct;
        private System.Windows.Forms.PictureBox pictureBoxProductImage;
        private System.Windows.Forms.Label labelTotalPrice;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.Label labelMetaInfo;
        private System.Windows.Forms.Label labelPackageSize;
        private System.Windows.Forms.Label labelNutrition;
        private System.Windows.Forms.Label labelOldPrice;
        private System.Windows.Forms.Label labelDiscountBadge;
        private FontAwesome.Sharp.IconButton iconButtonMinus;
        private FontAwesome.Sharp.IconButton iconButtonPlus;
        private System.Windows.Forms.Panel panelTextBoxQuantity;
        private System.Windows.Forms.TextBox textBoxQuantity;
        private System.Windows.Forms.Panel panelQuantity;
        private System.Windows.Forms.PictureBox pictureBoxMarketIcon;
    }
}
