using FontAwesome.Sharp;
using Newtonsoft.Json;
using SmartCart.Helpers;
using SmartCart.Models;
using SmartCart.ViewModels;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartCart
{
    public partial class ShoppingListHistoryView : Form
    {
        public List<UserModel> users; // all users
        public UserModel currentUser; // current logged in user

        public List<MarketModel> markets; // all markets for history market icons
        // shopping list history image loading tasks
        private readonly List<Task> shoppingListHistoryImageLoadingTasks = new List<Task>(); 
        public bool isServerAvailable = true; // is ServerAPI available
        public bool isMarketsLoaded = false; // are markets loaded
        public bool isMarketsNotFound = false; // are markets not found

        private const int shoppingListHistoryGroupHeaderHeight = 183; // history group header height
        private const int shoppingListHistoryProductPanelLeftOffset = 10; // inner product panel left offset
        private const int shoppingListHistoryProductPanelRightOffset = 10; // inner product panel right offset
        private const int shoppingListHistoryProductPanelTopOffset = 10; // inner product panel top offset
        private const int shoppingListHistoryProductPanelBottomOffset = 11; // inner product panel bottom offset

        public bool isShoppingListHistoryItemsLoaded = false; // are shopping list history items loaded
        private bool isShoppingListHistoryLayoutUpdating; // is shopping list history layout updating
        // is initial shopping list history layout completed
        private bool isInitialShoppingListHistoryLayoutCompleted;
        // is first shopping list history display ready
        public bool isInitialShoppingListHistoryDisplayReady = false;
        private int lastShoppingListHistoryItemWidth = -1; // last applied shopping list history item width
        private bool isShoppingListHistoryResizeRefreshScheduled = false; // is resize refresh scheduled

        public decimal shoppingListHistoryTotalPrice = 0; // total shopping list history price
        public event EventHandler OnShoppingListHistoryEmpty; // event for empty shopping list history

        private const int totalNutritionHistoryLeftOffset = 16; // total nutrition label left offset
        // minimum gap between total nutrition and total price
        private const int totalNutritionHistoryGapFromTotalPrice = 20;
        // gap between total nutrition and right edge of screen
        private const int totalNutritionHistoryRightOffset = 34;
        private const int totalNutritionHistoryMinWidth = 80; // total nutrition label minimum width

        // constructor
        public ShoppingListHistoryView(UserModel user)
        {
            InitializeComponent();

            // enable double buffering for control to reduce flickering
            ControlDoubleBufferHelper.EnableDoubleBuffering(flowLayoutPanelShoppingListHistoryItemsDisplay);

            // save given user
            currentUser = user;
            currentUser?.Normalize();

            // init lists
            users = new List<UserModel>();
            markets = new List<MarketModel>();

            // hide history items until MainWindow finishes loading process
            HideFlowLayoutPanelShoppingListHistoryItemsDisplay();
        }

        // load shopping list history data
        public async Task LoadShoppingListHistoryDataAsync()
        {
            isShoppingListHistoryItemsLoaded = false;
            isInitialShoppingListHistoryDisplayReady = false;
            isInitialShoppingListHistoryLayoutCompleted = false;

            await GetMarketsDataFromServerAPI();

            AddAllShoppingListHistoryItemsWidgets();

            isShoppingListHistoryItemsLoaded = true;

            CalculateShoppingListHistoryTotalPriceAndNutrition();

            // complete layout after controls were created, but do not wait for all server images
            CompleteInitialShoppingListHistoryLayout();
        }

        // get markets data from ServerAPI
        private async Task GetMarketsDataFromServerAPI()
        {
            markets = new List<MarketModel>();

            try
            {
                // get markets data from ServerAPI
                using HttpClient httpClient = new HttpClient();
                using HttpResponseMessage response = await httpClient.GetAsync(ApiRoutes.Markets);

                // save markets data to markets list
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    string responseString = await response.Content.ReadAsStringAsync();
                    markets = JsonConvert.DeserializeObject<List<MarketModel>>(responseString)
                        ?? new List<MarketModel>();

                    foreach (MarketModel market in markets)
                        market.Normalize();

                    isMarketsLoaded = true;
                    return;
                }

                if (response.StatusCode == HttpStatusCode.NotFound)
                    isMarketsNotFound = true;
            }
            catch { isServerAvailable = false; }
            finally { isMarketsLoaded = true; }
        }

        // add all shopping list history item widgets grouped by export date
        private void AddAllShoppingListHistoryItemsWidgets()
        {
            flowLayoutPanelShoppingListHistoryItemsDisplay.Controls.Clear();
            shoppingListHistoryImageLoadingTasks.Clear();

            if (currentUser == null ||
                currentUser.ShoppingListHistoryItems == null ||
                currentUser.ShoppingListHistoryItems.Count == 0)
            {
                OnShoppingListHistoryEmpty?.Invoke(this, EventArgs.Empty);
                return;
            }

            // get shopping list history groups by export date
            List<IGrouping<DateTime, ShoppingListHistoryItemModel>> shoppingListHistoryGroups =
                GetShoppingListHistoryGroups();

            int groupNumber = shoppingListHistoryGroups.Count;
            foreach (IGrouping<DateTime, ShoppingListHistoryItemModel> shoppingListHistoryGroup
                in shoppingListHistoryGroups)
            {
                // add shopping list history group header widget
                AddShoppingListHistoryGroupHeaderWidget(shoppingListHistoryGroup, groupNumber);

                int itemNumber = 1;
                foreach (ShoppingListHistoryItemModel shoppingListHistoryItem in shoppingListHistoryGroup)
                {
                    if (shoppingListHistoryItem == null)
                        continue;

                    // add shopping list history item widget
                    AddShoppingListHistoryItemWidget(shoppingListHistoryItem, itemNumber);

                    itemNumber++;
                }

                groupNumber--;
            }
        }

        // get shopping list history groups by export date
        private List<IGrouping<DateTime, ShoppingListHistoryItemModel>> GetShoppingListHistoryGroups()
        {
            if (currentUser?.ShoppingListHistoryItems == null)
                return new List<IGrouping<DateTime, ShoppingListHistoryItemModel>>();

            return currentUser.ShoppingListHistoryItems
                .Where(item => item != null)
                .OrderByDescending(item => item.SavedAt)
                .GroupBy(item => item.SavedAt).ToList();
        }

        // add shopping list history group header widget
        private void AddShoppingListHistoryGroupHeaderWidget(
            IGrouping<DateTime, ShoppingListHistoryItemModel> shoppingListHistoryGroup, int exportNumber)
        {
            decimal groupTotalPrice = shoppingListHistoryGroup.Sum(item => item.TotalPriceSnapshot);
            string groupTotalNutrition = CreateShoppingListHistoryGroupNutritionText(shoppingListHistoryGroup);

            Panel panelShoppingListHistoryGroupHeader = new Panel
            {
                Name = $"panelShoppingListHistoryGroupHeader{exportNumber}",
                Width = CalculateShoppingListHistoryItemWidth(),
                Height = CalculateShoppingListHistoryGroupHeaderHeight(),
                BackColor = Color.FromArgb(241, 241, 241),
                Margin = GetShoppingListHistoryGroupHeaderMargin(),
                BorderStyle = BorderStyle.FixedSingle
            };
            Label labelExportTitle = new Label
            {
                Name = "labelShoppingListHistoryExportTitle",
                AutoSize = false,
                Location = new Point(16, 16),
                Size = new Size(panelShoppingListHistoryGroupHeader.Width - 36, 32),
                Font = new Font("Microsoft Sans Serif", 12.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                Text = $"Export #{exportNumber} · {shoppingListHistoryGroup.Key:dd.MM.yyyy HH:mm}"
            };
            Label labelExportItemsCount = new Label
            {
                AutoSize = false,
                Location = new Point(16, 57),
                Size = new Size(panelShoppingListHistoryGroupHeader.Width - 36, 27),
                Font = new Font("Microsoft Sans Serif", 11F),
                ForeColor = Color.FromArgb(60, 60, 60),
                Text = $"Items: {shoppingListHistoryGroup.Count()}"
            };
            Label labelExportTotalPrice = new Label
            {
                AutoSize = false,
                Location = new Point(16, 87),
                Size = new Size(panelShoppingListHistoryGroupHeader.Width - 36, 27),
                Font = new Font("Microsoft Sans Serif", 11F),
                ForeColor = Color.FromArgb(60, 60, 60),
                Text = $"Total cost:  {FormatPrice(groupTotalPrice)}"
            };
            Label labelExportNutrition = new Label
            {
                Name = "labelShoppingListHistoryExportNutrition",
                AutoSize = false,
                Location = new Point(16, 119),
                Size = new Size(panelShoppingListHistoryGroupHeader.Width - 36, 27),
                Font = new Font("Microsoft Sans Serif", 11F),
                ForeColor = Color.FromArgb(60, 60, 60),
                Text = $"Total nutrition:  {groupTotalNutrition}"
            };

            panelShoppingListHistoryGroupHeader.Controls.Add(labelExportTitle);
            panelShoppingListHistoryGroupHeader.Controls.Add(labelExportItemsCount);
            panelShoppingListHistoryGroupHeader.Controls.Add(labelExportTotalPrice);
            panelShoppingListHistoryGroupHeader.Controls.Add(labelExportNutrition);

            flowLayoutPanelShoppingListHistoryItemsDisplay.Controls.Add(panelShoppingListHistoryGroupHeader);
        }

        // add shopping list history item widget
        private void AddShoppingListHistoryItemWidget(ShoppingListHistoryItemModel shoppingListHistoryItem,
            int itemNumber)
        {
            if (shoppingListHistoryItem == null)
                return;

            shoppingListHistoryItem.Normalize();

            MarketModel market = markets?
                .FirstOrDefault(marketItem => marketItem.ID == shoppingListHistoryItem.MarketID);

            string marketName = !string.IsNullOrWhiteSpace(shoppingListHistoryItem.MarketNameSnapshot)
                ? shoppingListHistoryItem.MarketNameSnapshot
                : market?.Name ?? shoppingListHistoryItem.MarketID;

            // create shopping list history item widget
            ShoppingListItemViewModel shoppingListHistoryItemWidget = new ShoppingListItemViewModel()
            {
                ProductID = shoppingListHistoryItem.ProductID,
                ProductImage = ImageHelper.LoadProductImage(),
                Title = $"{itemNumber}. {shoppingListHistoryItem.ProductNameSnapshot}",

                MarketName = marketName,
                MarketImage = market != null ? ImageHelper.LoadMarketImage() : null,
                Category = shoppingListHistoryItem.CategorySnapshot,

                Price = shoppingListHistoryItem.UnitPriceSnapshot,
                OldPrice = shoppingListHistoryItem.RegularUnitPriceSnapshot,

                DiscountPercent = shoppingListHistoryItem.DiscountPercentSnapshot,
                DiscountEndDate = null,
                IsDiscountActive = shoppingListHistoryItem.HasDiscountSnapshot &&
                    shoppingListHistoryItem.DiscountPercentSnapshot > 0 &&
                    shoppingListHistoryItem.RegularUnitPriceSnapshot > shoppingListHistoryItem.UnitPriceSnapshot,

                Quantity = shoppingListHistoryItem.Quantity,
                PackageSize = shoppingListHistoryItem.PackageSizeSnapshot,
                Unit = shoppingListHistoryItem.UnitSnapshot,

                CaloriesPer100g = shoppingListHistoryItem.CaloriesPer100gSnapshot,
                ProteinsPer100g = shoppingListHistoryItem.ProteinsPer100gSnapshot,
                FatsPer100g = shoppingListHistoryItem.FatsPer100gSnapshot,
                CarbohydratesPer100g = shoppingListHistoryItem.CarbohydratesPer100gSnapshot
            };

            shoppingListHistoryItemWidget.TotalPrice = shoppingListHistoryItem.TotalPriceSnapshot > 0
                ? shoppingListHistoryItem.TotalPriceSnapshot
                : shoppingListHistoryItemWidget.Price * shoppingListHistoryItemWidget.Quantity;

            // load server product image if product image is stored on server
            shoppingListHistoryImageLoadingTasks.Add(
                LoadServerShoppingListHistoryProductImageIfNeededAsync(
                    shoppingListHistoryItemWidget, shoppingListHistoryItem.ProductImageSnapshot));

            // load server market image if market image is stored on server
            shoppingListHistoryImageLoadingTasks.Add(
                LoadServerShoppingListHistoryMarketImageIfNeededAsync(
                    shoppingListHistoryItemWidget, market));

            // shopping list history is read-only at this stage
            MakeShoppingListHistoryItemWidgetReadOnly(shoppingListHistoryItemWidget);

            if (lastShoppingListHistoryItemWidth > 0)
                shoppingListHistoryItemWidget.Width = lastShoppingListHistoryItemWidth;

            flowLayoutPanelShoppingListHistoryItemsDisplay.Controls.Add(shoppingListHistoryItemWidget);
        }

        // get shopping list history item reference margin
        private Padding GetShoppingListHistoryItemReferenceMargin()
        {
            ShoppingListItemViewModel existingShoppingListHistoryItem =
                flowLayoutPanelShoppingListHistoryItemsDisplay.Controls
                    .OfType<ShoppingListItemViewModel>()
                    .FirstOrDefault();

            if (existingShoppingListHistoryItem != null)
                return existingShoppingListHistoryItem.Margin;

            ShoppingListItemViewModel temporaryShoppingListHistoryItem =
                new ShoppingListItemViewModel();

            Padding shoppingListHistoryItemMargin = temporaryShoppingListHistoryItem.Margin;

            temporaryShoppingListHistoryItem.Dispose();

            return shoppingListHistoryItemMargin;
        }

        // get shopping list history group header margin
        private Padding GetShoppingListHistoryGroupHeaderMargin()
        {
            Padding shoppingListHistoryItemMargin =
                GetShoppingListHistoryItemReferenceMargin();

            return new Padding(
                shoppingListHistoryItemMargin.Left + shoppingListHistoryProductPanelLeftOffset,
                shoppingListHistoryItemMargin.Top + shoppingListHistoryProductPanelTopOffset,
                shoppingListHistoryItemMargin.Right + shoppingListHistoryProductPanelRightOffset,
                shoppingListHistoryItemMargin.Bottom + shoppingListHistoryProductPanelBottomOffset);
        }

        // load server product image if product image is stored on server
        private async Task LoadServerShoppingListHistoryProductImageIfNeededAsync(
            ShoppingListItemViewModel shoppingListHistoryItemWidget, string productImageSnapshot)
        {
            if (shoppingListHistoryItemWidget == null)
                return;

            if (!ServerImageHelper.IsServerImagePath(productImageSnapshot))
                return;

            try
            {
                // load product image from server
                Image serverImage = await ServerImageHelper.LoadServerImageAsync(productImageSnapshot);

                if (serverImage == null)
                    return;

                // dispose loaded image if shopping list history item widget was already disposed
                if (shoppingListHistoryItemWidget.IsDisposed)
                {
                    serverImage.Dispose();
                    return;
                }

                Image oldImage = shoppingListHistoryItemWidget.ProductImage;

                // set loaded server image to shopping list history item widget
                shoppingListHistoryItemWidget.ProductImage = serverImage;

                oldImage?.Dispose();
            }
            catch { }
        }

        // load server market image if market image is stored on server
        private async Task LoadServerShoppingListHistoryMarketImageIfNeededAsync(
            ShoppingListItemViewModel shoppingListHistoryItemWidget, MarketModel market)
        {
            if (shoppingListHistoryItemWidget == null || market == null)
                return;

            if (!ServerImageHelper.IsServerImagePath(market.Image))
                return;

            try
            {
                // load market image from server
                Image serverImage = await ServerImageHelper.LoadServerImageAsync(market.Image);

                if (serverImage == null)
                    return;

                // dispose loaded image if shopping list history item widget was already disposed
                if (shoppingListHistoryItemWidget.IsDisposed)
                {
                    serverImage.Dispose();
                    return;
                }

                Image oldImage = shoppingListHistoryItemWidget.MarketImage;

                // set loaded server image to shopping list history item market icon
                shoppingListHistoryItemWidget.MarketImage = serverImage;

                oldImage?.Dispose();
            }
            catch { }
        }

        // make shopping list history item widget read-only
        private void MakeShoppingListHistoryItemWidgetReadOnly(
            ShoppingListItemViewModel shoppingListHistoryItemWidget)
        {
            if (shoppingListHistoryItemWidget == null)
                return;

            DisableShoppingListHistoryItemEditControls(shoppingListHistoryItemWidget);
            shoppingListHistoryItemWidget.Cursor = Cursors.Default;
        }

        // disable quantity edit controls inside shopping list history item widget
        private void DisableShoppingListHistoryItemEditControls(Control parentControl)
        {
            foreach (Control control in parentControl.Controls)
            {
                if (control is IconButton iconButton &&
                    (iconButton.Name == "iconButtonMinus" || iconButton.Name == "iconButtonPlus"))
                {
                    iconButton.Enabled = false;
                    iconButton.Cursor = Cursors.Default;
                    iconButton.IconColor = Color.Gainsboro;
                }

                if (control is TextBox textBox && control.Name == "textBoxQuantity")
                {
                    textBox.ReadOnly = true;
                    textBox.TabStop = false;
                    textBox.Cursor = Cursors.Default;
                    textBox.BackColor = SystemColors.Window;
                }

                if (control.HasChildren)
                    DisableShoppingListHistoryItemEditControls(control);
            }
        }

        // calculate shopping list history total price and nutrition
        public void CalculateShoppingListHistoryTotalPriceAndNutrition()
        {
            shoppingListHistoryTotalPrice = currentUser?.ShoppingListHistoryItems == null
                ? 0 : currentUser.ShoppingListHistoryItems
                        .Where(item => item != null)
                        .Sum(item => item.TotalPriceSnapshot > 0
                            ? item.TotalPriceSnapshot
                            : item.UnitPriceSnapshot * item.Quantity);

            labelShoppingListHistoryTotalPrice.Text =
                $"Total cost:   {shoppingListHistoryTotalPrice:0.00} ₴";

            UpdateShoppingListHistoryTotalNutrition();
            AlignShoppingListHistoryTotalNutritionLabel();
        }

        // update total shopping list history nutrition label
        private void UpdateShoppingListHistoryTotalNutrition()
        {
            if (currentUser?.ShoppingListHistoryItems == null)
            {
                labelShoppingListHistoryTotalNutrition.Text =
                    "0 kcal  ·  P 0.0g  ·  F 0.0g  ·  C 0.0g";
                AlignShoppingListHistoryTotalNutritionLabel();
                return;
            }

            decimal totalCalories = 0;
            decimal totalProteins = 0;
            decimal totalFats = 0;
            decimal totalCarbohydrates = 0;

            // get nutrition from all shopping list history items
            foreach (ShoppingListHistoryItemModel shoppingListHistoryItem in currentUser.ShoppingListHistoryItems)
            {
                if (shoppingListHistoryItem == null)
                    continue;

                shoppingListHistoryItem.Normalize();

                decimal? packageWeightInGrams = GetPackageWeightInGrams(
                    shoppingListHistoryItem.PackageSizeSnapshot, shoppingListHistoryItem.UnitSnapshot);

                if (!packageWeightInGrams.HasValue || packageWeightInGrams.Value <= 0)
                    continue;

                decimal quantityMultiplier = shoppingListHistoryItem.Quantity;
                decimal packageMultiplier = packageWeightInGrams.Value / 100m * quantityMultiplier;

                // calculate total shopping list history nutrition
                totalCalories += (shoppingListHistoryItem.CaloriesPer100gSnapshot ?? 0) * packageMultiplier;
                totalProteins += (shoppingListHistoryItem.ProteinsPer100gSnapshot ?? 0) * packageMultiplier;
                totalFats += (shoppingListHistoryItem.FatsPer100gSnapshot ?? 0) * packageMultiplier;
                totalCarbohydrates += 
                    (shoppingListHistoryItem.CarbohydratesPer100gSnapshot ?? 0) * packageMultiplier;
            }

            labelShoppingListHistoryTotalNutrition.Text = $"{totalCalories:0} kcal  ·  " +
                $"P {totalProteins:0.#}g  ·  " + $"F {totalFats:0.#}g  ·  " +
                $"C {totalCarbohydrates:0.#}g";

            AlignShoppingListHistoryTotalNutritionLabel();
        }

        // create shopping list history group nutrition text
        private static string CreateShoppingListHistoryGroupNutritionText(
            IEnumerable<ShoppingListHistoryItemModel> shoppingListHistoryItems)
        {
            decimal totalCalories = shoppingListHistoryItems.Sum(item =>
                CalculateShoppingListHistoryTotalNutritionValue(item.CaloriesPer100gSnapshot, item));
            decimal totalProteins = shoppingListHistoryItems.Sum(item =>
                CalculateShoppingListHistoryTotalNutritionValue(item.ProteinsPer100gSnapshot, item));
            decimal totalFats = shoppingListHistoryItems.Sum(item =>
                CalculateShoppingListHistoryTotalNutritionValue(item.FatsPer100gSnapshot, item));
            decimal totalCarbohydrates = shoppingListHistoryItems.Sum(item =>
                CalculateShoppingListHistoryTotalNutritionValue(item.CarbohydratesPer100gSnapshot, item));

            return $"{Math.Round(totalCalories, 0)} kcal · " +
                   $"P {FormatMacro(totalProteins)} · " +
                   $"F {FormatMacro(totalFats)} · " +
                   $"C {FormatMacro(totalCarbohydrates)}";
        }

        // calculate total nutrition value for shopping list history item
        private static decimal CalculateShoppingListHistoryTotalNutritionValue(decimal? valuePer100g,
            ShoppingListHistoryItemModel shoppingListHistoryItem)
        {
            if (!valuePer100g.HasValue || shoppingListHistoryItem == null)
                return 0;

            decimal packageSizeIn100g = GetShoppingListHistoryPackageSizeIn100g(
                shoppingListHistoryItem.PackageSizeSnapshot, shoppingListHistoryItem.UnitSnapshot);

            return valuePer100g.Value * packageSizeIn100g * shoppingListHistoryItem.Quantity;
        }

        // calculate total nutrition value for shopping list history item
        private static decimal CalculateShoppingListHistoryTotalNutritionValue(int? valuePer100g,
            ShoppingListHistoryItemModel shoppingListHistoryItem)
        {
            if (!valuePer100g.HasValue || shoppingListHistoryItem == null)
                return 0;

            decimal packageSizeIn100g = GetShoppingListHistoryPackageSizeIn100g(
                shoppingListHistoryItem.PackageSizeSnapshot, shoppingListHistoryItem.UnitSnapshot);

            return valuePer100g.Value * packageSizeIn100g * shoppingListHistoryItem.Quantity;
        }

        // calculate package size in 100g/100ml units for history item
        private static decimal GetShoppingListHistoryPackageSizeIn100g(decimal packageSize,
            ProductUnit unit)
        {
            decimal safePackageSize = packageSize <= 0 ? 1 : packageSize;

            return unit switch
            {
                ProductUnit.Kilogram => safePackageSize * 10,
                ProductUnit.Liter => safePackageSize * 10,
                ProductUnit.Gram => safePackageSize / 100,
                ProductUnit.Milliliter => safePackageSize / 100,
                _ => safePackageSize / 100
            };
        }

        // format macro value
        private static string FormatMacro(decimal value) =>
            $"{value.ToString("0.#", CultureInfo.InvariantCulture)}g";

        // format price
        private static string FormatPrice(decimal price) =>
            $"{price.ToString("0.00", CultureInfo.InvariantCulture)} ₴";

        // get package weight in grams
        private decimal? GetPackageWeightInGrams(decimal packageSize, ProductUnit unit)
        {
            if (packageSize <= 0)
                return null;

            string unitName = unit.ToString().ToLowerInvariant();

            if (unitName.Contains("kilogram") || unitName == "kg")
                return packageSize * 1000m;
            if (unitName.Contains("gram") || unitName == "g")
                return packageSize;
            if (unitName.Contains("milliliter") || unitName == "ml")
                return packageSize;
            if (unitName.Contains("liter") || unitName == "l")
                return packageSize * 1000m;

            return null;
        }

        // clear shopping list history display
        public void ClearShoppingListHistoryDisplay()
        {
            flowLayoutPanelShoppingListHistoryItemsDisplay.SuspendLayout();

            flowLayoutPanelShoppingListHistoryItemsDisplay.Controls.Clear();
            shoppingListHistoryTotalPrice = 0;

            flowLayoutPanelShoppingListHistoryItemsDisplay.ResumeLayout(true);

            CalculateShoppingListHistoryTotalPriceAndNutrition();
            RefreshShoppingListHistoryLayoutAfterSearch();
        }

        // clear shopping list history UI immediately
        public void ClearShoppingListHistoryItemsImmediately()
        {
            if (flowLayoutPanelShoppingListHistoryItemsDisplay == null ||
                flowLayoutPanelShoppingListHistoryItemsDisplay.IsDisposed)
                return;

            flowLayoutPanelShoppingListHistoryItemsDisplay.SuspendLayout();

            try
            {
                foreach (Control control in flowLayoutPanelShoppingListHistoryItemsDisplay.Controls)
                    control.Dispose();

                flowLayoutPanelShoppingListHistoryItemsDisplay.Controls.Clear();
            }
            finally { flowLayoutPanelShoppingListHistoryItemsDisplay.ResumeLayout(true); }

            shoppingListHistoryTotalPrice = 0;
            CalculateShoppingListHistoryTotalPriceAndNutrition();
        }

        // refresh shopping list history layout after search
        public void RefreshShoppingListHistoryLayoutAfterSearch()
        {
            UpdateShoppingListHistoryItemsLayout(true);

            flowLayoutPanelShoppingListHistoryItemsDisplay.PerformLayout();
            flowLayoutPanelShoppingListHistoryItemsDisplay.HideHorizontalScrollBar();
        }

        // update shopping list history item layout
        private void UpdateShoppingListHistoryItemsLayout(bool forceUpdate = false)
        {
            if (isShoppingListHistoryLayoutUpdating)
                return;

            if (flowLayoutPanelShoppingListHistoryItemsDisplay == null ||
                flowLayoutPanelShoppingListHistoryItemsDisplay.IsDisposed)
                return;

            // calculate shopping list history item width
            int shoppingListHistoryItemWidth = CalculateShoppingListHistoryItemWidth();
            if (shoppingListHistoryItemWidth <= 0)
                return;

            // skip item width update if width has not changed
            if (!forceUpdate && lastShoppingListHistoryItemWidth == shoppingListHistoryItemWidth)
            {
                UpdateShoppingListHistoryGroupHeadersLayout(shoppingListHistoryItemWidth);

                AlignShoppingListHistoryTotalNutritionLabel();
                flowLayoutPanelShoppingListHistoryItemsDisplay.HideHorizontalScrollBar();

                return;
            }

            try
            {
                isShoppingListHistoryLayoutUpdating = true;
                lastShoppingListHistoryItemWidth = shoppingListHistoryItemWidth;
                flowLayoutPanelShoppingListHistoryItemsDisplay.SuspendLayout();

                // update width of all shopping list history controls
                foreach (Control control in flowLayoutPanelShoppingListHistoryItemsDisplay.Controls)
                {
                    if (control is ShoppingListItemViewModel shoppingListHistoryItemWidget)
                    {
                        if (shoppingListHistoryItemWidget.Width != shoppingListHistoryItemWidth)
                            shoppingListHistoryItemWidget.Width = shoppingListHistoryItemWidth;
                        continue;
                    }

                    if (control is Panel shoppingListHistoryGroupHeaderPanel &&
                        shoppingListHistoryGroupHeaderPanel.Name.StartsWith("panelShoppingListHistoryGroupHeader"))
                        UpdateShoppingListHistoryGroupHeaderLayout(
                            shoppingListHistoryGroupHeaderPanel, shoppingListHistoryItemWidth);
                }

                // clear horizontal AutoScroll minimum size to avoid horizontal scrolling
                flowLayoutPanelShoppingListHistoryItemsDisplay.AutoScrollMinSize = new Size(
                    0, flowLayoutPanelShoppingListHistoryItemsDisplay.AutoScrollMinSize.Height);
            }
            finally
            {
                flowLayoutPanelShoppingListHistoryItemsDisplay.ResumeLayout(false);
                isShoppingListHistoryLayoutUpdating = false;
            }

            AlignShoppingListHistoryTotalNutritionLabel();

            flowLayoutPanelShoppingListHistoryItemsDisplay.PerformLayout();
            flowLayoutPanelShoppingListHistoryItemsDisplay.HideHorizontalScrollBar();
        }

        // update shopping list history group headers layout
        private void UpdateShoppingListHistoryGroupHeadersLayout(int shoppingListHistoryItemWidth)
        {
            if (flowLayoutPanelShoppingListHistoryItemsDisplay == null ||
                flowLayoutPanelShoppingListHistoryItemsDisplay.IsDisposed)
                return;

            foreach (Panel shoppingListHistoryGroupHeaderPanel in
                flowLayoutPanelShoppingListHistoryItemsDisplay.Controls.OfType<Panel>()
                    .Where(panel => panel.Name.StartsWith("panelShoppingListHistoryGroupHeader")))
            {
                UpdateShoppingListHistoryGroupHeaderLayout(
                    shoppingListHistoryGroupHeaderPanel, shoppingListHistoryItemWidth);
            }
        }

        // update shopping list history group header layout
        private void UpdateShoppingListHistoryGroupHeaderLayout(
            Panel shoppingListHistoryGroupHeaderPanel, int shoppingListHistoryItemWidth)
        {
            if (shoppingListHistoryGroupHeaderPanel == null)
                return;

            shoppingListHistoryGroupHeaderPanel.Width =
                CalculateShoppingListHistoryGroupHeaderWidth(shoppingListHistoryItemWidth) - 1;

            shoppingListHistoryGroupHeaderPanel.Height =
                CalculateShoppingListHistoryGroupHeaderHeight();

            shoppingListHistoryGroupHeaderPanel.Margin =
                GetShoppingListHistoryGroupHeaderMargin();

            foreach (Control control in shoppingListHistoryGroupHeaderPanel.Controls)
            {
                if (!(control is Label label))
                    continue;

                if (label.Name == "labelShoppingListHistoryExportTitle")
                    label.Width = shoppingListHistoryGroupHeaderPanel.Width - 36;

                if (label.Name == "labelShoppingListHistoryExportNutrition")
                    label.Width = shoppingListHistoryGroupHeaderPanel.Width - 36;
            }
        }

        // calculate shopping list history group header width
        private static int CalculateShoppingListHistoryGroupHeaderWidth(int shoppingListHistoryItemWidth)
        {
            int shoppingListHistoryGroupHeaderWidth = shoppingListHistoryItemWidth -
                shoppingListHistoryProductPanelLeftOffset -
                shoppingListHistoryProductPanelRightOffset;

            return Math.Max(1, shoppingListHistoryGroupHeaderWidth);
        }

        // calculate shopping list history group header height
        private static int CalculateShoppingListHistoryGroupHeaderHeight()
        {
            int shoppingListHistoryGroupHeaderVisibleHeight =
                shoppingListHistoryGroupHeaderHeight -
                shoppingListHistoryProductPanelTopOffset -
                shoppingListHistoryProductPanelBottomOffset;

            return Math.Max(1, shoppingListHistoryGroupHeaderVisibleHeight);
        }

        // calculate shopping list history item width without causing horizontal scrollbar
        private int CalculateShoppingListHistoryItemWidth()
        {
            const int offset = -6; // extra width offset

            // reserve width for vertical scrollbar
            int reservedVerticalScrollBarWidth = SystemInformation.VerticalScrollBarWidth;

            // get the same margin that ShoppingListItemViewModel uses
            Padding shoppingListHistoryItemMargin =
                GetShoppingListHistoryItemReferenceMargin();

            // calculate available width inside shopping list history items display panel
            int availableWidth =
                flowLayoutPanelShoppingListHistoryItemsDisplay.ClientSize.Width
                - flowLayoutPanelShoppingListHistoryItemsDisplay.Padding.Left
                - flowLayoutPanelShoppingListHistoryItemsDisplay.Padding.Right
                - reservedVerticalScrollBarWidth - offset;

            // calculate target item width without margins
            int targetWidth = availableWidth - shoppingListHistoryItemMargin.Horizontal;

            // if targetWidth is smaller than 300, forcing 300 creates horizontal scrollbar
            return Math.Max(1, targetWidth);
        }

        // refresh shopping list history layout after form resize
        private void ShoppingListHistoryView_Resize(object sender, EventArgs e) =>
            QueueShoppingListHistoryLayoutRefresh();

        // refresh shopping list history layout after panel resize
        private void FlowLayoutPanelShoppingListHistoryItemsDisplay_Resize(object sender, EventArgs e) =>
            QueueShoppingListHistoryLayoutRefresh();

        // refresh shopping list history layout after resize/maximize/minimize
        private void QueueShoppingListHistoryLayoutRefresh()
        {
            if (!isShoppingListHistoryItemsLoaded)
                return;

            if (IsDisposed || !IsHandleCreated)
                return;

            if (isShoppingListHistoryResizeRefreshScheduled)
                return;

            isShoppingListHistoryResizeRefreshScheduled = true;

            BeginInvoke(new Action(() =>
            {
                if (IsDisposed)
                    return;

                isShoppingListHistoryResizeRefreshScheduled = false;

                RefreshShoppingListHistoryDisplayLayout();
            }));
        }

        // refresh shopping list history display layout
        public void RefreshShoppingListHistoryDisplayLayout()
        {
            if (flowLayoutPanelShoppingListHistoryItemsDisplay == null ||
                flowLayoutPanelShoppingListHistoryItemsDisplay.IsDisposed)
                return;

            // reset cached width to force width recalculation
            lastShoppingListHistoryItemWidth = -1;

            UpdateShoppingListHistoryItemsLayout(true);

            flowLayoutPanelShoppingListHistoryItemsDisplay.PerformLayout();
            flowLayoutPanelShoppingListHistoryItemsDisplay.HideHorizontalScrollBar();

            AlignShoppingListHistoryTotalNutritionLabel();
        }

        // complete first shopping list history layout
        private void CompleteInitialShoppingListHistoryLayout()
        {
            if (isInitialShoppingListHistoryLayoutCompleted)
                return;

            if (IsDisposed)
                return;

            if (!IsHandleCreated)
            {
                HandleCreated -= ShoppingListHistoryView_HandleCreatedCompleteInitialLayout;
                HandleCreated += ShoppingListHistoryView_HandleCreatedCompleteInitialLayout;
                return;
            }

            BeginInvoke(new Action(() =>
            {
                if (IsDisposed)
                    return;

                UpdateShoppingListHistoryItemsLayout(true);
                flowLayoutPanelShoppingListHistoryItemsDisplay.PerformLayout();

                UpdateShoppingListHistoryItemsLayout(true);
                flowLayoutPanelShoppingListHistoryItemsDisplay.PerformLayout();

                flowLayoutPanelShoppingListHistoryItemsDisplay.HideHorizontalScrollBar();
                isInitialShoppingListHistoryLayoutCompleted = true;

                // wait until WinForms processes layout/paint queue
                BeginInvoke(new Action(() =>
                {
                    if (IsDisposed)
                        return;

                    flowLayoutPanelShoppingListHistoryItemsDisplay.Update();
                    Update();

                    isInitialShoppingListHistoryDisplayReady = true;
                }));
            }));
        }

        // wait until initial shopping list history display is ready
        public async Task WaitForInitialShoppingListHistoryDisplayReadyAsync()
        {
            while (!isInitialShoppingListHistoryDisplayReady)
            {
                if (IsDisposed)
                    return;

                await Task.Delay(50);
            }
        }

        // let UI process pending paint messages
        public async Task WaitForShoppingListHistoryUiPaintAsync()
        {
            await Task.Yield();
            await Task.Delay(100);
        }

        // complete initial shopping list history layout after handle is created
        private void ShoppingListHistoryView_HandleCreatedCompleteInitialLayout(object sender, EventArgs e)
        {
            HandleCreated -= ShoppingListHistoryView_HandleCreatedCompleteInitialLayout;

            CompleteInitialShoppingListHistoryLayout();
        }

        // align total nutrition label between total price and right edge of screen
        private void AlignShoppingListHistoryTotalNutritionLabel()
        {
            // stop if required controls are missing
            if (labelShoppingListHistoryTotalNutrition == null ||
                labelShoppingListHistoryTotalPrice == null)
                return;

            // calculate left limit after total price label
            int leftLimit = labelShoppingListHistoryTotalPrice.Right +
                totalNutritionHistoryGapFromTotalPrice;

            // calculate right limit before right edge
            int rightLimit = ClientSize.Width - totalNutritionHistoryRightOffset;

            int availableWidth = rightLimit - leftLimit;

            // shrink label if available width is too small
            if (availableWidth <= totalNutritionHistoryMinWidth)
            {
                labelShoppingListHistoryTotalNutrition.Left = leftLimit;
                labelShoppingListHistoryTotalNutrition.Width = Math.Max(1, availableWidth);
                return;
            }

            // calculate preferred label width by text size
            int preferredWidth = TextRenderer.MeasureText(labelShoppingListHistoryTotalNutrition.Text,
                labelShoppingListHistoryTotalNutrition.Font).Width + 12;

            // limit label width by available width
            int targetWidth = Math.Min(preferredWidth, availableWidth);

            int centeredLeft = leftLimit + (availableWidth - targetWidth) / 2;

            // move label slightly to the left
            int targetLeft = centeredLeft - totalNutritionHistoryLeftOffset;

            if (targetLeft < leftLimit)
                targetLeft = leftLimit;

            if (targetLeft + targetWidth > rightLimit)
                targetLeft = rightLimit - targetWidth;

            // apply label position and width
            labelShoppingListHistoryTotalNutrition.Left = targetLeft;
            labelShoppingListHistoryTotalNutrition.Width = targetWidth;
        }

        // hide shopping list history items display
        public void HideFlowLayoutPanelShoppingListHistoryItemsDisplay()
        {
            if (flowLayoutPanelShoppingListHistoryItemsDisplay == null ||
                flowLayoutPanelShoppingListHistoryItemsDisplay.IsDisposed)
                return;

            flowLayoutPanelShoppingListHistoryItemsDisplay.Visible = false;
        }

        // show shopping list history items display
        public void ShowFlowLayoutPanelShoppingListHistoryItemsDisplay()
        {
            if (flowLayoutPanelShoppingListHistoryItemsDisplay == null ||
                flowLayoutPanelShoppingListHistoryItemsDisplay.IsDisposed)
                return;

            flowLayoutPanelShoppingListHistoryItemsDisplay.Visible = true;
            flowLayoutPanelShoppingListHistoryItemsDisplay.BringToFront();

            RefreshShoppingListHistoryDisplayLayout();
        }

        // form shown event
        private void ShoppingListHistoryView_Shown(object sender, EventArgs e)
        {
            if (!isInitialShoppingListHistoryLayoutCompleted)
                CompleteInitialShoppingListHistoryLayout();

            UpdateShoppingListHistoryItemsLayout(true);
        }

        // form visible changed event
        private void ShoppingListHistoryView_VisibleChanged(object sender, EventArgs e)
        {
            if (!Visible)
                return;

            QueueShoppingListHistoryLayoutRefresh();
        }
    }
}
