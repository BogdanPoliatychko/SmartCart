namespace SmartCart.Components
{
    partial class ProductViewModel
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
            this.iconButtonCart = new FontAwesome.Sharp.IconButton();
            this.labelPrice = new System.Windows.Forms.Label();
            this.labelOldPrice = new System.Windows.Forms.Label();
            this.labelPackageSize = new System.Windows.Forms.Label();
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelDiscountBadge = new System.Windows.Forms.Label();
            this.pictureBoxProductImage = new System.Windows.Forms.PictureBox();
            this.panelProduct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxMarketIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProductImage)).BeginInit();
            this.SuspendLayout();
            // 
            // panelProduct
            // 
            this.panelProduct.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelProduct.BackColor = System.Drawing.SystemColors.Window;
            this.panelProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelProduct.Controls.Add(this.pictureBoxMarketIcon);
            this.panelProduct.Controls.Add(this.iconButtonCart);
            this.panelProduct.Controls.Add(this.labelPrice);
            this.panelProduct.Controls.Add(this.labelOldPrice);
            this.panelProduct.Controls.Add(this.labelPackageSize);
            this.panelProduct.Controls.Add(this.labelTitle);
            this.panelProduct.Controls.Add(this.labelDiscountBadge);
            this.panelProduct.Controls.Add(this.pictureBoxProductImage);
            this.panelProduct.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panelProduct.Location = new System.Drawing.Point(10, 10);
            this.panelProduct.Margin = new System.Windows.Forms.Padding(2);
            this.panelProduct.Name = "panelProduct";
            this.panelProduct.Size = new System.Drawing.Size(235, 391);
            this.panelProduct.TabIndex = 1;
            this.panelProduct.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProductDetails_MouseDown);
            // 
            // pictureBoxMarketIcon
            // 
            this.pictureBoxMarketIcon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBoxMarketIcon.BackColor = System.Drawing.Color.Transparent;
            this.pictureBoxMarketIcon.InitialImage = global::SmartCart.Properties.Resources.NoImageAvailable_Market;
            this.pictureBoxMarketIcon.Location = new System.Drawing.Point(123, 0);
            this.pictureBoxMarketIcon.Name = "pictureBoxMarketIcon";
            this.pictureBoxMarketIcon.Size = new System.Drawing.Size(110, 55);
            this.pictureBoxMarketIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxMarketIcon.TabIndex = 8;
            this.pictureBoxMarketIcon.TabStop = false;
            // 
            // iconButtonCart
            // 
            this.iconButtonCart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.iconButtonCart.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.iconButtonCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.iconButtonCart.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.iconButtonCart.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(120)))), ((int)(((byte)(72)))));
            this.iconButtonCart.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(150)))), ((int)(((byte)(90)))));
            this.iconButtonCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonCart.ForeColor = System.Drawing.Color.White;
            this.iconButtonCart.IconChar = FontAwesome.Sharp.IconChar.CartPlus;
            this.iconButtonCart.IconColor = System.Drawing.Color.White;
            this.iconButtonCart.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonCart.IconSize = 22;
            this.iconButtonCart.Location = new System.Drawing.Point(169, 325);
            this.iconButtonCart.Margin = new System.Windows.Forms.Padding(2);
            this.iconButtonCart.Name = "iconButtonCart";
            this.iconButtonCart.Size = new System.Drawing.Size(52, 52);
            this.iconButtonCart.TabIndex = 7;
            this.iconButtonCart.TabStop = false;
            this.iconButtonCart.UseVisualStyleBackColor = false;
            this.iconButtonCart.Click += new System.EventHandler(this.IconButtonCart_Click);
            this.iconButtonCart.Paint += new System.Windows.Forms.PaintEventHandler(this.IconButtonCart_Paint);
            // 
            // labelPrice
            // 
            this.labelPrice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPrice.ForeColor = System.Drawing.Color.Black;
            this.labelPrice.Location = new System.Drawing.Point(6, 350);
            this.labelPrice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(151, 29);
            this.labelPrice.TabIndex = 6;
            this.labelPrice.Text = "0.00 ₴";
            this.labelPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelPrice.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProductDetails_MouseDown);
            // 
            // labelOldPrice
            // 
            this.labelOldPrice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelOldPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelOldPrice.ForeColor = System.Drawing.Color.DimGray;
            this.labelOldPrice.Location = new System.Drawing.Point(9, 323);
            this.labelOldPrice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelOldPrice.Name = "labelOldPrice";
            this.labelOldPrice.Size = new System.Drawing.Size(148, 25);
            this.labelOldPrice.TabIndex = 5;
            this.labelOldPrice.Text = "0.00 ₴";
            this.labelOldPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelOldPrice.Visible = false;
            this.labelOldPrice.Paint += new System.Windows.Forms.PaintEventHandler(this.LabelOldPrice_Paint);
            this.labelOldPrice.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProductDetails_MouseDown);
            // 
            // labelPackageSize
            // 
            this.labelPackageSize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelPackageSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPackageSize.ForeColor = System.Drawing.Color.DimGray;
            this.labelPackageSize.Location = new System.Drawing.Point(9, 293);
            this.labelPackageSize.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelPackageSize.Name = "labelPackageSize";
            this.labelPackageSize.Size = new System.Drawing.Size(222, 27);
            this.labelPackageSize.TabIndex = 4;
            this.labelPackageSize.Text = "0 g";
            this.labelPackageSize.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelPackageSize.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProductDetails_MouseDown);
            // 
            // labelTitle
            // 
            this.labelTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelTitle.AutoEllipsis = true;
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.Location = new System.Drawing.Point(7, 224);
            this.labelTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(224, 62);
            this.labelTitle.TabIndex = 3;
            this.labelTitle.Text = "Title title title title title title title title title";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProductDetails_MouseDown);
            // 
            // labelDiscountBadge
            // 
            this.labelDiscountBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.labelDiscountBadge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelDiscountBadge.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDiscountBadge.ForeColor = System.Drawing.Color.White;
            this.labelDiscountBadge.Location = new System.Drawing.Point(8, 8);
            this.labelDiscountBadge.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelDiscountBadge.Name = "labelDiscountBadge";
            this.labelDiscountBadge.Size = new System.Drawing.Size(88, 50);
            this.labelDiscountBadge.TabIndex = 2;
            this.labelDiscountBadge.Text = "-10%\rto 01.01";
            this.labelDiscountBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelDiscountBadge.Visible = false;
            this.labelDiscountBadge.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProductDetails_MouseDown);
            // 
            // pictureBoxProductImage
            // 
            this.pictureBoxProductImage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBoxProductImage.Image = global::SmartCart.Properties.Resources.NoImageAvailable_Product;
            this.pictureBoxProductImage.Location = new System.Drawing.Point(5, 5);
            this.pictureBoxProductImage.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBoxProductImage.Name = "pictureBoxProductImage";
            this.pictureBoxProductImage.Size = new System.Drawing.Size(223, 210);
            this.pictureBoxProductImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxProductImage.TabIndex = 1;
            this.pictureBoxProductImage.TabStop = false;
            this.pictureBoxProductImage.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProductDetails_MouseDown);
            // 
            // ProductViewModel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.panelProduct);
            this.Name = "ProductViewModel";
            this.Size = new System.Drawing.Size(255, 411);
            this.panelProduct.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxMarketIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProductImage)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelProduct;
        private FontAwesome.Sharp.IconButton iconButtonCart;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.Label labelOldPrice;
        private System.Windows.Forms.Label labelPackageSize;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelDiscountBadge;
        private System.Windows.Forms.PictureBox pictureBoxMarketIcon;
        private System.Windows.Forms.PictureBox pictureBoxProductImage;
    }
}
