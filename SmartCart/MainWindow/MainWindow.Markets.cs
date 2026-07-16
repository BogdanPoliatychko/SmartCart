using SmartCart.Components;
using SmartCart.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SmartCart
{
    public partial class MainWindow
    {
        private MarketView marketView; // market view

        private List<MarketModel> markets; // all markets

        // markets button on click
        private void IconButtonMarkets_Click(object sender, EventArgs e)
        {
            ActivateIconButton(sender);

            SetClearShoppingListButtonVisible(false);
            SetClearProductMarketScopeButtonVisible(false);

            ResetSearchBarToPlaceholder();

            ChangePageTitle(sender);

            marketView = new MarketView();

            // rebuild markets after polling changes reapplying search and sorting
            marketView.OnMarketsRebuiltAfterPolling += (s, e) =>
            {
                if (ReferenceEquals(currentOpenedForm, marketView))
                    ReapplySearchAndSortingAfterPolling();
            };

            OpenChildForm(marketView);

            if (!marketView.isServerAvailable) // if URL is unreachable then show message
            {
                HideLoadingOverlayImmediately();
                ShowDesktopServerAPIError();

                return;
            }
            else
            {
                marketView.Hide();

                // show loading overlay
                ShowLoadingOverlay("Loading markets...");

                HideDesktopMessage();

                // show form after MarketView loaded all markets
                var marketsFirstPaintTimer = new Timer { Interval = 100 };
                marketsFirstPaintTimer.Tick += (s, e) =>
                {
                    if (marketView == null)
                    {
                        marketsFirstPaintTimer.Stop();
                        marketsFirstPaintTimer.Dispose();

                        HideLoadingOverlayImmediately();

                        return;
                    }

                    if (marketView.isMarketsLoaded) // if success
                    {
                        marketsFirstPaintTimer.Stop();
                        marketsFirstPaintTimer.Dispose();

                        // apply selected market sorting
                        ApplySelectedMarketSorting();

                        // subscribe market widget action handlers
                        SubscribeMarketWidgetActionHandlers();
                        SubscribeMarketWidgetClickHandlers();

                        // refresh selected marker on market widgets
                        RefreshSelectedMarketWidgets();

                        markets = marketView.markets;

                        // hide loading overlay
                        HideLoadingOverlay();

                        marketView.Show();
                    }
                    else if (marketView.isNotFound) // if data is null then show message
                    {
                        marketsFirstPaintTimer.Stop();
                        marketsFirstPaintTimer.Dispose();

                        // hide loading overlay
                        HideLoadingOverlay();

                        ShowDesktopDatabaseError();
                        marketView = null;
                    }
                };
                marketsFirstPaintTimer.Start();
            }
        }

        // subscribe market widget action handlers
        private void SubscribeMarketWidgetActionHandlers()
        {
            if (!(panelDesktop.Controls.Find("flowLayoutPanelMarketsDisplay", true).FirstOrDefault() 
                is FlowLayoutPanel flowLayoutPanelMarketsDisplay))
                return;

            foreach (MarketViewModel marketWidget in flowLayoutPanelMarketsDisplay.Controls
                .OfType<MarketViewModel>())
            {
                marketWidget.OnMarketSelectClick -= MarketWidget_SelectClick;
                marketWidget.OnMarketSelectClick += MarketWidget_SelectClick;

                marketWidget.OnMarketDetailsClick -= MarketWidget_DetailsClick;
                marketWidget.OnMarketDetailsClick += MarketWidget_DetailsClick;
            }
        }

        // select market by clicking selected market icon
        private void MarketWidget_SelectClick(object sender, EventArgs e)
        {
            if (!(sender is MarketViewModel selectedMarketWidget))
                return;

            bool isSameMarketSelected = selectedMarketID == selectedMarketWidget.MarketID;

            // change selected market
            if (isSameMarketSelected)
            {
                lastSelectedMarketID = string.Empty;
                SetAllMarketsMode();
            }
            else SetSelectedMarketMode(selectedMarketWidget.MarketID, selectedMarketWidget.Title);

            // refresh selected marker on market widgets
            RefreshSelectedMarketWidgets();

            // animation to attract user attention
            SoftBlinkItem(iconButtonSelectedMarket, Color.SeaGreen, Color.MediumSeaGreen, 1, true);
        }

        // set selected market mode
        private void SetSelectedMarketMode(string marketID, string marketName)
        {
            selectedMarketID = marketID;
            selectedMarketName = marketName;

            lastSelectedMarketID = marketID;
            lastSelectedMarketName = marketName;

            iconButtonSelectedMarket.Text = selectedMarketName;
            FitSelectedMarketButtonWidth();

            RefreshProductMarketScopeButton();
        }

        // set selected market to all markets
        private void SetAllMarketsMode()
        {
            selectedMarketID = string.Empty;
            selectedMarketName = AllMarketsText;

            iconButtonSelectedMarket.Text = AllMarketsText;
            FitSelectedMarketButtonWidth();

            RefreshProductMarketScopeButton();
        }

        // open market details page
        private void MarketWidget_DetailsClick(object sender, EventArgs e)
        {
            // TODO: open MarketDetailsView in the future
            // OpenChildForm(new MarketDetailsView(marketWidgetSelected.MarketID));
        }

        // refresh selected marker on market widgets
        private void RefreshSelectedMarketWidgets()
        {
            if (!(panelDesktop.Controls
                .Find("flowLayoutPanelMarketsDisplay", true).FirstOrDefault() 
                is FlowLayoutPanel flowLayoutPanelMarketsDisplay))
                return;

            foreach (MarketViewModel marketWidget in flowLayoutPanelMarketsDisplay.Controls
                .OfType<MarketViewModel>())
                marketWidget.IsSelected = !string.IsNullOrWhiteSpace(selectedMarketID)
                    && marketWidget.MarketID == selectedMarketID;
        }

        // for update OnMarketWidgetClick after panel ControlAdded event in marketView
        private void SubscribeMarketWidgetClickHandlers()
        {
            marketView.OnPanelNewControlAdded += (s, e) =>
            {
                // update markets list afer new market added
                markets = marketView.markets;

                // apply selected market sorting
                ApplySelectedMarketSorting();

                // subscribe market widget action handlers
                SubscribeMarketWidgetActionHandlers();

                // refresh selected marker on market widgets
                RefreshSelectedMarketWidgets();
            };
        }
    }
}
