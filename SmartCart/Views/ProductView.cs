using FontAwesome.Sharp;
using Newtonsoft.Json;
using SmartCart.Components;
using SmartCart.Helpers;
using SmartCart.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartCart
{
    public partial class ProductView : Form
    {
        public string productsURL = ApiRoutes.Products; // products API endpoint
        public bool isServerAvailable = true; // is ServerAPI available
        public bool isNotFound = false; // are products not found
        public bool isProductsLoaded = false; // are products loaded

        public bool isFirstPollEntry = true; // is first polling entry
        public bool isPollingRunning = true; // is products polling running

        public List<ProductModel> products; // current products list
        public List<ProductModel> prevProducts; // previous products list

        public event EventHandler OnPanelNewControlAdded; // event for new control added to panel
        public event EventHandler OnProductsRebuiltAfterPolling; // event after polling rebuild

        private const int productsPanelLeftMargin = 22; // products panel left margin
        private const int productsPanelRightMargin = 0; // products panel right margin
        private const int productsPanelTopMargin = 2; // products panel top margin
        private const int productsPanelBottomMargin = 31; // products panel bottom margin

        private bool isProductsGridCentering; // is products grid centering running
        private bool isProductsDisplayLayoutRefreshQueued; // is products layout refresh queued

        public string marketsURL = ApiRoutes.Markets; // markets API endpoint
        public List<MarketModel> markets; // markets list

        private readonly string selectedMarketID; // ID of market selected by user
        private readonly int selectedCategoryID; // category of products selected by user

        // cached product widgets data
        private class ProductWidgetsCacheEntry
        {
            public string Fingerprint { get; set; } // products cache fingerprint
            // cached product widgets
            public List<ProductViewModel> Widgets { get; set; } = new List<ProductViewModel>();
        }

        private static readonly Dictionary<string, ProductWidgetsCacheEntry> productWidgetsCache =
            new Dictionary<string, ProductWidgetsCacheEntry>(); // product widgets cache by scope key
        // product widgets cache key for current market and category scope
        private readonly string productWidgetsCacheKey;

        // constructor
        public ProductView(string marketID, int categoryID)
        {
            InitializeComponent();

            // enable double buffering for control to reduce flickering
            ControlDoubleBufferHelper.EnableDoubleBuffering(flowLayoutPanelProductsDisplay);

            selectedMarketID = string.Equals(marketID, "All Markets", StringComparison.OrdinalIgnoreCase)
                ? string.Empty : marketID;
            selectedCategoryID = categoryID;

            productWidgetsCacheKey = $"{selectedMarketID}|{selectedCategoryID}";

            // update products panel position and size
            UpdateProductsDisplayPanelBounds();

            // init lists
            products = new List<ProductModel>();
            prevProducts = new List<ProductModel>();
            markets = new List<MarketModel>();

            // check if ServerAPI is running
            isServerAvailable = ServerApiHelper.IsServerAvailable();

            // get products data from ServerAPI
            if (isServerAvailable)
                _ = GetProductsDataWithPollingFromServerAPI();
        }

        // get products data with polling from ServerAPI
        public async Task GetProductsDataWithPollingFromServerAPI()
        {
            // get markets data from ServerAPI
            await GetMarketsDataFromServerAPI();

            // poll every 3 seconds
            TimeSpan pollInterval = TimeSpan.FromSeconds(3);

            using var httpClient = new HttpClient();

            while (isPollingRunning)
            {
                // get products for current selected market and category
                List<ProductModel> receivedProducts = await GetProductsForCurrentScopeAsync(httpClient);

                if (receivedProducts != null)
                {
                    products = receivedProducts;

                    // check for changes in received products data
                    if (IsReceivedProductsDataWithChanges() || isFirstPollEntry)
                    {
                        AddAllProductWidgets();

                        // center product widgets
                        RefreshProductsGridLayout();

                        // for sending changes in received markets data event to another form
                        OnPanelNewControlAdded?.Invoke(null, null);

                        // notify MainWindow that widgets were rebuilt and sorting should be reapplied
                        OnProductsRebuiltAfterPolling?.Invoke(this, EventArgs.Empty);

                        prevProducts = products;

                        isFirstPollEntry = false;
                    }

                    ChangeAllIconButtonsIconSize();
                }

                // wait before polling again
                await Task.Delay(pollInterval);
            }
        }

        // get products for current selected market and category
        private async Task<List<ProductModel>> GetProductsForCurrentScopeAsync(HttpClient httpClient)
        {
            HttpResponseMessage response;

            // get all products if market is not selected
            if (string.IsNullOrWhiteSpace(selectedMarketID))
                response = await httpClient.GetAsync(
                    ApiRoutes.ProductsByCategory(selectedCategoryID));
            // get products by selected market and category
            else response = await httpClient.GetAsync(
                ApiRoutes.ProductsByMarketAndCategory(selectedMarketID, selectedCategoryID));

            if (response.StatusCode != HttpStatusCode.OK)
            {
                if (response.StatusCode == HttpStatusCode.NotFound)
                    isNotFound = true;

                return null;
            }

            string responseString = await response.Content.ReadAsStringAsync();

            // deserialize products from JSON
            List<ProductModel> receivedProducts = 
                JsonConvert.DeserializeObject<List<ProductModel>>(responseString) 
                ?? new List<ProductModel>();
            
            return receivedProducts;
        }

        // get markets data from ServerAPI
        private async Task GetMarketsDataFromServerAPI()
        {
            using var httpClient = new HttpClient();
            using var response = await httpClient.GetAsync(marketsURL);

            if (response.StatusCode != HttpStatusCode.OK)
                return;

            string responseString = await response.Content.ReadAsStringAsync();

            markets = JsonConvert.DeserializeObject<List<MarketModel>>(responseString)
                ?? new List<MarketModel>();
        }

        // check for changes in received products data compared to previous
        public bool IsReceivedProductsDataWithChanges()
        {
            // if number of products was changed
            if (products.Count != prevProducts.Count)
                return true;

            // if content of products was changed
            for (int i = 0; i < products.Count; i++)
                if (products[i].ID != prevProducts[i].ID ||
                    products[i].MarketID != prevProducts[i].MarketID ||
                    products[i].Image != prevProducts[i].Image ||
                    products[i].Name != prevProducts[i].Name ||
                    products[i].OldPrice != prevProducts[i].OldPrice ||
                    products[i].GetActualPrice() != prevProducts[i].GetActualPrice() ||
                    products[i].DiscountPercent != prevProducts[i].DiscountPercent ||
                    products[i].DiscountEndDate != prevProducts[i].DiscountEndDate ||
                    products[i].IsDiscountActive() != prevProducts[i].IsDiscountActive() ||
                    products[i].Category != prevProducts[i].Category ||
                    products[i].PackageSize != prevProducts[i].PackageSize ||
                    products[i].Unit != prevProducts[i].Unit ||
                    products[i].CaloriesPer100g != prevProducts[i].CaloriesPer100g ||
                    products[i].ProteinsPer100g != prevProducts[i].ProteinsPer100g ||
                    products[i].FatsPer100g != prevProducts[i].FatsPer100g ||
                    products[i].CarbohydratesPer100g != prevProducts[i].CarbohydratesPer100g)
                    return true;

            return false;
        }

        // stop polling on form closed
        private void ProductView_FormClosed(object sender, FormClosedEventArgs e) => 
            isPollingRunning = false;

        // add all products to flowLayoutPanelDisplay
        public void AddAllProductWidgets()
        {
            // get current products fingerprint for cache validation
            string productsFingerprint = GetProductsFingerprint();

            // restore cached product widgets if products data was not changed
            if (TryRestoreProductWidgetsFromCache(productsFingerprint))
            {
                isProductsLoaded = true;
                return;
            }

            // rebuild product widgets cache if cached widgets are missing or outdated
            RebuildProductWidgetsCache(productsFingerprint);

            isProductsLoaded = true;
        }

        // get current products fingerprint for cache validation
        private string GetProductsFingerprint()
        {
            if (products == null || products.Count == 0)
                return string.Empty;

            // create fingerprint from all product fields that affect widget display
            return string.Join("|", products.Select(product =>
                $"{product.ID};" +
                $"{product.MarketID};" +
                $"{product.Image};" +
                $"{product.Name};" +
                $"{product.Price};" +
                $"{product.GetActualPrice()};" +
                $"{product.OldPrice};" +
                $"{product.DiscountPercent};" +
                $"{product.DiscountEndDate};" +
                $"{product.IsDiscountActive()};" +
                $"{product.Category};" +
                $"{product.PackageSize};" +
                $"{product.Unit};" +
                $"{product.CaloriesPer100g};" +
                $"{product.ProteinsPer100g};" +
                $"{product.FatsPer100g};" +
                $"{product.CarbohydratesPer100g}"
            ));
        }

        // restore product widgets from cache if data was not changed
        private bool TryRestoreProductWidgetsFromCache(string productsFingerprint)
        {
            // stop if cache entry does not exist
            if (!productWidgetsCache.TryGetValue(productWidgetsCacheKey, 
                out ProductWidgetsCacheEntry cacheEntry))
                return false;

            // stop if cached products data is outdated
            if (cacheEntry.Fingerprint != productsFingerprint)
                return false;

            // stop if cached widgets list is missing or empty
            if (cacheEntry.Widgets == null || cacheEntry.Widgets.Count == 0)
                return false;

            // stop if any cached widget is missing or disposed
            if (cacheEntry.Widgets.Any(widget => widget == null || widget.IsDisposed))
                return false;

            flowLayoutPanelProductsDisplay.SuspendLayout();
            flowLayoutPanelProductsDisplay.Visible = false;

            try
            {
                flowLayoutPanelProductsDisplay.Controls.Clear();

                // add cached product widgets back to display panel
                foreach (ProductViewModel productWidget in cacheEntry.Widgets)
                    flowLayoutPanelProductsDisplay.Controls.Add(productWidget);
            }
            finally
            {
                flowLayoutPanelProductsDisplay.Visible = true;
                flowLayoutPanelProductsDisplay.ResumeLayout(true);

                RefreshProductsDisplayLayout();
            }

            return true;
        }

        // rebuild product widgets and save them to cache
        private void RebuildProductWidgetsCache(string productsFingerprint)
        {
            // dispose old cache entry for current products scope
            DisposeProductWidgetsCacheEntry(productWidgetsCacheKey);

            List<ProductViewModel> productWidgets = new List<ProductViewModel>();

            flowLayoutPanelProductsDisplay.SuspendLayout();
            flowLayoutPanelProductsDisplay.Visible = false;

            try
            {
                ClearProductWidgets(true);

                // create widget for each product
                foreach (ProductModel product in products)
                {
                    ProductViewModel productWidget = CreateProductWidget(product);

                    productWidgets.Add(productWidget);
                    flowLayoutPanelProductsDisplay.Controls.Add(productWidget);
                }
            }
            finally
            {
                flowLayoutPanelProductsDisplay.Visible = true;
                flowLayoutPanelProductsDisplay.ResumeLayout(true);

                RefreshProductsDisplayLayout();
            }

            // save new product widgets cache entry
            productWidgetsCache[productWidgetsCacheKey] = new ProductWidgetsCacheEntry
            {
                Fingerprint = productsFingerprint,
                Widgets = productWidgets
            };
        }

        // clear product widgets from display panel
        private void ClearProductWidgets(bool disposeControls)
        {
            List<Control> controls = flowLayoutPanelProductsDisplay.Controls.Cast<Control>().ToList();

            flowLayoutPanelProductsDisplay.Controls.Clear();

            if (!disposeControls)
                return;

            foreach (Control control in controls)
                control.Dispose();
        }

        // create product widget
        private ProductViewModel CreateProductWidget(ProductModel product)
        {
            // find product market
            MarketModel market = markets
                .FirstOrDefault(marketItem => marketItem.ID == product.MarketID);

            ProductViewModel productWidget = new ProductViewModel()
            {
                ProductID = product.ID,
                MarketID = product.MarketID,

                MarketName = market?.Name ?? product.MarketID,
                MarketImage = market != null ? ImageHelper.LoadMarketImage() : null,

                ProductImage = ImageHelper.LoadProductImage(),
                Title = product.Name,

                Price = product.GetActualPrice(),
                OldPrice = product.Price,

                DiscountPercent = product.DiscountPercent,
                DiscountEndDate = product.DiscountEndDate,
                IsDiscountActive = product.IsDiscountActive(),

                Category = product.Category,

                PackageSize = product.PackageSize,
                Unit = product.Unit,

                CaloriesPer100g = product.CaloriesPer100g,
                ProteinsPer100g = product.ProteinsPer100g,
                FatsPer100g = product.FatsPer100g,
                CarbohydratesPer100g = product.CarbohydratesPer100g
            };

            // load server product image if product image is stored on server
            LoadServerProductImageIfNeeded(productWidget, product);

            // load server market image if market image is stored on server
            LoadServerMarketImageIfNeeded(productWidget, market);

            return productWidget;
        }

        // load server product image if product image is stored on server
        private async void LoadServerProductImageIfNeeded(ProductViewModel productWidget,
            ProductModel product)
        {
            if (productWidget == null || product == null)
                return;

            if (!ServerImageHelper.IsServerImagePath(product.Image))
                return;

            try
            {
                // load product image from server
                Image serverImage = await ServerImageHelper.LoadServerImageAsync(product.Image);

                if (serverImage == null)
                    return;

                // dispose loaded image if product widget was already disposed
                if (productWidget.IsDisposed)
                {
                    serverImage.Dispose();
                    return;
                }

                Image oldImage = productWidget.ProductImage;

                // set loaded server image to product widget
                productWidget.ProductImage = serverImage;

                oldImage?.Dispose();
            }
            catch { }
        }

        // load server market image if market image is stored on server
        private async void LoadServerMarketImageIfNeeded(ProductViewModel productWidget,
            MarketModel market)
        {
            if (productWidget == null || market == null)
                return;

            if (!ServerImageHelper.IsServerImagePath(market.Image))
                return;

            try
            {
                // load market image from server
                Image serverImage = await ServerImageHelper.LoadServerImageAsync(market.Image);

                if (serverImage == null)
                    return;

                // dispose loaded image if market widget was already disposed
                if (productWidget.IsDisposed)
                {
                    serverImage.Dispose();
                    return;
                }

                Image oldImage = productWidget.MarketImage;

                // set loaded server image to product market icon
                productWidget.MarketImage = serverImage;

                oldImage?.Dispose();
            }
            catch { }
        }

        // dispose product widgets cache entry
        private void DisposeProductWidgetsCacheEntry(string cacheKey)
        {
            // stop if cache entry does not exist
            if (!productWidgetsCache.TryGetValue(cacheKey, out ProductWidgetsCacheEntry cacheEntry))
                return;

            // dispose cached widgets if they exist
            if (cacheEntry.Widgets != null)
                foreach (ProductViewModel widget in cacheEntry.Widgets)
                {
                    if (widget == null || widget.IsDisposed)
                        continue;

                    widget.Parent?.Controls.Remove(widget);

                    widget.Dispose();
                }

            // remove cache entry
            productWidgetsCache.Remove(cacheKey);
        }

        // detach cached product widgets before ProductView is disposed
        private void ProductView_FormClosing(object sender, FormClosingEventArgs e) => 
            DetachCachedProductWidgetsFromThisView();

        // detach cached widgets from this ProductView before form disposing
        private void DetachCachedProductWidgetsFromThisView()
        {
            // stop if products display panel is missing or disposed
            if (flowLayoutPanelProductsDisplay == null || flowLayoutPanelProductsDisplay.IsDisposed)
                return;

            // stop if cache entry does not exist
            if (!productWidgetsCache.TryGetValue(productWidgetsCacheKey, 
                out ProductWidgetsCacheEntry cacheEntry))
                return;

            // stop if cached widgets list is missing or empty
            if (cacheEntry.Widgets == null || cacheEntry.Widgets.Count == 0)
                return;

            flowLayoutPanelProductsDisplay.Visible = false;
            flowLayoutPanelProductsDisplay.SuspendLayout();

            try
            {
                // remove controls from parent but not dispose them (keep cached controls for reuse)
                flowLayoutPanelProductsDisplay.Controls.Clear();
            }
            finally { flowLayoutPanelProductsDisplay.ResumeLayout(false); }
        }

        // get cached product widgets for current product view scope
        public List<ProductViewModel> GetCachedProductWidgetsForCurrentScope()
        {
            if (productWidgetsCache.TryGetValue(productWidgetsCacheKey,
                out ProductWidgetsCacheEntry cacheEntry) && cacheEntry.Widgets != null)
                return cacheEntry.Widgets
                    .Where(widget => widget != null && !widget.IsDisposed).ToList();

            return flowLayoutPanelProductsDisplay.Controls.OfType<ProductViewModel>()
                .Where(widget => widget != null && !widget.IsDisposed).ToList();
        }

        // display only selected product widgets without disposing cached controls
        public void DisplayProductWidgets(IEnumerable<ProductViewModel> productWidgets)
        {
            if (flowLayoutPanelProductsDisplay == null ||
                flowLayoutPanelProductsDisplay.IsDisposed)
                return;

            List<ProductViewModel> widgetsToDisplay = productWidgets
                .Where(widget => widget != null && !widget.IsDisposed).ToList();

            flowLayoutPanelProductsDisplay.SuspendLayout();

            try
            {
                // remove controls from panel, but not dispose them
                flowLayoutPanelProductsDisplay.Controls.Clear();

                foreach (ProductViewModel productWidget in widgetsToDisplay)
                {
                    productWidget.Visible = true;

                    if (productWidget.Parent != null &&
                        productWidget.Parent != flowLayoutPanelProductsDisplay)
                        productWidget.Parent.Controls.Remove(productWidget);

                    flowLayoutPanelProductsDisplay.Controls.Add(productWidget);
                }
            }
            finally
            {
                flowLayoutPanelProductsDisplay.ResumeLayout(true);
                flowLayoutPanelProductsDisplay.Invalidate(true);
            }

            RefreshProductsGridLayout();
        }

        // prepare visible product widgets before hiding loading overlay
        public void PrepareVisibleProductWidgetsForDisplay()
        {
            if (flowLayoutPanelProductsDisplay == null ||
                flowLayoutPanelProductsDisplay.IsDisposed)
                return;

            RefreshProductsGridLayout();

            flowLayoutPanelProductsDisplay.PerformLayout();

            foreach (Control control in flowLayoutPanelProductsDisplay.Controls)
            {
                if (!control.Visible)
                    continue;

                control.CreateControl();
                control.PerformLayout();
                control.Invalidate(true);
            }

            flowLayoutPanelProductsDisplay.Invalidate(true);
        }

        // check if visible product widgets are ready for display
        public bool AreVisibleProductWidgetsReadyForDisplay()
        {
            if (flowLayoutPanelProductsDisplay == null || 
                flowLayoutPanelProductsDisplay.IsDisposed ||
                !flowLayoutPanelProductsDisplay.Visible || 
                !flowLayoutPanelProductsDisplay.IsHandleCreated)
                return false;

            // get visible product widgets
            List<ProductViewModel> visibleWidgets = flowLayoutPanelProductsDisplay.Controls
                .OfType<ProductViewModel>()
                .Where(widget => widget.Visible && !widget.IsDisposed).ToList();

            if (visibleWidgets.Count == 0)
                return false;

            // check if visible product widgets are ready for display
            foreach (ProductViewModel widget in visibleWidgets)
            {
                if (!widget.IsHandleCreated)
                    return false;

                if (widget.Parent != flowLayoutPanelProductsDisplay)
                    return false;

                if (widget.Width <= 0 || widget.Height <= 0)
                    return false;

                if (widget.Left < 0 || widget.Top < 0)
                    return false;
            }

            return true;
        }

        // get visible product widgets layout fingerprint
        public string GetVisibleProductWidgetsLayoutFingerprint()
        {
            if (flowLayoutPanelProductsDisplay == null || flowLayoutPanelProductsDisplay.IsDisposed)
                return string.Empty;

            return string.Join("|", flowLayoutPanelProductsDisplay.Controls
                .OfType<ProductViewModel>()
                .Where(widget => widget.Visible && !widget.IsDisposed)
                .Select(widget =>
                    $"{widget.ProductID}:{widget.Left},{widget.Top},{widget.Width},{widget.Height}"));
        }

        // run action after products panel first paint only when panel is ready
        public void RunAfterProductsPanelFirstPaint(Action action)
        {
            if (action == null)
                return;

            if (!CanRunProductsPanelInvoke())
                return;

            try
            {
                flowLayoutPanelProductsDisplay.BeginInvoke(new MethodInvoker(() =>
                {
                    if (!CanRunProductsPanelInvoke())
                        return;

                    action();
                }));
            }
            catch (InvalidOperationException)
            {
                // product view was switched/closed before BeginInvoke could be executed
            }
        }

        // check if products panel can safely receive BeginInvoke
        private bool CanRunProductsPanelInvoke()
        {
            if (IsDisposed || Disposing)
                return false;

            if (!IsHandleCreated)
                return false;

            if (flowLayoutPanelProductsDisplay == null)
                return false;

            if (flowLayoutPanelProductsDisplay.IsDisposed ||
                flowLayoutPanelProductsDisplay.Disposing)
                return false;

            if (!flowLayoutPanelProductsDisplay.IsHandleCreated)
                return false;

            if (!Visible)
                return false;

            return true;
        }

        // center product widgets after FlowLayoutPanel recalculates layout
        private void FlowLayoutPanelProductsDisplay_Layout(object sender, LayoutEventArgs e)
        {
            if (!CanRefreshProductsDisplayLayout())
                return;

            if (isProductsGridCentering)
                return;

            try
            {
                isProductsGridCentering = true;

                FlowLayoutPanelHelper.CenterWidgetsGrid(flowLayoutPanelProductsDisplay);
            }
            finally { isProductsGridCentering = false; }
        }

        // update products panel after form is shown
        private void ProductView_Shown(object sender, EventArgs e)
        {
            RefreshProductsGridLayout();
        }

        // update products panel size with outer margins
        private void ProductView_Resize(object sender, EventArgs e)
        {
            QueueProductsDisplayLayoutRefresh();
        }

        // queue products display layout refresh after resize/minimize/restore
        private void QueueProductsDisplayLayoutRefresh()
        {
            if (!CanRefreshProductsDisplayLayout())
                return;

            if (isProductsDisplayLayoutRefreshQueued)
                return;

            isProductsDisplayLayoutRefreshQueued = true;

            BeginInvoke(new Action(() =>
            {
                isProductsDisplayLayoutRefreshQueued = false;

                if (!CanRefreshProductsDisplayLayout())
                    return;

                RefreshProductsDisplayLayout();
            }));
        }

        // update products panel position and size
        private void UpdateProductsDisplayPanelBounds()
        {
            int targetWidth = ClientSize.Width - productsPanelLeftMargin - productsPanelRightMargin;
            int targetHeight = ClientSize.Height - productsPanelTopMargin - productsPanelBottomMargin;

            if (targetWidth <= 100 || targetHeight <= 100)
                return;

            // set products display panel position
            flowLayoutPanelProductsDisplay.Location = new Point(productsPanelLeftMargin, 
                productsPanelTopMargin);

            // set products display panel size according to form size and margins
            flowLayoutPanelProductsDisplay.Size = new Size(targetWidth, targetHeight );
        }

        // refresh products grid adaptive layout
        public void RefreshProductsGridLayout()
        {
            RefreshProductsDisplayLayout();
        }

        // refresh products panel bounds and center widgets after form is shown
        public void RefreshProductsDisplayLayout()
        {
            if (!CanRefreshProductsDisplayLayout())
                return;

            UpdateProductsDisplayPanelBounds();

            flowLayoutPanelProductsDisplay.PerformLayout();

            FlowLayoutPanelHelper.CenterWidgetsGridAfterLayout(flowLayoutPanelProductsDisplay);
        }

        // refresh products layout when handle is created
        private void ProductView_HandleCreated(object sender, EventArgs e)
        {
            HandleCreated -= ProductView_HandleCreated;

            RefreshProductsDisplayLayout();
        }

        // check if products display can be safely recalculated
        private bool CanRefreshProductsDisplayLayout()
        {
            if (IsDisposed || !IsHandleCreated)
                return false;

            if (WindowState == FormWindowState.Minimized)
                return false;

            int targetWidth = ClientSize.Width - productsPanelLeftMargin - productsPanelRightMargin;
            int targetHeight = ClientSize.Height - productsPanelTopMargin - productsPanelBottomMargin;

            return targetWidth > 100 && targetHeight > 100;
        }

        // change icon size of FontAwesome.Sharp.IconButton to fix scaling issue
        public void ChangeAllIconButtonsIconSize()
        {
            List<IconButton> iconButtons = ControlHelper.FindControlsOfType<IconButton>(Controls);

            IconButtonHelper.ApplyAllIconsSize(iconButtons, DeviceDpi, 24);
        }
    }
}
