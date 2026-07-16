using SmartCart.Models;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SmartCart.Components
{
    public partial class MarketViewModel : UserControl
    {
        public event EventHandler OnMarketSelectClick; // event for selecting market
        public event EventHandler OnMarketDetailsClick; // event for opening market details

        private double _rating; // market rating value
        private int _ratingsCount; // market ratings count
        private bool _isSelected; // is market selected by user

        public string MarketID { get; set; } // market ID

        public string Title // market title
        {
            get => labelTitle.Text.Trim();
            set => labelTitle.Text = value;
        }

        public double Rating // market rating
        {
            get => _rating;
            set
            {
                _rating = value;
                RefreshRatingText();
            }
        }

        public int RatingsCount // market ratings count
        {
            get => _ratingsCount;
            set
            {
                _ratingsCount = value;
                RefreshRatingText();
            }
        }

        public Image Image // market preview image
        {
            get => pictureBoxMarketImage.Image;
            set => pictureBoxMarketImage.Image = value;
        }

        public string Description // market description
        {
            get => noTooltipEllipsisLabelDescription.Text.Trim();
            set => noTooltipEllipsisLabelDescription.Text = value;
        }

        public string AddressText // short market address
        {
            get => iconButtonAddress.Text.Trim();
            set => iconButtonAddress.Text = value;
        }

        public MarketStatus Status // market status
        {
            set => SetStatusBadge(value);
        }

        public bool IsSelected // is market selected by user
        {
            get => _isSelected;
            set
            {
                _isSelected = value;

                iconButtonSelectedMarket.Visible = _isSelected;
                panelMarket.BackColor = _isSelected
                    ? Color.FromArgb(235, 255, 240) : SystemColors.Window;
                iconButtonAddress.FlatAppearance.MouseOverBackColor = _isSelected
                    ? Color.FromArgb(235, 255, 240) : SystemColors.Window;
                iconButtonAddress.FlatAppearance.MouseDownBackColor = _isSelected
                    ? Color.FromArgb(235, 255, 240) : SystemColors.Window;
                iconButtonRating.FlatAppearance.MouseOverBackColor = _isSelected
                    ? Color.FromArgb(235, 255, 240) : SystemColors.Window;
                iconButtonRating.FlatAppearance.MouseDownBackColor = _isSelected
                    ? Color.FromArgb(235, 255, 240) : SystemColors.Window;

                // refresh selected market pin appearance
                RefreshSelectedMarketButton();
            }
        }

        // constructor
        public MarketViewModel()
        {
            InitializeComponent();

            // set round region for selected market pin
            SetSelectedMarketButtonRoundRegion();

            // refresh selected market pin appearance
            RefreshSelectedMarketButton();
        }

        // handle selected market icon click
        private void IconButtonSelectedMarket_Click(object sender, EventArgs e) => 
            OnMarketSelectClick?.Invoke(this, EventArgs.Empty);

        // handle market details click
        private void MarketDetails_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            OnMarketDetailsClick?.Invoke(this, EventArgs.Empty);
        }

        // refresh selected market pin appearance
        private void RefreshSelectedMarketButton()
        {
            iconButtonSelectedMarket.Visible = true;

            if (_isSelected)
            {
                iconButtonSelectedMarket.BackColor = Color.SeaGreen;
                iconButtonSelectedMarket.IconColor = Color.White;
            }
            else
            {
                iconButtonSelectedMarket.BackColor = Color.FromArgb(235, 255, 240);
                iconButtonSelectedMarket.IconColor = Color.SeaGreen;
            }

            iconButtonSelectedMarket.FlatAppearance.BorderSize = 0;
            iconButtonSelectedMarket.Invalidate();
        }

        // refresh rating text
        private void RefreshRatingText()
        {
            iconButtonRating.Text = _ratingsCount > 0
                ? $"{_rating:0.0} ({_ratingsCount})" : $"{_rating:0.0}";
        }

        // set market status badge
        private void SetStatusBadge(MarketStatus status)
        {
            switch (status)
            {
                // market active status
                case MarketStatus.Active:
                    labelStatusBadge.Text = "Active";
                    labelStatusBadge.BackColor = Color.SeaGreen;
                    break;

                // market hidden status
                case MarketStatus.Hidden:
                    labelStatusBadge.Text = "Hidden";
                    labelStatusBadge.BackColor = Color.Gray;
                    break;

                // market closed status
                case MarketStatus.Closed:
                    labelStatusBadge.Text = "Closed";
                    labelStatusBadge.BackColor = Color.FromArgb(220, 53, 69);
                    break;
            }
        }

        // update selected market pin shape on resize
        private void IconButtonSelectedMarket_Resize(object sender, EventArgs e) => 
            SetSelectedMarketButtonRoundRegion();

        // set round region for selected market pin
        private void SetSelectedMarketButtonRoundRegion()
        {
            if (iconButtonSelectedMarket.Width <= 0 || iconButtonSelectedMarket.Height <= 0)
                return;

            using GraphicsPath graphicsPath = new GraphicsPath();
            graphicsPath.AddEllipse(0, 0,
                iconButtonSelectedMarket.Width - 1, iconButtonSelectedMarket.Height - 1);

            iconButtonSelectedMarket.Region = new Region(graphicsPath);
        }

        // draw selected market button border
        private void IconButtonSelectedMarket_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Color borderColor = Color.FromArgb(100, 100, 100);

            using Pen borderPen = new Pen(borderColor, 1);
            Rectangle borderRectangle = new Rectangle(1, 1,
                iconButtonSelectedMarket.Width - 3, iconButtonSelectedMarket.Height - 3);

            e.Graphics.DrawEllipse(borderPen, borderRectangle);
        }
    }
}
