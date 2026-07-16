namespace SmartCart.Components
{
    partial class MarketViewModel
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
            this.panelMarket = new System.Windows.Forms.Panel();
            this.iconButtonSelectedMarket = new FontAwesome.Sharp.IconButton();
            this.labelStatusBadge = new System.Windows.Forms.Label();
            this.iconButtonRating = new FontAwesome.Sharp.IconButton();
            this.iconButtonAddress = new FontAwesome.Sharp.IconButton();
            this.noTooltipEllipsisLabelDescription = new SmartCart.Components.NoTooltipEllipsisLabel();
            this.pictureBoxMarketImage = new System.Windows.Forms.PictureBox();
            this.labelTitle = new System.Windows.Forms.Label();
            this.panelMarket.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxMarketImage)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMarket
            // 
            this.panelMarket.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelMarket.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMarket.Controls.Add(this.iconButtonSelectedMarket);
            this.panelMarket.Controls.Add(this.labelStatusBadge);
            this.panelMarket.Controls.Add(this.iconButtonRating);
            this.panelMarket.Controls.Add(this.iconButtonAddress);
            this.panelMarket.Controls.Add(this.noTooltipEllipsisLabelDescription);
            this.panelMarket.Controls.Add(this.pictureBoxMarketImage);
            this.panelMarket.Controls.Add(this.labelTitle);
            this.panelMarket.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panelMarket.Location = new System.Drawing.Point(10, 10);
            this.panelMarket.Name = "panelMarket";
            this.panelMarket.Size = new System.Drawing.Size(370, 385);
            this.panelMarket.TabIndex = 0;
            this.panelMarket.MouseDown += new System.Windows.Forms.MouseEventHandler(this.MarketDetails_MouseDown);
            // 
            // iconButtonSelectedMarket
            // 
            this.iconButtonSelectedMarket.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(255)))), ((int)(((byte)(240)))));
            this.iconButtonSelectedMarket.Cursor = System.Windows.Forms.Cursors.Hand;
            this.iconButtonSelectedMarket.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.iconButtonSelectedMarket.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonSelectedMarket.ForeColor = System.Drawing.Color.White;
            this.iconButtonSelectedMarket.IconChar = FontAwesome.Sharp.IconChar.MapPin;
            this.iconButtonSelectedMarket.IconColor = System.Drawing.Color.SeaGreen;
            this.iconButtonSelectedMarket.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconButtonSelectedMarket.IconSize = 18;
            this.iconButtonSelectedMarket.Location = new System.Drawing.Point(311, 7);
            this.iconButtonSelectedMarket.Name = "iconButtonSelectedMarket";
            this.iconButtonSelectedMarket.Size = new System.Drawing.Size(50, 50);
            this.iconButtonSelectedMarket.TabIndex = 13;
            this.iconButtonSelectedMarket.TabStop = false;
            this.iconButtonSelectedMarket.UseVisualStyleBackColor = false;
            this.iconButtonSelectedMarket.Click += new System.EventHandler(this.IconButtonSelectedMarket_Click);
            this.iconButtonSelectedMarket.Paint += new System.Windows.Forms.PaintEventHandler(this.IconButtonSelectedMarket_Paint);
            this.iconButtonSelectedMarket.Resize += new System.EventHandler(this.IconButtonSelectedMarket_Resize);
            // 
            // labelStatusBadge
            // 
            this.labelStatusBadge.BackColor = System.Drawing.Color.SeaGreen;
            this.labelStatusBadge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelStatusBadge.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStatusBadge.ForeColor = System.Drawing.Color.White;
            this.labelStatusBadge.Location = new System.Drawing.Point(9, 8);
            this.labelStatusBadge.Name = "labelStatusBadge";
            this.labelStatusBadge.Size = new System.Drawing.Size(79, 32);
            this.labelStatusBadge.TabIndex = 12;
            this.labelStatusBadge.Text = "Active";
            this.labelStatusBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelStatusBadge.MouseDown += new System.Windows.Forms.MouseEventHandler(this.MarketDetails_MouseDown);
            // 
            // iconButtonRating
            // 
            this.iconButtonRating.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.iconButtonRating.Cursor = System.Windows.Forms.Cursors.Hand;
            this.iconButtonRating.FlatAppearance.BorderSize = 0;
            this.iconButtonRating.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Window;
            this.iconButtonRating.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Window;
            this.iconButtonRating.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonRating.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.iconButtonRating.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.iconButtonRating.IconChar = FontAwesome.Sharp.IconChar.Star;
            this.iconButtonRating.IconColor = System.Drawing.Color.Orange;
            this.iconButtonRating.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.iconButtonRating.IconSize = 22;
            this.iconButtonRating.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.iconButtonRating.Location = new System.Drawing.Point(9, 346);
            this.iconButtonRating.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.iconButtonRating.Name = "iconButtonRating";
            this.iconButtonRating.Size = new System.Drawing.Size(357, 31);
            this.iconButtonRating.TabIndex = 9;
            this.iconButtonRating.Text = "0.0 (0)";
            this.iconButtonRating.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.iconButtonRating.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.iconButtonRating.UseVisualStyleBackColor = true;
            this.iconButtonRating.MouseDown += new System.Windows.Forms.MouseEventHandler(this.MarketDetails_MouseDown);
            // 
            // iconButtonAddress
            // 
            this.iconButtonAddress.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.iconButtonAddress.AutoEllipsis = true;
            this.iconButtonAddress.Cursor = System.Windows.Forms.Cursors.Hand;
            this.iconButtonAddress.FlatAppearance.BorderSize = 0;
            this.iconButtonAddress.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Window;
            this.iconButtonAddress.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Window;
            this.iconButtonAddress.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButtonAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconButtonAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.iconButtonAddress.IconChar = FontAwesome.Sharp.IconChar.MapMarkerAlt;
            this.iconButtonAddress.IconColor = System.Drawing.Color.SeaGreen;
            this.iconButtonAddress.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButtonAddress.IconSize = 17;
            this.iconButtonAddress.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.iconButtonAddress.Location = new System.Drawing.Point(6, 305);
            this.iconButtonAddress.Name = "iconButtonAddress";
            this.iconButtonAddress.Size = new System.Drawing.Size(359, 33);
            this.iconButtonAddress.TabIndex = 11;
            this.iconButtonAddress.Text = "Sity, Street street street 1 Building building";
            this.iconButtonAddress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButtonAddress.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButtonAddress.UseVisualStyleBackColor = true;
            this.iconButtonAddress.MouseDown += new System.Windows.Forms.MouseEventHandler(this.MarketDetails_MouseDown);
            // 
            // noTooltipEllipsisLabelDescription
            // 
            this.noTooltipEllipsisLabelDescription.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.noTooltipEllipsisLabelDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.noTooltipEllipsisLabelDescription.ForeColor = System.Drawing.Color.DimGray;
            this.noTooltipEllipsisLabelDescription.Location = new System.Drawing.Point(15, 243);
            this.noTooltipEllipsisLabelDescription.MaxLines = 2;
            this.noTooltipEllipsisLabelDescription.Name = "noTooltipEllipsisLabelDescription";
            this.noTooltipEllipsisLabelDescription.Size = new System.Drawing.Size(350, 50);
            this.noTooltipEllipsisLabelDescription.TabIndex = 10;
            this.noTooltipEllipsisLabelDescription.Text = "Description description description description description description descripti" +
    "on";
            this.noTooltipEllipsisLabelDescription.MouseDown += new System.Windows.Forms.MouseEventHandler(this.MarketDetails_MouseDown);
            // 
            // pictureBoxMarketImage
            // 
            this.pictureBoxMarketImage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBoxMarketImage.Image = global::SmartCart.Properties.Resources.NoImageAvailable_Market;
            this.pictureBoxMarketImage.Location = new System.Drawing.Point(9, 9);
            this.pictureBoxMarketImage.Name = "pictureBoxMarketImage";
            this.pictureBoxMarketImage.Size = new System.Drawing.Size(350, 180);
            this.pictureBoxMarketImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxMarketImage.TabIndex = 3;
            this.pictureBoxMarketImage.TabStop = false;
            this.pictureBoxMarketImage.MouseDown += new System.Windows.Forms.MouseEventHandler(this.MarketDetails_MouseDown);
            // 
            // labelTitle
            // 
            this.labelTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelTitle.AutoEllipsis = true;
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.Location = new System.Drawing.Point(9, 201);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(356, 31);
            this.labelTitle.TabIndex = 1;
            this.labelTitle.Text = "Title title title title title title title";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.labelTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.MarketDetails_MouseDown);
            // 
            // MarketViewModel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.panelMarket);
            this.Name = "MarketViewModel";
            this.Size = new System.Drawing.Size(392, 406);
            this.panelMarket.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxMarketImage)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMarket;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.PictureBox pictureBoxMarketImage;
        private FontAwesome.Sharp.IconButton iconButtonRating;
        private SmartCart.Components.NoTooltipEllipsisLabel noTooltipEllipsisLabelDescription;
        private FontAwesome.Sharp.IconButton iconButtonAddress;
        private System.Windows.Forms.Label labelStatusBadge;
        private FontAwesome.Sharp.IconButton iconButtonSelectedMarket;
    }
}
