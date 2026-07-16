using FontAwesome.Sharp;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartCart.ViewModels
{
    // shopping list export type
    public enum ShoppingListExportType
    {
        Pdf,
        Email,
        Telegram
    }

    public partial class ExportShoppingListViewModel : UserControl
    {
        public event EventHandler OnExportClick; // event for export widget click

        private ShoppingListExportType _exportType; // export type

        public ShoppingListExportType ExportType // export type
        {
            get => _exportType;
            set => _exportType = value;
        }

        public IconChar ExportIcon // export icon
        {
            get => iconPictureBoxExport.IconChar;
            set => iconPictureBoxExport.IconChar = value;
        }

        public Color ExportIconColor // export icon color
        {
            get => iconPictureBoxExport.IconColor;
            set
            {
                iconPictureBoxExport.IconColor = value;
                iconPictureBoxExport.ForeColor = value;
            }
        }

        public string Title // export title
        {
            get => labelTitle.Text.Trim();
            set => labelTitle.Text = value;
        }

        public string Description // export description
        {
            get => labelDescription.Text.Trim();
            set => labelDescription.Text = value;
        }

        // constructor
        public ExportShoppingListViewModel()
        {
            InitializeComponent();
        }

        // export widget click
        private void ExportWidget_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            panelExportWidget.BackColor = SystemColors.Window;

            OnExportClick?.Invoke(this, EventArgs.Empty);
        }

        // export widget mouse enter
        private void ExportWidget_MouseEnter(object sender, EventArgs e) =>
            panelExportWidget.BackColor = Color.FromArgb(235, 255, 240);

        // export widget mouse leave
        private void ExportWidget_MouseLeave(object sender, EventArgs e)
        {
            Point cursorPosition = panelExportWidget.PointToClient(Cursor.Position);

            if (panelExportWidget.ClientRectangle.Contains(cursorPosition))
                return;

            panelExportWidget.BackColor = SystemColors.Window;
        }
    }
}
