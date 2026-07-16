namespace SmartCart
{
    partial class ExportShoppingListView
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
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelExportDisplay = new System.Windows.Forms.Panel();
            this.panelContent = new System.Windows.Forms.Panel();
            this.flowLayoutPanelExportTypes = new System.Windows.Forms.FlowLayoutPanel();
            this.exportShoppingListViewModelPdf = new SmartCart.ViewModels.ExportShoppingListViewModel();
            this.exportShoppingListViewModelEmail = new SmartCart.ViewModels.ExportShoppingListViewModel();
            this.exportShoppingListViewModelTelegram = new SmartCart.ViewModels.ExportShoppingListViewModel();
            this.labelSubtitle = new System.Windows.Forms.Label();
            this.labelTitle = new System.Windows.Forms.Label();
            this.panelExportDisplay.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.flowLayoutPanelExportTypes.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelExportDisplay
            // 
            this.panelExportDisplay.BackColor = System.Drawing.SystemColors.Window;
            this.panelExportDisplay.Controls.Add(this.panelContent);
            this.panelExportDisplay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelExportDisplay.Location = new System.Drawing.Point(0, 0);
            this.panelExportDisplay.Margin = new System.Windows.Forms.Padding(2);
            this.panelExportDisplay.Name = "panelExportDisplay";
            this.panelExportDisplay.Size = new System.Drawing.Size(1005, 450);
            this.panelExportDisplay.TabIndex = 0;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.SystemColors.Window;
            this.panelContent.Controls.Add(this.flowLayoutPanelExportTypes);
            this.panelContent.Controls.Add(this.labelSubtitle);
            this.panelContent.Controls.Add(this.labelTitle);
            this.panelContent.Location = new System.Drawing.Point(20, 20);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(965, 409);
            this.panelContent.TabIndex = 0;
            // 
            // flowLayoutPanelExportTypes
            // 
            this.flowLayoutPanelExportTypes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanelExportTypes.BackColor = System.Drawing.SystemColors.Window;
            this.flowLayoutPanelExportTypes.Controls.Add(this.exportShoppingListViewModelPdf);
            this.flowLayoutPanelExportTypes.Controls.Add(this.exportShoppingListViewModelEmail);
            this.flowLayoutPanelExportTypes.Controls.Add(this.exportShoppingListViewModelTelegram);
            this.flowLayoutPanelExportTypes.Location = new System.Drawing.Point(3, 121);
            this.flowLayoutPanelExportTypes.Name = "flowLayoutPanelExportTypes";
            this.flowLayoutPanelExportTypes.Size = new System.Drawing.Size(959, 285);
            this.flowLayoutPanelExportTypes.TabIndex = 2;
            this.flowLayoutPanelExportTypes.WrapContents = false;
            // 
            // exportShoppingListViewModelPdf
            // 
            this.exportShoppingListViewModelPdf.BackColor = System.Drawing.SystemColors.Window;
            this.exportShoppingListViewModelPdf.Cursor = System.Windows.Forms.Cursors.Default;
            this.exportShoppingListViewModelPdf.Description = "Export description";
            this.exportShoppingListViewModelPdf.ExportIcon = FontAwesome.Sharp.IconChar.None;
            this.exportShoppingListViewModelPdf.ExportIconColor = System.Drawing.Color.SeaGreen;
            this.exportShoppingListViewModelPdf.ExportType = SmartCart.ViewModels.ShoppingListExportType.Pdf;
            this.exportShoppingListViewModelPdf.Location = new System.Drawing.Point(20, 0);
            this.exportShoppingListViewModelPdf.Margin = new System.Windows.Forms.Padding(20, 0, 8, 0);
            this.exportShoppingListViewModelPdf.Name = "exportShoppingListViewModelPdf";
            this.exportShoppingListViewModelPdf.Size = new System.Drawing.Size(295, 280);
            this.exportShoppingListViewModelPdf.TabIndex = 0;
            this.exportShoppingListViewModelPdf.Title = "Export";
            // 
            // exportShoppingListViewModelEmail
            // 
            this.exportShoppingListViewModelEmail.BackColor = System.Drawing.SystemColors.Window;
            this.exportShoppingListViewModelEmail.Cursor = System.Windows.Forms.Cursors.Default;
            this.exportShoppingListViewModelEmail.Description = "Export description";
            this.exportShoppingListViewModelEmail.ExportIcon = FontAwesome.Sharp.IconChar.None;
            this.exportShoppingListViewModelEmail.ExportIconColor = System.Drawing.Color.SeaGreen;
            this.exportShoppingListViewModelEmail.ExportType = SmartCart.ViewModels.ShoppingListExportType.Email;
            this.exportShoppingListViewModelEmail.Location = new System.Drawing.Point(331, 0);
            this.exportShoppingListViewModelEmail.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.exportShoppingListViewModelEmail.Name = "exportShoppingListViewModelEmail";
            this.exportShoppingListViewModelEmail.Size = new System.Drawing.Size(295, 280);
            this.exportShoppingListViewModelEmail.TabIndex = 1;
            this.exportShoppingListViewModelEmail.Title = "Export";
            // 
            // exportShoppingListViewModelTelegram
            // 
            this.exportShoppingListViewModelTelegram.BackColor = System.Drawing.SystemColors.Window;
            this.exportShoppingListViewModelTelegram.Cursor = System.Windows.Forms.Cursors.Default;
            this.exportShoppingListViewModelTelegram.Description = "Export description";
            this.exportShoppingListViewModelTelegram.ExportIcon = FontAwesome.Sharp.IconChar.None;
            this.exportShoppingListViewModelTelegram.ExportIconColor = System.Drawing.Color.SeaGreen;
            this.exportShoppingListViewModelTelegram.ExportType = SmartCart.ViewModels.ShoppingListExportType.Telegram;
            this.exportShoppingListViewModelTelegram.Location = new System.Drawing.Point(642, 0);
            this.exportShoppingListViewModelTelegram.Margin = new System.Windows.Forms.Padding(8, 0, 20, 0);
            this.exportShoppingListViewModelTelegram.Name = "exportShoppingListViewModelTelegram";
            this.exportShoppingListViewModelTelegram.Size = new System.Drawing.Size(295, 280);
            this.exportShoppingListViewModelTelegram.TabIndex = 2;
            this.exportShoppingListViewModelTelegram.Title = "Export";
            // 
            // labelSubtitle
            // 
            this.labelSubtitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelSubtitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSubtitle.ForeColor = System.Drawing.Color.DimGray;
            this.labelSubtitle.Location = new System.Drawing.Point(3, 63);
            this.labelSubtitle.Name = "labelSubtitle";
            this.labelSubtitle.Size = new System.Drawing.Size(959, 38);
            this.labelSubtitle.TabIndex = 1;
            this.labelSubtitle.Text = "Choose how you want to export your current shopping list";
            this.labelSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelTitle
            // 
            this.labelTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.ForeColor = System.Drawing.Color.Black;
            this.labelTitle.Location = new System.Drawing.Point(3, 2);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(959, 58);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Export as you like";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ExportShoppingListView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(1005, 450);
            this.Controls.Add(this.panelExportDisplay);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ExportShoppingListView";
            this.Text = "Export Shopping List View";
            this.Shown += new System.EventHandler(this.ExportShoppingListView_Shown);
            this.Resize += new System.EventHandler(this.ExportShoppingListView_Resize);
            this.panelExportDisplay.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.flowLayoutPanelExportTypes.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelExportDisplay;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelSubtitle;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelExportTypes;
        private SmartCart.ViewModels.ExportShoppingListViewModel exportShoppingListViewModelPdf;
        private SmartCart.ViewModels.ExportShoppingListViewModel exportShoppingListViewModelEmail;
        private SmartCart.ViewModels.ExportShoppingListViewModel exportShoppingListViewModelTelegram;
    }
}