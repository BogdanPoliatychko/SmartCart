using SmartCart.Models;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SmartCart.Components
{
    public partial class ProductViewModel : UserControl
    {
        public event EventHandler OnProductToCartClick; // event for product cart button click
        public event EventHandler OnProductDetailsClick; // event for product details click

        private string _marketID; // product market ID
        private readonly ToolTip marketToolTip = new ToolTip(); // product market name image tooltip
        private string _marketName = string.Empty; // product market name
        private Categories _category; // product category
        private decimal _price; // product current price
        private decimal _oldPrice; // product old price before discount
        private decimal _discountPercent; // product discount percent
        private DateTime? _discountEndDate; // product discount end date
        private bool _isDiscountActive; // is product discount active
        private decimal _packageSize; // product package size
        private ProductUnit _unit; // product unit of package size
        private int? _caloriesPer100g; // product calories per 100g
        private decimal? _proteinsPer100g; // product proteins per 100g
        private decimal? _fatsPer100g; // product fats per 100g
        private decimal? _carbohydratesPer100g; // product carbohydrates per 100g

        public string ProductID { get; set; } // product ID

        public string MarketID // product market ID
        {
            get => _marketID;
            set => _marketID = value;
        }

        public Image ProductImage // product preview image
        {
            get => pictureBoxProductImage.Image;
            set => pictureBoxProductImage.Image = value;
        }

        public Image MarketImage // product market preview image
        {
            get => pictureBoxMarketIcon.Image;
            set => pictureBoxMarketIcon.Image = value;
        }

        public string MarketName // product market name
        {
            get => _marketName;
            set
            {
                _marketName = value;
                marketToolTip.SetToolTip(pictureBoxMarketIcon, _marketName);
            }
        }

        public Categories Category // product category
        {
            get => _category;
            set => _category = value;
        }

        public string Title // product title
        {
            get => labelTitle.Text.Trim();
            set => labelTitle.Text = value;
        }

        public decimal Price // product current price
        {
            get
            {
                // remove currency symbols from price text
                string priceText = labelPrice.Text
                    .Replace("₴", "").Replace("$", "").Replace("€", "").Trim();

                decimal.TryParse(priceText, out decimal price);

                return price;
            }
            set
            {
                _price = value;
                labelPrice.Text = $"{_price:0.00} ₴";

                // change price color if discount is active
                labelPrice.ForeColor = IsDiscountActive
                    ? Color.FromArgb(220, 53, 69) : Color.Black;
                labelPrice.Font = IsDiscountActive
                    ? new Font(labelPrice.Font.FontFamily, labelPrice.Font.Size, FontStyle.Bold)
                    : new Font(labelPrice.Font.FontFamily, labelPrice.Font.Size, FontStyle.Regular);
            }
        }

        public decimal OldPrice // product old price before discount
        {
            get => _oldPrice;
            set
            {
                _oldPrice = value;
                RefreshDiscountDisplay();
            }
        }

        public decimal DiscountPercent // product discount percent
        {
            get => _discountPercent;
            set
            {
                _discountPercent = value;
                RefreshDiscountDisplay();
            }
        }

        public DateTime? DiscountEndDate // product discount end date
        {
            get => _discountEndDate;
            set
            {
                _discountEndDate = value;
                RefreshDiscountDisplay();
            }
        }

        public bool IsDiscountActive // is product discount active
        {
            get => _isDiscountActive;
            set
            {
                _isDiscountActive = value;

                // change price color depending on discount state
                labelPrice.ForeColor = _isDiscountActive
                    ? Color.FromArgb(220, 53, 69) : Color.Black;
                labelPrice.Font = _isDiscountActive
                    ? new Font(labelPrice.Font.FontFamily, labelPrice.Font.Size, FontStyle.Bold)
                    : new Font(labelPrice.Font.FontFamily, labelPrice.Font.Size, FontStyle.Regular);

                RefreshDiscountDisplay();
            }
        }

        public decimal PackageSize // product package size
        {
            get => _packageSize;
            set
            {
                _packageSize = value;
                RefreshPackageSizeDisplay();
            }
        }

        public ProductUnit Unit // product unit of package size
        {
            get => _unit;
            set
            {
                _unit = value;
                RefreshPackageSizeDisplay();
            }
        }

        public int? CaloriesPer100g // product calories per 100g
        {
            get => _caloriesPer100g;
            set => _caloriesPer100g = value;
        }

        public decimal? ProteinsPer100g // product proteins per 100g
        {
            get => _proteinsPer100g;
            set => _proteinsPer100g = value;
        }

        public decimal? FatsPer100g // product fats per 100g
        {
            get => _fatsPer100g;
            set => _fatsPer100g = value;
        }

        public decimal? CarbohydratesPer100g // product carbohydrates per 100g
        {
            get => _carbohydratesPer100g;
            set => _carbohydratesPer100g = value;
        }

        public bool AreMainWindowEventsSubscribed { get; set; } // MainWindow events subscription state

        // constructor
        public ProductViewModel()
        {
            InitializeComponent();

            ConfigureMarketIconOverlay();

            // set round region for cart button
            SetCartButtonRoundRegion();
        }

        // refresh discount badge and old price display
        private void RefreshDiscountDisplay()
        {
            bool shouldShowDiscount = IsDiscountActive && DiscountPercent > 0;

            labelDiscountBadge.Visible = false;
            labelOldPrice.Visible = false;

            labelOldPrice.Visible = shouldShowDiscount;
            labelDiscountBadge.Visible = shouldShowDiscount;

            labelPrice.ForeColor = shouldShowDiscount ? Color.FromArgb(220, 53, 69) : Color.Black;
            labelPrice.Font = shouldShowDiscount 
                ? new Font(labelPrice.Font.FontFamily, labelPrice.Font.Size, FontStyle.Bold)
                : new Font(labelPrice.Font.FontFamily, labelPrice.Font.Size, FontStyle.Regular);

            if (!shouldShowDiscount)
                return;

            labelOldPrice.Text = $"{OldPrice:0.00} ₴";

            string discountEndText = DiscountEndDate.HasValue
                ? $"to {DiscountEndDate.Value:dd.MM}" : "limited";

            labelDiscountBadge.Text = $"-{DiscountPercent:0}%\n{discountEndText}";

            labelOldPrice.Visible = true;
            labelDiscountBadge.Visible = true;

            labelOldPrice.Invalidate();
            labelDiscountBadge.Invalidate();
        }

        // refresh product package size display
        private void RefreshPackageSizeDisplay() => labelPackageSize.Text = GetPackageSizeText();

        // get formatted package size text
        private string GetPackageSizeText()
        {
            if (PackageSize <= 0)
                return string.Empty;

            string unitText = GetProductUnitText(Unit);

            if (string.IsNullOrWhiteSpace(unitText))
                return $"{PackageSize:0.##}";

            return $"{PackageSize:0.##} {unitText}";
        }

        // get short product unit text
        private string GetProductUnitText(ProductUnit unit)
        {
            string unitName = unit.ToString().ToLowerInvariant();

            if (unitName.Contains("piece") || unitName == "pc")
                return "pc";
            if (unitName.Contains("kilogram") || unitName == "kg")
                return "kg";
            if (unitName.Contains("gram") || unitName == "g")
                return "g";
            if (unitName.Contains("milliliter") || unitName == "ml")
                return "ml";
            if (unitName.Contains("liter") || unitName == "l")
                return "l";
            if (unitName.Contains("pack"))
                return "pack";
            if (unitName.Contains("bottle"))
                return "bottle";
            if (unitName.Contains("box"))
                return "box";

            return unit.ToString();
        }

        // configure market icon as transparent overlay over product image
        private void ConfigureMarketIconOverlay()
        {
            pictureBoxMarketIcon.Parent = pictureBoxProductImage;

            pictureBoxMarketIcon.BackColor = Color.Transparent;
            pictureBoxMarketIcon.SizeMode = PictureBoxSizeMode.Zoom;

            PositionMarketIconOverProductImage();

            pictureBoxMarketIcon.BringToFront();
        }

        // place market icon inside product image area
        private void PositionMarketIconOverProductImage()
        {
            int marginX = -13;
            int marginY = -9;

            pictureBoxMarketIcon.Location = new Point(
                pictureBoxProductImage.Width - pictureBoxMarketIcon.Width - marginX, marginY);
        }

        // draw old price strike line in the center
        private void LabelOldPrice_Paint(object sender, PaintEventArgs e)
        {
            if (!labelOldPrice.Visible)
                return;

            int lineY = labelOldPrice.Height / 2 + 1;

            int textWidth = TextRenderer.MeasureText(labelOldPrice.Text, labelOldPrice.Font).Width;

            using Pen pen = new Pen(labelOldPrice.ForeColor, 1.75f);
            e.Graphics.DrawLine(pen, 0, lineY, textWidth, lineY);
        }

        // update cart button region on resize
        private void IconButtonCart_Resize(object sender, EventArgs e) => SetCartButtonRoundRegion();

        // set round region for cart button
        private void SetCartButtonRoundRegion()
        {
            if (iconButtonCart.Width <= 0 || iconButtonCart.Height <= 0)
                return;

            using GraphicsPath graphicsPath = new GraphicsPath();
            graphicsPath.AddEllipse(0, 0, iconButtonCart.Width - 1, iconButtonCart.Height - 1);

            iconButtonCart.Region = new Region(graphicsPath);
        }

        // handle cart button click
        private void IconButtonCart_Click(object sender, EventArgs e) => 
            OnProductToCartClick?.Invoke(this, EventArgs.Empty);

        // handle product details click
        private void ProductDetails_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            OnProductDetailsClick?.Invoke(this, EventArgs.Empty);
        }

        // draw cart button border
        private void IconButtonCart_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Color borderColor = Color.FromArgb(100, 100, 100);

            using Pen borderPen = new Pen(borderColor, 1);
            Rectangle borderRectangle = new Rectangle(1, 1,
                iconButtonCart.Width - 3, iconButtonCart.Height - 3);

            e.Graphics.DrawEllipse(borderPen, borderRectangle);
        }
    }
}
