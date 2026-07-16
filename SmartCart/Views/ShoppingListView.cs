using FontAwesome.Sharp;
using Newtonsoft.Json;
using SmartCart.Helpers;
using SmartCart.Models;
using SmartCart.ViewModels;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Forms;

namespace SmartCart
{
    public partial class ShoppingListView : Form
    {
        public List<UserModel> users; // all users
        public UserModel currentUser; // current logged in user

        public List<ProductModel> products; // all products

        public string productsURL = ApiRoutes.Products; // products API endpoint
        public bool isServerAvailable = true; // is ServerAPI available
        public bool isProductsNotFound = false; // are products not found
        public bool isProductsLoaded = false; // are products loaded

        public List<MarketModel> markets; // all markets

        public string marketsURL = ApiRoutes.Markets; // markets API endpoint
        public bool isMarketsNotFound = false; // are markets not found
        public bool isMarketsLoaded = false; // are markets loaded

        public bool isShoppingListItemsLoaded = false; // are shopping list items loaded
        private bool isShoppingListLayoutUpdating; // is shopping list layout updating
        private bool isInitialShoppingListLayoutCompleted; // is initial shopping list layout completed
        public bool isInitialShoppingListDisplayReady = false; // is first shopping list display ready
        private int lastShoppingListItemWidth = -1; // last applied shopping list item width

        public decimal shoppingListTotalPrice = 0; // total shopping list price
        public event EventHandler OnShoppingListEmpty; // event for empty shopping list
        public event EventHandler OnShoppingListRebuiltAfterPolling; // event after polling rebuild
        public event EventHandler OnShoppingListItemQuantityChanged; // event after item quantity changed
        public event EventHandler OnExportShoppingListClick; // event for export shopping list click

        private Timer shoppingListPollingTimer; // timer for shopping list polling
        private bool isShoppingListPollingRunning; // is polling already running
        private bool isSavingShoppingListChanges; // is shopping list saving now
        private string previousShoppingListFingerprint = string.Empty; // previous shopping list state
        private const int shoppingListPollingInterval = 3000; // polling interval in ms

        private const int totalNutritionLeftOffset = 16; // total nutrition label left offset
        // minimum gap between total nutrition and total price
        private const int totalNutritionGapFromTotalPrice = 20;
        // gap between total nutrition and export button
        private const int totalNutritionGapFromExportButton = 18; 
        private const int totalNutritionMinWidth = 80; // total nutrition label minimum width

        // constructor
        public ShoppingListView(UserModel user)
        {
            InitializeComponent();

            // enable double buffering for control to reduce flickering
            ControlDoubleBufferHelper.EnableDoubleBuffering(flowLayoutPanelShoppingListItemsDisplay);

            // configure shopping list polling timer
            ConfigureShoppingListPollingTimer();

            // save given user
            currentUser = user;

            // init lists
            users = new List<UserModel>();
            products = new List<ProductModel>();
            markets = new List<MarketModel>();

            // check if ServerAPI is running
            isServerAvailable = ServerApiHelper.IsServerAvailable();

            // get products data from ServerAPI
            if (isServerAvailable)
                _ = GetProductsDataFromServerAPI();
        }

        // get products data from ServerAPI
        public async Task GetProductsDataFromServerAPI()
        {
            using var httpClient = new HttpClient();
            using var response = await httpClient.GetAsync(productsURL);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                var responseString = await response.Content.ReadAsStringAsync();

                products = JsonConvert.DeserializeObject<List<ProductModel>>(responseString)
                    ?? new List<ProductModel>();

                // get markets data from ServerAPI before creating shopping list widgets
                await GetMarketsDataFromServerAPI();

                AddAllShoppingListItemsWidgets();
                ChangeAllIconButtonsIconSize();
                CalculateShoppingListTotalPriceAndNutrition();
                UpdateShoppingListPollingFingerprint();

                isProductsLoaded = true;

                CompleteInitialShoppingListLayout();
                StartShoppingListPolling();
            }
            else if (response.StatusCode == HttpStatusCode.NotFound)
                isProductsNotFound = true;
        }

        // get markets data from ServerAPI
        public async Task GetMarketsDataFromServerAPI()
        {
            using var httpClient = new HttpClient();
            using var response = await httpClient.GetAsync(marketsURL);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                var responseString = await response.Content.ReadAsStringAsync();

                markets = JsonConvert.DeserializeObject<List<MarketModel>>(responseString) 
                    ?? new List<MarketModel>();

                isMarketsLoaded = true;
            }
            else if (response.StatusCode == HttpStatusCode.NotFound)
                isMarketsNotFound = true;
        }

        // poll shopping list changes from ServerAPI
        private async Task PollShoppingListChangesFromServerAPI()
        {
            using var httpClient = new HttpClient();

            Task<List<ProductModel>> productsTask = GetProductsForPollingAsync(httpClient);
            Task<List<MarketModel>> marketsTask = GetMarketsForPollingAsync(httpClient);
            Task<UserModel> userTask = GetCurrentUserForPollingAsync(httpClient);

            // run tasks simultaneously
            await Task.WhenAll(productsTask, marketsTask, userTask);

            List<ProductModel> serverProducts = await productsTask;
            List<MarketModel> serverMarkets = await marketsTask;
            UserModel serverCurrentUser = await userTask;

            if (serverProducts == null || serverMarkets == null || serverCurrentUser == null)
                return;

            string currentFingerprint = CreateShoppingListFingerprint(
                serverCurrentUser, serverProducts, serverMarkets);

            if (currentFingerprint == previousShoppingListFingerprint)
                return;

            products = serverProducts;
            markets = serverMarkets;

            // keep same currentUser object reference, but update shopping list data
            currentUser.ShoppingListItems = serverCurrentUser.ShoppingListItems
                ?? new List<ShoppingListItemModel>();

            previousShoppingListFingerprint = currentFingerprint;

            RebuildShoppingListAfterPolling();
        }

        // get products for shopping list polling
        private async Task<List<ProductModel>> GetProductsForPollingAsync(HttpClient httpClient)
        {
            using var response = await httpClient.GetAsync(productsURL);
            if (response.StatusCode != HttpStatusCode.OK)
                return null;

            string responseString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<ProductModel>>(responseString)
                ?? new List<ProductModel>();
        }

        // get markets for shopping list polling
        private async Task<List<MarketModel>> GetMarketsForPollingAsync(HttpClient httpClient)
        {
            using var response = await httpClient.GetAsync(marketsURL);
            if (response.StatusCode != HttpStatusCode.OK)
                return new List<MarketModel>();

            string responseString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<MarketModel>>(responseString)
                ?? new List<MarketModel>();
        }

        // get current user for shopping list polling
        private async Task<UserModel> GetCurrentUserForPollingAsync(HttpClient httpClient)
        {
            if (currentUser == null || string.IsNullOrWhiteSpace(currentUser.ID))
                return null;

            using var response = await httpClient.GetAsync(ApiRoutes.UserById(currentUser.ID));

            if (response.StatusCode != HttpStatusCode.OK)
                return null;

            string responseString = await response.Content.ReadAsStringAsync();

            UserModel serverCurrentUser =
                JsonConvert.DeserializeObject<UserModel>(responseString);

            serverCurrentUser?.Normalize();

            return serverCurrentUser;
        }

        // configure shopping list polling timer
        private void ConfigureShoppingListPollingTimer()
        {
            shoppingListPollingTimer = new Timer { Interval = shoppingListPollingInterval };
            shoppingListPollingTimer.Tick += ShoppingListPollingTimer_Tick;
        }

        // shopping list polling timer tick
        private async void ShoppingListPollingTimer_Tick(object sender, EventArgs e)
        {
            if (isShoppingListPollingRunning)
                return;

            if (isSavingShoppingListChanges)
                return;

            if (!isShoppingListItemsLoaded)
                return;

            if (IsDisposed || !IsHandleCreated)
                return;

            try
            {
                isShoppingListPollingRunning = true;

                await PollShoppingListChangesFromServerAPI();
            }
            finally { isShoppingListPollingRunning = false; }
        }

        // update current shopping list polling fingerprint
        private void UpdateShoppingListPollingFingerprint() => 
            previousShoppingListFingerprint = CreateShoppingListFingerprint(currentUser, products, markets);

        // create shopping list state fingerprint
        private string CreateShoppingListFingerprint(UserModel user, 
            List<ProductModel> sourceProducts, List<MarketModel> sourceMarkets)
        {
            List<ShoppingListItemModel> shoppingListItems = user?.ShoppingListItems
                ?? new List<ShoppingListItemModel>();

            var fingerprintItems = shoppingListItems.OrderBy(item => item.ProductID)
                .Select(item =>
                {
                    ProductModel product = sourceProducts?
                        .FirstOrDefault(productItem => productItem.ID == item.ProductID);

                    MarketModel market = sourceMarkets?
                        .FirstOrDefault(marketItem => marketItem.ID == product?.MarketID);

                    return new
                    {
                        item.ProductID,
                        item.Quantity,

                        ProductName = product?.Name,
                        ProductPrice = product?.Price,
                        ProductActualPrice = product?.GetActualPrice(),

                        product?.Image,
                        product?.DiscountPercent,
                        product?.DiscountStartDate,
                        product?.DiscountEndDate,
                        product?.HasDiscount,
                        product?.PackageSize,
                        product?.Unit,
                        product?.CaloriesPer100g,
                        product?.ProteinsPer100g,
                        product?.FatsPer100g,
                        product?.CarbohydratesPer100g,

                        MarketName = market?.Name,
                        MarketImage = market.Image
                    };
                }).ToList();

            return JsonConvert.SerializeObject(fingerprintItems);
        }

        // start shopping list polling
        private void StartShoppingListPolling()
        {
            if (shoppingListPollingTimer == null)
                return;

            shoppingListPollingTimer.Stop();
            shoppingListPollingTimer.Start();
        }

        // stop shopping list polling
        private void StopShoppingListPolling()
        {
            if (shoppingListPollingTimer == null)
                return;

            shoppingListPollingTimer.Stop();
        }

        // rebuild shopping list after polling changes
        private void RebuildShoppingListAfterPolling()
        {
            FlowLayoutPanel panel = flowLayoutPanelShoppingListItemsDisplay;

            panel.SuspendLayout();
            panel.Visible = false;

            try
            {
                // dispose old widgets and their child controls and images
                foreach (Control control in panel.Controls.Cast<Control>().ToArray())
                    control.Dispose();

                panel.Controls.Clear();

                foreach (ShoppingListItemModel item in
                         currentUser.ShoppingListItems ?? Enumerable.Empty<ShoppingListItemModel>())
                    AddShoppingListItemWidget(item);
            }
            finally
            {
                panel.ResumeLayout(false);
                panel.Visible = true;
            }

            ChangeAllIconButtonsIconSize();
            CalculateShoppingListTotalPriceAndNutrition();

            // search, sorting and final layout performed by one handler
            OnShoppingListRebuiltAfterPolling?.Invoke(this, EventArgs.Empty);

            if (currentUser.ShoppingListItems == null || currentUser.ShoppingListItems.Count == 0)
                OnShoppingListEmpty?.Invoke(this, EventArgs.Empty);
        }

        // save current user data to ServerAPI and update local users list
        private async Task<bool> SaveCurrentUserToServerAPI()
        {
            if (currentUser == null || string.IsNullOrWhiteSpace(currentUser.ID))
                return false;

            try
            {
                isSavingShoppingListChanges = true;

                // send updated current user data to ServerAPI
                using var httpClient = new HttpClient();
                using var response = await httpClient.PutAsJsonAsync(
                    ApiRoutes.UserById(currentUser.ID), currentUser);

                if (response.StatusCode != HttpStatusCode.OK)
                    return false;

                // read updated user from response
                string responseString = await response.Content.ReadAsStringAsync();

                UserModel updatedUser =
                    JsonConvert.DeserializeObject<UserModel>(responseString);

                if (updatedUser == null)
                    return false;

                updatedUser.Normalize();

                // keep same currentUser object reference, but update data from server
                SyncCurrentUserFromServer(updatedUser);

                // update local users list
                UpsertUserInLocalUsersList(updatedUser);

                UpdateShoppingListPollingFingerprint();

                return true;
            }
            finally { isSavingShoppingListChanges = false; }
        }

        // update current user data from server response without replacing object reference
        private void SyncCurrentUserFromServer(UserModel updatedUser)
        {
            if (currentUser == null || updatedUser == null)
                return;

            currentUser.ID = updatedUser.ID;
            currentUser.Role = updatedUser.Role;

            currentUser.FirstName = updatedUser.FirstName;
            currentUser.LastName = updatedUser.LastName;

            currentUser.Email = updatedUser.Email;
            currentUser.Password = updatedUser.Password;

            currentUser.Birthdate = updatedUser.Birthdate;
            currentUser.Address = updatedUser.Address;

            currentUser.Phone = updatedUser.Phone;
            currentUser.ProfilePicture = updatedUser.ProfilePicture;

            currentUser.ShoppingListItems = updatedUser.ShoppingListItems
                ?? new List<ShoppingListItemModel>();

            currentUser.ShoppingListHistoryItems = updatedUser.ShoppingListHistoryItems
                ?? new List<ShoppingListHistoryItemModel>();

            currentUser.FavoriteProductIDs = updatedUser.FavoriteProductIDs ?? new List<string>();
            currentUser.FavoriteMarketIDs = updatedUser.FavoriteMarketIDs ?? new List<string>();
            currentUser.ManagedMarketIDs = updatedUser.ManagedMarketIDs ?? new List<string>();

            currentUser.IsBlocked = updatedUser.IsBlocked;
            currentUser.IsEmailConfirmed = updatedUser.IsEmailConfirmed;

            currentUser.CreatedAt = updatedUser.CreatedAt;
            currentUser.UpdatedAt = updatedUser.UpdatedAt;
            currentUser.LastLoginAt = updatedUser.LastLoginAt;

            currentUser.IsDeleted = updatedUser.IsDeleted;

            currentUser.Normalize();
        }

        // add or replace user in local users list
        private void UpsertUserInLocalUsersList(UserModel updatedUser)
        {
            if (updatedUser == null)
                return;

            users ??= new List<UserModel>();

            int existingUserIndex = users.FindIndex(user => user.ID == updatedUser.ID);

            if (existingUserIndex >= 0)
                users[existingUserIndex] = updatedUser;
            else users.Add(updatedUser);
        }

        // stop shopping list polling after closing form
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            StopShoppingListPolling();

            if (shoppingListPollingTimer != null)
            {
                shoppingListPollingTimer.Tick -= ShoppingListPollingTimer_Tick;
                shoppingListPollingTimer.Dispose();
                shoppingListPollingTimer = null;
            }

            base.OnFormClosed(e);
        }

        // add all shopping list items to flowLayoutPanelDisplay
        public void AddAllShoppingListItemsWidgets()
        {
            flowLayoutPanelShoppingListItemsDisplay.SuspendLayout();

            flowLayoutPanelShoppingListItemsDisplay.Controls.Clear();

            if (currentUser.ShoppingListItems != null)
                foreach (ShoppingListItemModel shoppingListItem in currentUser.ShoppingListItems)
                    AddShoppingListItemWidget(shoppingListItem);

            flowLayoutPanelShoppingListItemsDisplay.ResumeLayout(false);

            isShoppingListItemsLoaded = true;
        }

        // add shopping list item to flowLayoutPanelDisplay
        public void AddShoppingListItemWidget(ShoppingListItemModel shoppingListItem)
        {
            // find product by id
            ProductModel currentProduct = products
                .FirstOrDefault(product => product.ID == shoppingListItem.ProductID);

            if (currentProduct == null)
                return;

            // find market by product market id
            MarketModel market = markets?
                .FirstOrDefault(marketItem => marketItem.ID == currentProduct.MarketID);

            // get market name by product market id
            string marketName = market != null ? market.Name : currentProduct.MarketID;

            ShoppingListItemViewModel shoppingListItemWidget = new ShoppingListItemViewModel()
            {
                ProductID = currentProduct.ID,
                ProductImage = ImageHelper.LoadProductImage(),
                MarketImage = market != null ? ImageHelper.LoadMarketImage() : null,
                Title = currentProduct.Name,

                Price = currentProduct.GetActualPrice(),
                OldPrice = currentProduct.Price,

                DiscountPercent = currentProduct.DiscountPercent,
                DiscountEndDate = currentProduct.DiscountEndDate,
                IsDiscountActive = currentProduct.IsDiscountActive(),

                Quantity = shoppingListItem.Quantity,

                MarketName = marketName,
                Category = currentProduct.Category,

                PackageSize = currentProduct.PackageSize,
                Unit = currentProduct.Unit,

                CaloriesPer100g = currentProduct.CaloriesPer100g,
                ProteinsPer100g = currentProduct.ProteinsPer100g,
                FatsPer100g = currentProduct.FatsPer100g,
                CarbohydratesPer100g = currentProduct.CarbohydratesPer100g
            };

            shoppingListItemWidget.TotalPrice = shoppingListItemWidget.Price * shoppingListItemWidget.Quantity;

            // load server product image if product image is stored on server
            LoadServerShoppingListProductImageIfNeeded(shoppingListItemWidget, currentProduct);
            // load server market image if market image is stored on server
            LoadServerShoppingListMarketImageIfNeeded(shoppingListItemWidget, market);

            // save changed product quantity in current user shopping list
            shoppingListItemWidget.OnProductQuantityChange += async (s, e) =>
            {
                // create shopping list if current user does not have it yet
                currentUser.ShoppingListItems ??= new List<ShoppingListItemModel>();

                // find changed shopping list item by product ID
                ShoppingListItemModel currentShoppingListItem = currentUser.ShoppingListItems
                    .FirstOrDefault(item => item.ProductID == shoppingListItemWidget.ProductID);

                currentShoppingListItem?.ChangeQuantity(shoppingListItemWidget.Quantity);

                CalculateShoppingListTotalPriceAndNutrition();

                // event after shopping list item quantity changed
                OnShoppingListItemQuantityChanged?.Invoke(this, EventArgs.Empty);

                // save updated current user data to ServerAPI
                bool isSaved = await SaveCurrentUserToServerAPI();

                if (!isSaved)
                    MessageBox.Show("Failed to save shopping list changes on server.",
                        "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };

            // remove product from current user shopping list
            shoppingListItemWidget.OnProductRemove += async (s, e) =>
            {
                currentUser.ShoppingListItems ??= new List<ShoppingListItemModel>();

                ShoppingListItemModel currentShoppingListItem = currentUser.ShoppingListItems
                    .FirstOrDefault(item => item.ProductID == shoppingListItemWidget.ProductID);

                // remove product from current user shopping list
                if (currentShoppingListItem != null)
                    currentUser.ShoppingListItems.Remove(currentShoppingListItem);

                // remove product widget from display panel
                flowLayoutPanelShoppingListItemsDisplay.Controls.Remove(shoppingListItemWidget);
                shoppingListItemWidget.Dispose();

                CalculateShoppingListTotalPriceAndNutrition();

                // save updated current user data to ServerAPI
                bool isSaved = await SaveCurrentUserToServerAPI();

                if (!isSaved)
                    MessageBox.Show("Failed to remove product from shopping list on server.",
                        "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // create event on empty shopping list to show a message in MainWindow
                if (currentUser.ShoppingListItems == null || currentUser.ShoppingListItems.Count == 0)
                {
                    OnShoppingListEmpty?.Invoke(this, EventArgs.Empty);
                    return;
                }
            };

            if (lastShoppingListItemWidth > 0)
                shoppingListItemWidget.Width = lastShoppingListItemWidth;

            flowLayoutPanelShoppingListItemsDisplay.Controls.Add(shoppingListItemWidget);
        }

        // load server product image if product image is stored on server
        private async void LoadServerShoppingListProductImageIfNeeded(
            ShoppingListItemViewModel shoppingListItemWidget, ProductModel product)
        {
            if (shoppingListItemWidget == null || product == null)
                return;

            if (!ServerImageHelper.IsServerImagePath(product.Image))
                return;

            try
            {
                // load product image from server
                Image serverImage = await ServerImageHelper.LoadServerImageAsync(product.Image);

                if (serverImage == null)
                    return;

                // dispose loaded image if shopping list item widget was already disposed
                if (shoppingListItemWidget.IsDisposed)
                {
                    serverImage.Dispose();
                    return;
                }

                Image oldImage = shoppingListItemWidget.ProductImage;

                // set loaded server image to shopping list item widget
                shoppingListItemWidget.ProductImage = serverImage;

                oldImage?.Dispose();
            }
            catch { }
        }

        // load server market image if market image is stored on server
        private async void LoadServerShoppingListMarketImageIfNeeded(
            ShoppingListItemViewModel shoppingListItemWidget, MarketModel market)
        {
            if (shoppingListItemWidget == null || market == null)
                return;

            if (!ServerImageHelper.IsServerImagePath(market.Image))
                return;

            try
            {
                // load market image from server
                Image serverImage = await ServerImageHelper.LoadServerImageAsync(market.Image);

                if (serverImage == null)
                    return;

                // dispose loaded image if shopping list item widget was already disposed
                if (shoppingListItemWidget.IsDisposed)
                {
                    serverImage.Dispose();
                    return;
                }

                Image oldImage = shoppingListItemWidget.MarketImage;

                // set loaded server image to shopping list item market icon
                shoppingListItemWidget.MarketImage = serverImage;

                oldImage?.Dispose();
            }
            catch { }
        }

        // calculate shopping list total price  and nutrition
        public void CalculateShoppingListTotalPriceAndNutrition()
        {
            shoppingListTotalPrice = ShoppingListCalculator.CalculateShoppingListTotalPrice(
                currentUser.ShoppingListItems, products);

            labelShoppingListTotalPrice.Text = $"Total cost:   {shoppingListTotalPrice:0.00} ₴";

            UpdateShoppingListTotalNutrition();
            AlignShoppingListTotalNutritionLabel();
        }

        // update total shopping list nutrition label
        private void UpdateShoppingListTotalNutrition()
        {
            if (currentUser?.ShoppingListItems == null || products == null)
            {
                labelShoppingListTotalNutrition.Text = "0 kcal  ·  P 0.0g  ·  F 0.0g  ·  C 0.0g";
                AlignShoppingListTotalNutritionLabel();
                return;
            }

            decimal? totalCalories = 0;
            decimal? totalProteins = 0;
            decimal? totalFats = 0;
            decimal? totalCarbohydrates = 0;

            // get nutrition from all shopping list items
            foreach (ShoppingListItemModel shoppingListItem in currentUser.ShoppingListItems)
            {
                ProductModel product = products
                    .FirstOrDefault(productItem => productItem.ID == shoppingListItem.ProductID);

                if (product == null)
                    continue;

                decimal? packageWeightInGrams = GetPackageWeightInGrams(product);

                if (!packageWeightInGrams.HasValue || packageWeightInGrams.Value <= 0)
                    continue;

                decimal quantityMultiplier = shoppingListItem.Quantity;
                decimal packageMultiplier = packageWeightInGrams.Value / 100m * quantityMultiplier;

                // calculate total shopping list nutrition
                totalCalories += product.CaloriesPer100g * packageMultiplier;
                totalProteins += product.ProteinsPer100g * packageMultiplier;
                totalFats += product.FatsPer100g * packageMultiplier;
                totalCarbohydrates += product.CarbohydratesPer100g * packageMultiplier;
            }

            labelShoppingListTotalNutrition.Text = $"{totalCalories:0} kcal  ·  " +
                $"P {totalProteins:0.#}g  ·  " + $"F {totalFats:0.#}g  ·  " + $"C {totalCarbohydrates:0.#}g";
            AlignShoppingListTotalNutritionLabel();
        }

        // get product package weight in grams
        private decimal? GetPackageWeightInGrams(ProductModel product)
        {
            if (product == null || product.PackageSize <= 0)
                return null;

            string unitName = product.Unit.ToString().ToLowerInvariant();

            if (unitName.Contains("kilogram") || unitName == "kg")
                return product.PackageSize * 1000m;
            if (unitName.Contains("gram") || unitName == "g")
                return product.PackageSize;
            if (unitName.Contains("milliliter") || unitName == "ml")
                return product.PackageSize;
            if (unitName.Contains("liter") || unitName == "l")
                return product.PackageSize * 1000m;

            return null;
        }

        // clear shopping list display
        public void ClearShoppingListDisplay()
        {
            flowLayoutPanelShoppingListItemsDisplay.SuspendLayout();

            flowLayoutPanelShoppingListItemsDisplay.Controls.Clear();
            shoppingListTotalPrice = 0;

            flowLayoutPanelShoppingListItemsDisplay.ResumeLayout(true);

            CalculateShoppingListTotalPriceAndNutrition();
            RefreshShoppingListLayoutAfterSearch();
        }

        // clear shopping list UI immediately
        public void ClearShoppingListItemsImmediately()
        {
            if (flowLayoutPanelShoppingListItemsDisplay == null ||
                flowLayoutPanelShoppingListItemsDisplay.IsDisposed)
                return;

            flowLayoutPanelShoppingListItemsDisplay.SuspendLayout();

            try
            {
                foreach (Control control in flowLayoutPanelShoppingListItemsDisplay.Controls)
                    control.Dispose();

                flowLayoutPanelShoppingListItemsDisplay.Controls.Clear();
            }
            finally { flowLayoutPanelShoppingListItemsDisplay.ResumeLayout(true); }

            CalculateShoppingListTotalPriceAndNutrition();
            UpdateShoppingListTotalNutrition();
            AlignShoppingListTotalNutritionLabel();
        }

        // export shopping list button click
        private void ButtonExportShoppingList_Click(object sender, EventArgs e)
        {
            if (currentUser?.ShoppingListItems == null ||
                currentUser.ShoppingListItems.Count == 0)
            {
                MessageBox.Show("Your shopping list is empty.\nAdd products before export.",
                    "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // event for export shopping list click
            OnExportShoppingListClick?.Invoke(this, EventArgs.Empty);
        }

        // enable or disable export shopping list button
        public void SetButtonExportShoppingListEnabled(bool isEnabled) => 
            buttonExportShoppingList.Enabled = isEnabled;

        // hide flowLayoutPanelShoppingListItemsDisplay
        public void HideFlowLayoutPanelShoppingListItemsDisplay() => 
            flowLayoutPanelShoppingListItemsDisplay.Hide();

        // show flowLayoutPanelShoppingListItemsDisplay
        public void ShowFlowLayoutPanelShoppingListItemsDisplay() => 
            flowLayoutPanelShoppingListItemsDisplay.Show();

        // prepare shopping list layout before full list becomes visible again
        public void PrepareShoppingListLayoutForFullSearchResult() => UpdateShoppingListItemsLayout();

        // refresh shopping list layout after search filtering
        public void RefreshShoppingListLayoutAfterSearch()
        {
            UpdateShoppingListItemsLayout(true);

            flowLayoutPanelShoppingListItemsDisplay.PerformLayout();
            flowLayoutPanelShoppingListItemsDisplay.HideHorizontalScrollBar();
        }

        // update shopping list items and export button layout
        private void UpdateShoppingListItemsLayout(bool forceUpdate = false)
        {
            if (isShoppingListLayoutUpdating)
                return;

            if (flowLayoutPanelShoppingListItemsDisplay == null ||
                flowLayoutPanelShoppingListItemsDisplay.IsDisposed)
                return;

            // calculate shopping list item width
            int shoppingListItemWidth = CalculateShoppingListItemWidth();

            if (shoppingListItemWidth <= 0)
                return;

            // skip item width update if width has not changed
            if (!forceUpdate && lastShoppingListItemWidth == shoppingListItemWidth)
            {
                AlignExportButtonToShoppingListItems(shoppingListItemWidth);
                AlignShoppingListTotalNutritionLabel();
                flowLayoutPanelShoppingListItemsDisplay.HideHorizontalScrollBar();
                return;
            }

            try
            {
                isShoppingListLayoutUpdating = true;
                lastShoppingListItemWidth = shoppingListItemWidth;
                flowLayoutPanelShoppingListItemsDisplay.SuspendLayout();

                // update width of all shopping list item widgets
                foreach (ShoppingListItemViewModel shoppingListItemWidget in
                    flowLayoutPanelShoppingListItemsDisplay.Controls.OfType<ShoppingListItemViewModel>())
                    if (shoppingListItemWidget.Width != shoppingListItemWidth)
                        shoppingListItemWidget.Width = shoppingListItemWidth;

                // clear horizontal AutoScroll minimum size to avoid horizontal scrolling
                flowLayoutPanelShoppingListItemsDisplay.AutoScrollMinSize = new Size(
                    0, flowLayoutPanelShoppingListItemsDisplay.AutoScrollMinSize.Height);
            }
            finally
            {
                flowLayoutPanelShoppingListItemsDisplay.ResumeLayout(false);
                isShoppingListLayoutUpdating = false;
            }

            AlignExportButtonToShoppingListItems(shoppingListItemWidth);
            AlignShoppingListTotalNutritionLabel();

            flowLayoutPanelShoppingListItemsDisplay.HideHorizontalScrollBar();
        }

        // calculate shopping list item width without causing horizontal scrollbar
        private int CalculateShoppingListItemWidth()
        {
            const int offset = -6; // extra width offset
            // reserve width for vertical scrollbar
            int reservedVerticalScrollBarWidth = SystemInformation.VerticalScrollBarWidth;

            // calculate available width inside shopping list items display panel
            int availableWidth =
                flowLayoutPanelShoppingListItemsDisplay.ClientSize.Width
                - flowLayoutPanelShoppingListItemsDisplay.Padding.Left
                - flowLayoutPanelShoppingListItemsDisplay.Padding.Right
                - reservedVerticalScrollBarWidth - offset;

            // get first shopping list item widget
            ShoppingListItemViewModel firstShoppingListItem =
                flowLayoutPanelShoppingListItemsDisplay.Controls
                    .OfType<ShoppingListItemViewModel>().FirstOrDefault();

            int itemHorizontalMargin = firstShoppingListItem?.Margin.Horizontal ?? 0;

            // calculate target item width without margins
            int targetWidth = availableWidth - itemHorizontalMargin;

            // шf targetWidth is smaller than 300, forcing 300 creates horizontal scrollbar.
            return Math.Max(1, targetWidth);
        }

        // align export button with shopping list item right edge
        private void AlignExportButtonToShoppingListItems(int shoppingListItemWidth)
        {
            int exportButtonLeft = flowLayoutPanelShoppingListItemsDisplay.Location.X
                + shoppingListItemWidth
                - (int)(flowLayoutPanelShoppingListItemsDisplay.Location.X / 2.25)
                - buttonExportShoppingList.Width;

            if (buttonExportShoppingList.Left != exportButtonLeft)
                buttonExportShoppingList.Location = new Point()
                {
                    X = exportButtonLeft,
                    Y = buttonExportShoppingList.Location.Y
                };
        }

        // refresh shopping list layout after form resize
        private void ShoppingListView_Resize(object sender, EventArgs e) => 
            QueueShoppingListLayoutRefresh();

        // refresh shopping list layout after panel resize
        private void FlowLayoutPanelShoppingListItemsDisplay_Resize(object sender, EventArgs e) => 
            QueueShoppingListLayoutRefresh();

        // refresh shopping list layout after resize/maximize/minimize
        private void QueueShoppingListLayoutRefresh()
        {
            if (!isShoppingListItemsLoaded)
                return;

            if (IsDisposed || !IsHandleCreated)
                return;

            UpdateShoppingListItemsLayout();
        }

        // complete first shopping list layout before showing export button
        private void CompleteInitialShoppingListLayout()
        {
            if (isInitialShoppingListLayoutCompleted)
                return;

            if (IsDisposed)
                return;

            if (!IsHandleCreated)
            {
                HandleCreated -= ShoppingListView_HandleCreatedCompleteInitialLayout;
                HandleCreated += ShoppingListView_HandleCreatedCompleteInitialLayout;
                return;
            }

            BeginInvoke(new Action(() =>
            {
                if (IsDisposed)
                    return;

                UpdateShoppingListItemsLayout(true);
                flowLayoutPanelShoppingListItemsDisplay.PerformLayout();

                UpdateShoppingListItemsLayout(true);
                flowLayoutPanelShoppingListItemsDisplay.PerformLayout();

                flowLayoutPanelShoppingListItemsDisplay.HideHorizontalScrollBar();
                buttonExportShoppingList.Visible = true;
                isInitialShoppingListLayoutCompleted = true;

                // wait until WinForms processes layout/paint queue
                BeginInvoke(new Action(() =>
                {
                    if (IsDisposed)
                        return;

                    flowLayoutPanelShoppingListItemsDisplay.Update();
                    Update();

                    isInitialShoppingListDisplayReady = true;
                }));
            }));
        }

        // complete initial shopping list layout after handle is created
        private void ShoppingListView_HandleCreatedCompleteInitialLayout(object sender, EventArgs e)
        {
            HandleCreated -= ShoppingListView_HandleCreatedCompleteInitialLayout;

            CompleteInitialShoppingListLayout();
        }

        // align total nutrition label between total price and export button
        private void AlignShoppingListTotalNutritionLabel()
        {
            // stop if required controls are missing
            if (labelShoppingListTotalNutrition == null ||
                labelShoppingListTotalPrice == null ||
                buttonExportShoppingList == null)
                return;

            // calculate left limit after total price label
            int leftLimit = labelShoppingListTotalPrice.Right + totalNutritionGapFromTotalPrice;
            // calculate right limit before export button
            int rightLimit = buttonExportShoppingList.Left - totalNutritionGapFromExportButton;

            int availableWidth = rightLimit - leftLimit;

            // shrink label if available width is too small
            if (availableWidth <= totalNutritionMinWidth)
            {
                labelShoppingListTotalNutrition.Left = leftLimit;
                labelShoppingListTotalNutrition.Width = Math.Max(1, availableWidth);
                return;
            }

            // calculate preferred label width by text size
            int preferredWidth = TextRenderer.MeasureText(labelShoppingListTotalNutrition.Text,
                labelShoppingListTotalNutrition.Font).Width + 12;

            // limit label width by available width
            int targetWidth = Math.Min(preferredWidth, availableWidth);

            int centeredLeft = leftLimit + (availableWidth - targetWidth) / 2;

            // move label slightly to the left
            int targetLeft = centeredLeft - totalNutritionLeftOffset;

            if (targetLeft < leftLimit)
                targetLeft = leftLimit;

            if (targetLeft + targetWidth > rightLimit)
                targetLeft = rightLimit - targetWidth;

            // apply label position and width
            labelShoppingListTotalNutrition.Left = targetLeft;
            labelShoppingListTotalNutrition.Width = targetWidth;
        }

        // refresh shopping list layout after first showing
        private void ShoppingListView_Shown(object sender, EventArgs e) => 
            ForceShoppingListLayoutRefresh();

        // refresh shopping list layout when form becomes visible
        private void ShoppingListView_VisibleChanged(object sender, EventArgs e)
        {
            if (!Visible)
                return;

            BeginInvoke(new Action(() => ForceShoppingListLayoutRefresh()));
        }

        // force full shopping list layout recalculation
        private void ForceShoppingListLayoutRefresh()
        {
            if (!isShoppingListItemsLoaded)
                return;

            if (IsDisposed || !IsHandleCreated)
                return;

            lastShoppingListItemWidth = -1;

            UpdateShoppingListItemsLayout();

            flowLayoutPanelShoppingListItemsDisplay.PerformLayout();

            UpdateShoppingListItemsLayout();
            AlignShoppingListTotalNutritionLabel();
        }

        // change icon size of FontAwesome.Sharp.IconButton to fix scaling issue
        public void ChangeAllIconButtonsIconSize()
        {
            List<IconButton> iconButtons = ControlHelper.FindControlsOfType<IconButton>(Controls);

            IconButtonHelper.ApplyAllIconsSize(iconButtons, DeviceDpi, 22, 0.9);
        }
    }
}
