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
    public partial class MarketView : Form
    {
        public string marketsURL = ApiRoutes.Markets; // markets API endpoint
        public bool isServerAvailable = true; // is ServerAPI available
        public bool isNotFound = false; // are markets not found
        public bool isMarketsLoaded = false; // are markets loaded

        public bool isFirstPollEntry = true; // is first polling entry
        public bool isPollingRunning = true; // is markets polling running

        public List<MarketModel> markets; // current markets list
        public List<MarketModel> prevMarkets; // previous markets list

        public event EventHandler OnPanelNewControlAdded; // event for new control added to panel
        public event EventHandler OnMarketsRebuiltAfterPolling; // event after polling rebuild

        private const int marketsPanelLeftMargin = 22; // markets panel left margin
        private const int marketsPanelRightMargin = 0; // markets panel right margin
        private const int marketsPanelTopMargin = 2; // markets panel top margin
        private const int marketsPanelBottomMargin = 31; // markets panel bottom margin

        private bool isMarketsGridCentering; // is markets grid centering running
        private bool isMarketsDisplayLayoutRefreshQueued; // is markets layout refresh queued

        // constructor
        public MarketView()
        {
            InitializeComponent();

            // enable double buffering for control to reduce flickering
            ControlDoubleBufferHelper.EnableDoubleBuffering(flowLayoutPanelMarketsDisplay);

            // update markets panel position and size
            UpdateMarketsDisplayPanelBounds();

            // init lists
            markets = new List<MarketModel>();
            prevMarkets = new List<MarketModel>();

            // check if ServerAPI is running
            isServerAvailable = ServerApiHelper.IsServerAvailable();

            // get markets data from ServerAPI
            if (isServerAvailable)
                _ = GetMarketsDataWithPollingFromServerAPI();
        }

        // get markets data with polling from ServerAPI
        public async Task GetMarketsDataWithPollingFromServerAPI()
        {
            // poll every 3 seconds
            TimeSpan pollInterval = TimeSpan.FromSeconds(3);

            using var httpClient = new HttpClient();

            while (isPollingRunning)
            {
                using var response = await httpClient.GetAsync(marketsURL);

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    var responseString = await response.Content.ReadAsStringAsync();

                    markets = JsonConvert.DeserializeObject<List<MarketModel>>(responseString)
                        ?? new List<MarketModel>();

                    // check for changes in received markets data
                    if (IsReceivedMarketsDataWithChanges() || isFirstPollEntry)
                    {
                        AddAllMarketWidgets();

                        // center market widgets
                        RefreshMarketsGridLayout();

                        // for sending changes in received markets data event to another form
                        OnPanelNewControlAdded?.Invoke(null, null);

                        // notify MainWindow that widgets were rebuilt and sorting should be reapplied
                        OnMarketsRebuiltAfterPolling?.Invoke(this, EventArgs.Empty);

                        prevMarkets = markets;

                        isFirstPollEntry = false;
                    }

                    ChangeAllIconButtonsIconSize();
                }
                else if (response.StatusCode == HttpStatusCode.NotFound)
                    isNotFound = true;

                // wait before polling again
                await Task.Delay(pollInterval);
            }
        }

        // check for changes in received markets data compared to previous
        public bool IsReceivedMarketsDataWithChanges()
        {
            // if number of markets was changed
            if (markets.Count != prevMarkets.Count)
                return true;

            // if content of markets was changed
            for (int i = 0; i < markets.Count; i++)
                if (markets[i].ID != prevMarkets[i].ID ||
                    markets[i].Name != prevMarkets[i].Name ||
                    markets[i].Rating != prevMarkets[i].Rating ||
                    markets[i].Image != prevMarkets[i].Image ||
                    markets[i].Description != prevMarkets[i].Description ||
                    markets[i].RatingsCount != prevMarkets[i].RatingsCount ||
                    markets[i].Status != prevMarkets[i].Status ||
                    markets[i].Address.Country != prevMarkets[i].Address.Country ||
                    markets[i].Address.City != prevMarkets[i].Address.City ||
                    markets[i].Address.Street != prevMarkets[i].Address.Street ||
                    markets[i].Address.Building != prevMarkets[i].Address.Building ||
                    markets[i].Address.PostalCode != prevMarkets[i].Address.PostalCode)
                    return true;

            return false;
        }

        // stop polling on form closed
        private void MarketView_FormClosed(object sender, FormClosedEventArgs e) => 
            isPollingRunning = false;

        // add all markets to flowLayoutPanelDisplay
        public void AddAllMarketWidgets()
        {
            flowLayoutPanelMarketsDisplay.SuspendLayout();
            flowLayoutPanelMarketsDisplay.Visible = false;

            try
            {
                foreach (Control control in flowLayoutPanelMarketsDisplay.Controls)
                    control.Dispose();

                flowLayoutPanelMarketsDisplay.Controls.Clear();

                foreach (MarketModel market in markets)
                    AddMarketWidget(market);
            }
            finally
            {
                flowLayoutPanelMarketsDisplay.Visible = true;
                flowLayoutPanelMarketsDisplay.ResumeLayout(true);

                RefreshMarketsDisplayLayout();
            }

            isMarketsLoaded = true;
        }

        // add market to flowLayoutPanelDisplay
        public void AddMarketWidget(MarketModel market)
        {
            MarketViewModel marketWidget = new MarketViewModel()
            {
                MarketID = market.ID,
                Title = market.Name,
                Description = market.Description,

                Image = ImageHelper.LoadMarketImage(),
                Status = market.Status,

                Rating = market.Rating,
                RatingsCount = market.RatingsCount,

                AddressText = GetMarketAddressText(market)
            };

            // load server market image if market image is stored on server
            LoadServerMarketImageIfNeeded(marketWidget, market);

            flowLayoutPanelMarketsDisplay.Controls.Add(marketWidget);
        }

        // load server market image if market image is stored on server
        private async void LoadServerMarketImageIfNeeded(MarketViewModel marketWidget, MarketModel market)
        {
            if (marketWidget == null || market == null)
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
                if (marketWidget.IsDisposed)
                {
                    serverImage.Dispose();
                    return;
                }

                Image oldImage = marketWidget.Image;

                // set loaded server image to market widget
                marketWidget.Image = serverImage;

                oldImage?.Dispose();
            }
            catch { }
        }

        // get short market address text
        private string GetMarketAddressText(MarketModel market)
        {
            if (market == null || market.Address == null)
                return string.Empty;

            string city = market.Address.City;
            string street = market.Address.Street;
            string building = market.Address.Building;

            if (string.IsNullOrWhiteSpace(city) &&
                string.IsNullOrWhiteSpace(street) &&
                string.IsNullOrWhiteSpace(building))
                return string.Empty;

            return $"{city}, {street} {building}".Trim().Trim(',');
        }

        // center market widgets after FlowLayoutPanel recalculates layout
        private void FlowLayoutPanelMarketsDisplay_Layout(object sender, LayoutEventArgs e)
        {
            if (!CanRefreshMarketsDisplayLayout())
                return;

            if (isMarketsGridCentering)
                return;

            try
            {
                isMarketsGridCentering = true;
                FlowLayoutPanelHelper.CenterWidgetsGrid(flowLayoutPanelMarketsDisplay);
            }
            finally { isMarketsGridCentering = false; }
        }

        // update markets panel after form is shown
        private void MarketView_Shown(object sender, EventArgs e) => RefreshMarketsGridLayout();

        // update markets panel size with outer margins
        private void MarketView_Resize(object sender, EventArgs e) => QueueMarketsDisplayLayoutRefresh();

        // queue markets display layout refresh after resize/minimize/restore
        private void QueueMarketsDisplayLayoutRefresh()
        {
            if (!CanRefreshMarketsDisplayLayout())
                return;

            if (isMarketsDisplayLayoutRefreshQueued)
                return;

            isMarketsDisplayLayoutRefreshQueued = true;

            BeginInvoke(new Action(() =>
            {
                isMarketsDisplayLayoutRefreshQueued = false;

                if (!CanRefreshMarketsDisplayLayout())
                    return;

                RefreshMarketsDisplayLayout();
            }));
        }

        // update markets panel position and size
        private void UpdateMarketsDisplayPanelBounds()
        {
            int targetWidth = ClientSize.Width - marketsPanelLeftMargin - marketsPanelRightMargin;
            int targetHeight = ClientSize.Height - marketsPanelTopMargin - marketsPanelBottomMargin;

            if (targetWidth <= 100 || targetHeight <= 100)
                return;

            // set markets display panel position
            flowLayoutPanelMarketsDisplay.Location = new Point(marketsPanelLeftMargin, marketsPanelTopMargin);

            // set markets display panel size according to form size and margins
            flowLayoutPanelMarketsDisplay.Size = new Size(targetWidth, targetHeight);
        }

        // refresh markets grid adaptive layout
        public void RefreshMarketsGridLayout() => RefreshMarketsDisplayLayout();

        // refresh markets panel bounds and center widgets after form is shown
        public void RefreshMarketsDisplayLayout()
        {
            if (!CanRefreshMarketsDisplayLayout())
                return;

            UpdateMarketsDisplayPanelBounds();

            flowLayoutPanelMarketsDisplay.PerformLayout();

            FlowLayoutPanelHelper.CenterWidgetsGridAfterLayout(flowLayoutPanelMarketsDisplay);
        }

        // refresh markets layout when handle is created
        private void MarketView_HandleCreated(object sender, EventArgs e)
        {
            HandleCreated -= MarketView_HandleCreated;

            RefreshMarketsDisplayLayout();
        }

        // check if markets display can be safely recalculated
        private bool CanRefreshMarketsDisplayLayout()
        {
            if (IsDisposed || !IsHandleCreated)
                return false;

            if (WindowState == FormWindowState.Minimized)
                return false;

            int targetWidth = ClientSize.Width - marketsPanelLeftMargin - marketsPanelRightMargin;
            int targetHeight = ClientSize.Height - marketsPanelTopMargin - marketsPanelBottomMargin;

            return targetWidth > 100 && targetHeight > 100;
        }

        // change icon size of FontAwesome.Sharp.IconButton to fix scaling issue
        public void ChangeAllIconButtonsIconSize()
        {
            List<IconButton> iconButtons = ControlHelper.FindControlsOfType<IconButton>(Controls);

            IconButtonHelper.ApplyAllIconsSize(iconButtons, DeviceDpi, 16);

            List<IconButton> pinMarketButtons = ControlHelper.FindControlsOfType<IconButton>(Controls)
                .Where(button => button.Name == "iconButtonSelectedMarket").ToList();
            IconButtonHelper.ApplyAllIconsSize(pinMarketButtons, DeviceDpi, 24);
        }
    }
}
