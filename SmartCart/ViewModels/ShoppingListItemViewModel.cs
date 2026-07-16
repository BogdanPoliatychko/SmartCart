using SmartCart.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SmartCart.ViewModels
{
    public partial class ShoppingListItemViewModel : UserControl
    {
        public event EventHandler OnProductQuantityChange; // event for product quantity change
        public event EventHandler OnProductRemove; // event for product remove

        public int prevProductQuantity; // previous valid product quantity
        public int textBoxQuantityCaretIndex; // quantity textbox caret index

        private bool isQuantityChangingProgrammatically; // is quantity changed from code
        private bool isProductControlsAligning; // is product controls alignment running

        private const int priceLabelWidth = 145; // price label fixed width
        private const int totalPriceLabelWidth = 160; // total price label fixed width
        private const int totalPriceRightMargin = 34; // total price label right margin
        private const int discountBadgeHeight = 26; // discount badge fixed height
        private const int oldPriceLabelHeight = 22; // old price label fixed height
        private const int infoLabelsRightMargin = 32; // info labels right margin
        private const int marketIconRightOverlap = 6; // market icon right overlap
        private const int marketIconTopOffset = -3; // market icon top offset

        private const double priceColumnCenterRatio = 0.54; // price column center position ratio
        private const double quantityColumnCenterRatio = 0.76; // quantity column center position ratio

        private decimal _price; // product price
        private decimal _totalPrice; // product total price
        private readonly ToolTip marketToolTip = new ToolTip(); // product market name image tooltip
        private string _marketName = string.Empty; // product market name
        private Categories _category; // product category
        private decimal _packageSize; // product package size
        private ProductUnit _unit; // product measurement unit
        private int? _caloriesPer100g; // product calories per 100g
        private decimal? _proteinsPer100g; // product proteins per 100g
        private decimal? _fatsPer100g; // product fats per 100g
        private decimal? _carbohydratesPer100g; // product carbohydrates per 100g
        private decimal _oldPrice; // product old price before discount
        private decimal _discountPercent; // product discount percent
        private bool _isDiscountActive; // is product discount active
        private DateTime? _discountEndDate; // product discount end date

        public string ProductID { get; set; } // product ID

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

                RefreshMetaInfoDisplay();

                marketToolTip.SetToolTip(pictureBoxMarketIcon, _marketName);
            }
        }

        public string Title // product title
        {
            get => labelTitle.Text.Trim();
            set
            {
                labelTitle.Text = value;

                // align controls after price text change
                AlignProductControls();
            }
        }

        public decimal Price // product price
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

                RefreshDiscountDisplay();

                // align controls after price text change
                AlignProductControls();
            }
        }

        public decimal TotalPrice // product total price
        {
            get
            {
                // remove currency symbols from price text
                string totalPriceText = labelTotalPrice.Text
                    .Replace("₴", "").Replace("$", "").Replace("€", "").Trim();

                decimal.TryParse(totalPriceText, out decimal totalPrice);

                return totalPrice;
            }
            set
            {
                _totalPrice = value;
                labelTotalPrice.Text = $"{_totalPrice:0.00} ₴";

                // align total price label to the right edge
                AlignTotalPriceLabel();
            }
        }

        public int Quantity // product quantity
        {
            get
            {
                // try to convert quantity text to number
                if (int.TryParse(textBoxQuantity.Text, out int quantity))
                    return quantity;

                return 1;
            }
            set
            {
                isQuantityChangingProgrammatically = true;

                // limit minimum quantity
                if (value < 1)
                    value = 1;

                // limit maximum quantity
                if (value > 99)
                    value = 99;

                textBoxQuantity.Text = value.ToString();
                isQuantityChangingProgrammatically = false;
            }
        }

        public Categories Category // product category
        {
            get => _category;
            set
            {
                _category = value;
                RefreshMetaInfoDisplay();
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

        public ProductUnit Unit // product measurement unit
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
            set
            {
                _caloriesPer100g = value;

                RefreshPackageSizeDisplay();
                RefreshNutritionDisplay();
            }
        }

        public decimal? ProteinsPer100g // product proteins per 100g
        {
            get => _proteinsPer100g;
            set
            {
                _proteinsPer100g = value;
                RefreshNutritionDisplay();
            }
        }

        public decimal? FatsPer100g // product fats per 100g
        {
            get => _fatsPer100g;
            set
            {
                _fatsPer100g = value;
                RefreshNutritionDisplay();
            }
        }

        public decimal? CarbohydratesPer100g // product carbohydrates per 100g
        {
            get => _carbohydratesPer100g;
            set
            {
                _carbohydratesPer100g = value;
                RefreshNutritionDisplay();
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
                RefreshDiscountDisplay();
            }
        }

        // constructor
        public ShoppingListItemViewModel()
        {
            InitializeComponent();

            // configure market icon as transparent overlay over product image
            ConfigureMarketIconOverlay();

            // position market icon in the top-right corner of product preview image
            PositionMarketIcon();

            // resize title label to fit space before price label
            ConfigureTitleLabelLayout();
        }

        // get panelProduct width
        public int GetPanelProductWidth()
        {
            return panelProduct.Width;
        }

        // position market icon in the top-right corner of product preview image
        private void PositionMarketIcon()
        {
            if (pictureBoxMarketIcon == null || pictureBoxProductImage == null)
                return;

            pictureBoxMarketIcon.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            Point targetLocation = new Point(
                pictureBoxProductImage.Right - pictureBoxMarketIcon.Width + marketIconRightOverlap,
                pictureBoxProductImage.Top + marketIconTopOffset);

            if (pictureBoxMarketIcon.Location != targetLocation)
                pictureBoxMarketIcon.Location = targetLocation;

            pictureBoxMarketIcon.BringToFront();
        }

        // configure market icon as transparent overlay over product image
        private void ConfigureMarketIconOverlay()
        {
            pictureBoxMarketIcon.Parent = pictureBoxProductImage;

            pictureBoxMarketIcon.BackColor = Color.Transparent;
            pictureBoxMarketIcon.SizeMode = PictureBoxSizeMode.Zoom;

            pictureBoxMarketIcon.BringToFront();
        }

        // update total price and notify parent view
        private void NotifyQuantityChanged()
        {
            TotalPrice = Price * Quantity;
            OnProductQuantityChange?.Invoke(this, EventArgs.Empty);
        }

        // increase the amount of product
        private void IconButtonPlus_Click(object sender, EventArgs e)
        {
            if (Quantity >= 99)
                return;

            Quantity++;

            NotifyQuantityChanged();
        }

        // reduce the amount of product
        private void IconButtonMinus_Click(object sender, EventArgs e)
        {
            if (Quantity <= 1)
            {
                DialogResult dialogResult = MessageBox.Show(
                    $"Are you sure you want to remove product\n" +
                    $"\"{Title}\" from shopping list?",
                    "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult != DialogResult.Yes)
                    return;

                OnProductRemove?.Invoke(this, EventArgs.Empty);
                return;
            }

            Quantity--;

            NotifyQuantityChanged();
        }

        // allow input only numbers
        private void TextBoxQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            prevProductQuantity = Quantity;
            textBoxQuantityCaretIndex = textBoxQuantity.SelectionStart;

            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        // on text box quantity number changed
        private void TextBoxQuantity_TextChanged(object sender, EventArgs e)
        {
            if (isQuantityChangingProgrammatically)
                return;

            // remove the ability to clear textbox
            if (string.IsNullOrWhiteSpace(textBoxQuantity.Text))
            {
                Quantity = prevProductQuantity > 0 ? prevProductQuantity : 1;

                textBoxQuantity.Focus();
                textBoxQuantity.Select(textBoxQuantityCaretIndex, 0);

                return;
            }

            // check if quantity text can be converted to number
            if (!int.TryParse(textBoxQuantity.Text, out int inputProductQuantity))
            {
                Quantity = prevProductQuantity > 0 ? prevProductQuantity : 1;
                return;
            }

            // ask user to confirm product removal if quantity is 0
            if (inputProductQuantity == 0)
            {
                DialogResult dialogResult = MessageBox.Show(
                    $"Are you sure you want to remove product\n" +
                    $"\"{Title}\" from shopping list?",
                    "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                // remove product from shopping list if user confirmed
                if (dialogResult == DialogResult.Yes)
                {
                    OnProductRemove?.Invoke(this, EventArgs.Empty);
                    return;
                }

                Quantity = prevProductQuantity > 0 ? prevProductQuantity : 1;
                return;
            }

            // cancel input if number is out of 0-99 range
            if (inputProductQuantity > 99)
            {
                Quantity = prevProductQuantity > 0 ? prevProductQuantity : 99;

                textBoxQuantity.Focus();
                textBoxQuantity.Select(textBoxQuantityCaretIndex, 0);

                return;
            }

            // remove zero at start of number
            if (textBoxQuantity.Text.Count() >= 2 &&
                textBoxQuantity.Text.FirstOrDefault() == '0')
            {
                textBoxQuantity.Text = textBoxQuantity.Text.Substring(1);

                textBoxQuantity.Focus();
                textBoxQuantity.Select(textBoxQuantityCaretIndex, 0);

                return;
            }

            NotifyQuantityChanged();
        }

        // centralize controls inside panelProduct
        private void PanelProduct_Layout(object sender, LayoutEventArgs e)
        {
            AlignProductControls();
        }

        // align price and quantity controls
        private void AlignProductControls()
        {
            if (isProductControlsAligning)
                return;

            try
            {
                isProductControlsAligning = true;

                labelPrice.AutoSize = false;
                labelPrice.Width = priceLabelWidth;
                labelPrice.TextAlign = ContentAlignment.MiddleRight;

                int priceColumnCenterX = (int)(panelProduct.Width * priceColumnCenterRatio);
                int quantityColumnCenterX = (int)(panelProduct.Width * quantityColumnCenterRatio);

                // set price location
                Point targetPriceLocation = new Point(
                    priceColumnCenterX - labelPrice.Width / 2,
                    (panelProduct.Height - labelPrice.Height) / 2);

                // set quantity location
                Point targetQuantityLocation = new Point(
                    quantityColumnCenterX - panelQuantity.Width / 2,
                    (panelProduct.Height - panelQuantity.Height) / 2);

                if (labelPrice.Location != targetPriceLocation)
                    labelPrice.Location = targetPriceLocation;

                if (panelQuantity.Location != targetQuantityLocation)
                    panelQuantity.Location = targetQuantityLocation;

                FitProductInfoLabelsWidthToPrice();
                AlignDiscountLabelsToPrice();
                AlignTotalPriceLabel();
            }
            finally { isProductControlsAligning = false; }
        }

        // resize product info labels to fit space before price label
        private void FitProductInfoLabelsWidthToPrice()
        {
            const int minInfoWidth = 80;

            int newWidth = labelPrice.Left - labelTitle.Left - infoLabelsRightMargin;
            int safeWidth = Math.Max(minInfoWidth, newWidth);

            labelTitle.Width = safeWidth;
            labelMetaInfo.Width = safeWidth;
            labelPackageSize.Width = safeWidth;
            labelNutrition.Width = safeWidth;
        }

        // align discount badge and old price relative to current price
        private void AlignDiscountLabelsToPrice()
        {
            labelDiscountBadge.AutoSize = false;
            labelOldPrice.AutoSize = false;

            int priceTextWidth = GetTextWidth(labelPrice.Text, labelPrice.Font);

            if (priceTextWidth <= 0)
                return;

            // labelPrice is right-aligned so actual price text is near right side of labelPrice
            int priceTextLeft = labelPrice.Right - priceTextWidth;
            int priceTextCenterX = priceTextLeft + priceTextWidth / 2;

            int oldPriceTextWidth = GetTextWidth(labelOldPrice.Text, labelOldPrice.Font);
            int oldPriceWidth = Math.Max(oldPriceTextWidth + 8, 55);

            int discountBadgeTextWidth = GetTextWidth(labelDiscountBadge.Text, labelDiscountBadge.Font);
            int discountBadgeWidth = Math.Max(discountBadgeTextWidth + 9, 52);

            labelOldPrice.Size = new Size(oldPriceWidth, oldPriceLabelHeight);
            labelDiscountBadge.Size = new Size(discountBadgeWidth, discountBadgeHeight);

            labelOldPrice.TextAlign = ContentAlignment.MiddleCenter;
            labelDiscountBadge.TextAlign = ContentAlignment.MiddleCenter;

            int oldPriceTop = Math.Max(8, labelPrice.Top - labelOldPrice.Height - 2);
            int discountBadgeTop = Math.Max(8, oldPriceTop - labelDiscountBadge.Height - 4);

            Point oldPriceLocation = new Point(priceTextCenterX - labelOldPrice.Width / 2, oldPriceTop);
            Point discountBadgeLocation = new Point(priceTextCenterX - labelDiscountBadge.Width / 2,
                discountBadgeTop);

            if (labelOldPrice.Location != oldPriceLocation)
                labelOldPrice.Location = oldPriceLocation;

            if (labelDiscountBadge.Location != discountBadgeLocation)
                labelDiscountBadge.Location = discountBadgeLocation;
        }

        // get text width without extra label padding
        private int GetTextWidth(string text, Font font)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;

            return TextRenderer.MeasureText(text, font, new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width;
        }

        // configure title label layout
        private void ConfigureTitleLabelLayout() => labelTitle.MaximumSize = Size.Empty;

        // align total price label to the right edge
        private void AlignTotalPriceLabel()
        {
            labelTotalPrice.AutoSize = false;
            labelTotalPrice.Width = totalPriceLabelWidth;
            labelTotalPrice.TextAlign = ContentAlignment.MiddleRight;

            Point targetLocation = new Point(
                Width - labelTotalPrice.Width - totalPriceRightMargin,
                labelTotalPrice.Location.Y);

            if (labelTotalPrice.Location != targetLocation)
                labelTotalPrice.Location = targetLocation;
        }

        // refresh market and category display
        private void RefreshMetaInfoDisplay()
        {
            string marketText = string.IsNullOrWhiteSpace(MarketName)
                ? "Unknown market" : MarketName;

            labelMetaInfo.Text = $"{marketText} · {Category}";
        }

        // refresh package size display
        private void RefreshPackageSizeDisplay() => 
            labelPackageSize.Text = GetPackageSizeWithCaloriesText();

        // get package size with total calories text
        private string GetPackageSizeWithCaloriesText()
        {
            string packageSizeText = GetPackageSizeText();

            if (string.IsNullOrWhiteSpace(packageSizeText))
                return string.Empty;

            int? totalCalories = GetTotalPackageCalories();

            if (!totalCalories.HasValue)
                return packageSizeText;

            char caloriesSeparator = IsApproximateCaloriesCalculation() ? '≈' : '·';

            return $"{packageSizeText} {caloriesSeparator} {totalCalories.Value} kcal";
        }

        // check if calories calculation is approximate
        private bool IsApproximateCaloriesCalculation()
        {
            string unitName = Unit.ToString().ToLowerInvariant();

            return unitName.Contains("milliliter") || unitName == "ml" ||
                   unitName.Contains("liter") || unitName == "l";
        }

        // get total package calories
        private int? GetTotalPackageCalories()
        {
            if (!CaloriesPer100g.HasValue || CaloriesPer100g.Value <= 0)
                return null;

            decimal? packageWeightInGrams = GetPackageWeightInGrams();

            if (!packageWeightInGrams.HasValue || packageWeightInGrams.Value <= 0)
                return null;

            decimal totalCalories = CaloriesPer100g.Value * packageWeightInGrams.Value / 100m;

            return (int)Math.Round(totalCalories, MidpointRounding.AwayFromZero);
        }

        // get package weight in grams for calories calculation
        private decimal? GetPackageWeightInGrams()
        {
            if (PackageSize <= 0)
                return null;

            string unitName = Unit.ToString().ToLowerInvariant();

            if (unitName.Contains("kilogram") || unitName == "kg")
                return PackageSize * 1000m;

            if (unitName.Contains("gram") || unitName == "g")
                return PackageSize;

            if (unitName.Contains("milliliter") || unitName == "ml")
                return PackageSize;

            if (unitName.Contains("liter") || unitName == "l")
                return PackageSize * 1000m;

            return null;
        }

        // refresh nutrition display
        private void RefreshNutritionDisplay()
        {
            bool hasNutritionInfo = CaloriesPer100g > 0 || ProteinsPer100g > 0 
                || FatsPer100g > 0 || CarbohydratesPer100g > 0;

            labelNutrition.Visible = hasNutritionInfo;

            if (!hasNutritionInfo)
                return;

            // create nutrition text parts
            List<string> nutritionParts = new List<string>();

            // add calories info
            if (CaloriesPer100g > 0)
                nutritionParts.Add($"100g: {CaloriesPer100g} kcal");

            // add proteins info
            if (ProteinsPer100g > 0)
                nutritionParts.Add($"P {ProteinsPer100g:0.#}g");

            // add fats info
            if (FatsPer100g > 0)
                nutritionParts.Add($"F {FatsPer100g:0.#}g");

            // add carbohydrates info
            if (CarbohydratesPer100g > 0)
                nutritionParts.Add($"C {CarbohydratesPer100g:0.#}g");

            // show nutrition info
            labelNutrition.Text = string.Join(" · ", nutritionParts);
            labelNutrition.Visible = true;
        }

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

        // refresh discount badge and old price display
        private void RefreshDiscountDisplay()
        {
            bool shouldShowDiscount = IsDiscountActive && DiscountPercent > 0;

            labelDiscountBadge.Visible = shouldShowDiscount;
            labelOldPrice.Visible = shouldShowDiscount;

            labelPrice.ForeColor = shouldShowDiscount ? Color.FromArgb(220, 53, 69) : Color.Black;

            labelPrice.Font = shouldShowDiscount
                ? new Font(labelPrice.Font.FontFamily, labelPrice.Font.Size, FontStyle.Bold)
                : new Font(labelPrice.Font.FontFamily, labelPrice.Font.Size, FontStyle.Regular);

            if (shouldShowDiscount)
            {
                labelDiscountBadge.Text = $"-{DiscountPercent:0}%";
                labelOldPrice.Text = $"{OldPrice:0.##} ₴";
            }

            AlignDiscountLabelsToPrice();

            labelOldPrice.Invalidate();
        }

        // draw old price strike line in the center
        private void LabelOldPrice_Paint(object sender, PaintEventArgs e)
        {
            if (!labelOldPrice.Visible)
                return;

            int lineY = labelOldPrice.Height / 2 + 1;

            int textWidth = GetTextWidth(labelOldPrice.Text, labelOldPrice.Font);

            int lineStartX = Math.Max(0, (labelOldPrice.Width - textWidth) / 2);
            int lineEndX = lineStartX + textWidth;

            using Pen pen = new Pen(labelOldPrice.ForeColor, 1.75f);
            e.Graphics.DrawLine(pen, lineStartX, lineY, lineEndX, lineY);
        }
    }
}
