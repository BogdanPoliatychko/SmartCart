using FontAwesome.Sharp;
using SmartCart.Helpers;
using SmartCart.ViewModels;
using System;
using System.Windows.Forms;

namespace SmartCart
{
    public partial class ExportShoppingListView : Form
    {
        public event EventHandler OnPdfExportClick; // event for PDF export
        public event EventHandler OnEmailExportClick; // event for Email export
        public event EventHandler OnTelegramExportClick; // event for Telegram export

        // constructor
        public ExportShoppingListView()
        {
            InitializeComponent();

            ConfigureExportWidgets();
        }

        // configure export widgets
        private void ConfigureExportWidgets()
        {
            // configure PDF export widget
            exportShoppingListViewModelPdf.ExportType = ShoppingListExportType.Pdf;
            exportShoppingListViewModelPdf.ExportIcon = IconChar.FilePdf;
            exportShoppingListViewModelPdf.ExportIconColor = System.Drawing.Color.FromArgb(220, 53, 69);
            exportShoppingListViewModelPdf.Title = "PDF";
            exportShoppingListViewModelPdf.Description = "Export shopping list as PDF document";

            // configure Email export widget
            exportShoppingListViewModelEmail.ExportType = ShoppingListExportType.Email;
            exportShoppingListViewModelEmail.ExportIcon = IconChar.Envelope;
            exportShoppingListViewModelEmail.ExportIconColor = System.Drawing.Color.SeaGreen;
            exportShoppingListViewModelEmail.Title = "Email";
            exportShoppingListViewModelEmail.Description = "Send shopping list to your email";

            // configure Telegram export widget
            exportShoppingListViewModelTelegram.ExportType = ShoppingListExportType.Telegram;
            exportShoppingListViewModelTelegram.ExportIcon = IconChar.PaperPlane;
            exportShoppingListViewModelTelegram.ExportIconColor = System.Drawing.Color.FromArgb(0, 136, 204);
            exportShoppingListViewModelTelegram.Title = "Telegram";
            exportShoppingListViewModelTelegram.Description = "Send shopping list through Telegram bot";

            // subscribe to PDF export widget click
            exportShoppingListViewModelPdf.OnExportClick += (sender, e) =>
                OnPdfExportClick?.Invoke(this, EventArgs.Empty);

            // subscribe to Email export widget click
            exportShoppingListViewModelEmail.OnExportClick += (sender, e) =>
                OnEmailExportClick?.Invoke(this, EventArgs.Empty);

            // subscribe to Telegram export widget click
            exportShoppingListViewModelTelegram.OnExportClick += (sender, e) =>
                OnTelegramExportClick?.Invoke(this, EventArgs.Empty);
        }

        // export shopping list view shown
        private void ExportShoppingListView_Shown(object sender, EventArgs e) => RefreshExportDisplayLayout();

        // export shopping list view resize
        private void ExportShoppingListView_Resize(object sender, EventArgs e) => RefreshExportDisplayLayout();

        // refresh export display layout
        public void RefreshExportDisplayLayout()
        {
            if (panelExportDisplay.ClientSize.Width <= 0 || panelExportDisplay.ClientSize.Height <= 0)
                return;

            ViewCenteringHelper.CenterFixedContent(panelExportDisplay, panelContent, 0, 20, 32);

            CenterExportWidgetsRow();
        }

        // center export widgets inside flow layout panel
        private void CenterExportWidgetsRow()
        {
            // calculate total width of all export widgets with margins
            int widgetsWidth =
                exportShoppingListViewModelPdf.Width +
                exportShoppingListViewModelEmail.Width +
                exportShoppingListViewModelTelegram.Width +
                exportShoppingListViewModelPdf.Margin.Horizontal +
                exportShoppingListViewModelEmail.Margin.Horizontal +
                exportShoppingListViewModelTelegram.Margin.Horizontal;

            // calculate left padding to center widgets row
            int leftPadding = Math.Max(0, (flowLayoutPanelExportTypes.ClientSize.Width - widgetsWidth) / 2);

            flowLayoutPanelExportTypes.Padding = new Padding(leftPadding, 0, 0, 0);
        }
    }
}
