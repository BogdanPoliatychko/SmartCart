namespace SmartCart.ViewModels
{
    partial class ExportShoppingListViewModel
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelExportWidget = new System.Windows.Forms.Panel();
            this.labelDescription = new System.Windows.Forms.Label();
            this.labelTitle = new System.Windows.Forms.Label();
            this.iconPictureBoxExport = new FontAwesome.Sharp.IconPictureBox();
            this.panelExportWidget.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBoxExport)).BeginInit();
            this.SuspendLayout();
            // 
            // panelExportWidget
            // 
            this.panelExportWidget.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelExportWidget.BackColor = System.Drawing.SystemColors.Window;
            this.panelExportWidget.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelExportWidget.Controls.Add(this.labelDescription);
            this.panelExportWidget.Controls.Add(this.labelTitle);
            this.panelExportWidget.Controls.Add(this.iconPictureBoxExport);
            this.panelExportWidget.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panelExportWidget.Location = new System.Drawing.Point(10, 10);
            this.panelExportWidget.Name = "panelExportWidget";
            this.panelExportWidget.Size = new System.Drawing.Size(275, 260);
            this.panelExportWidget.TabIndex = 0;
            this.panelExportWidget.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ExportWidget_MouseDown);
            this.panelExportWidget.MouseEnter += new System.EventHandler(this.ExportWidget_MouseEnter);
            this.panelExportWidget.MouseLeave += new System.EventHandler(this.ExportWidget_MouseLeave);
            // 
            // labelDescription
            // 
            this.labelDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelDescription.AutoEllipsis = true;
            this.labelDescription.BackColor = System.Drawing.Color.Transparent;
            this.labelDescription.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDescription.ForeColor = System.Drawing.Color.DimGray;
            this.labelDescription.Location = new System.Drawing.Point(10, 181);
            this.labelDescription.Name = "labelDescription";
            this.labelDescription.Size = new System.Drawing.Size(253, 66);
            this.labelDescription.TabIndex = 2;
            this.labelDescription.Text = "Export description";
            this.labelDescription.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.labelDescription.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ExportWidget_MouseDown);
            this.labelDescription.MouseEnter += new System.EventHandler(this.ExportWidget_MouseEnter);
            this.labelDescription.MouseLeave += new System.EventHandler(this.ExportWidget_MouseLeave);
            // 
            // labelTitle
            // 
            this.labelTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelTitle.BackColor = System.Drawing.Color.Transparent;
            this.labelTitle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.ForeColor = System.Drawing.Color.Black;
            this.labelTitle.Location = new System.Drawing.Point(10, 126);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(253, 40);
            this.labelTitle.TabIndex = 1;
            this.labelTitle.Text = "Export";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ExportWidget_MouseDown);
            this.labelTitle.MouseEnter += new System.EventHandler(this.ExportWidget_MouseEnter);
            this.labelTitle.MouseLeave += new System.EventHandler(this.ExportWidget_MouseLeave);
            // 
            // iconPictureBoxExport
            // 
            this.iconPictureBoxExport.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.iconPictureBoxExport.BackColor = System.Drawing.Color.Transparent;
            this.iconPictureBoxExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.iconPictureBoxExport.ForeColor = System.Drawing.Color.SeaGreen;
            this.iconPictureBoxExport.IconChar = FontAwesome.Sharp.IconChar.None;
            this.iconPictureBoxExport.IconColor = System.Drawing.Color.SeaGreen;
            this.iconPictureBoxExport.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconPictureBoxExport.IconSize = 92;
            this.iconPictureBoxExport.Location = new System.Drawing.Point(90, 21);
            this.iconPictureBoxExport.Name = "iconPictureBoxExport";
            this.iconPictureBoxExport.Size = new System.Drawing.Size(92, 92);
            this.iconPictureBoxExport.TabIndex = 0;
            this.iconPictureBoxExport.TabStop = false;
            this.iconPictureBoxExport.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ExportWidget_MouseDown);
            this.iconPictureBoxExport.MouseEnter += new System.EventHandler(this.ExportWidget_MouseEnter);
            this.iconPictureBoxExport.MouseLeave += new System.EventHandler(this.ExportWidget_MouseLeave);
            // 
            // ExportShoppingListViewModel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.panelExportWidget);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Margin = new System.Windows.Forms.Padding(14, 0, 14, 0);
            this.Name = "ExportShoppingListViewModel";
            this.Size = new System.Drawing.Size(295, 280);
            this.panelExportWidget.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBoxExport)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelExportWidget;
        private FontAwesome.Sharp.IconPictureBox iconPictureBoxExport;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelDescription;
    }
}