using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SmartCart.Components
{
    public class BorderlessComboBox : ComboBox
    {
        private PictureBox pictureBoxArrow; // custom dropdown arrow picture box

        private const int WM_PAINT = 0x000F; // paint window message
        private const int WM_NCPAINT = 0x0085; // non-client area paint message

        private const double arrowImageSizeFactor = 0.95; // arrow image size relative to ComboBox height
        private const int arrowImageRightOffset = 3; // arrow image right offset

        // check if control is currently used inside Visual Studio designer
        private bool IsInDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime ||
            Site?.DesignMode == true;

        private const int dropDownItemHeight = 32; // normal dropdown item height
        private const int separatorItemHeight = 25; // separator item height

        // dropdown item hover background color
        private static readonly Color DropDownItemHoverBackColor = Color.FromArgb(235, 235, 235); 
        private static readonly Color DropDownItemHoverForeColor = Color.Black; // dropdown item hover text color

        // constructor
        public BorderlessComboBox() : base()
        {
            FlatStyle = FlatStyle.Flat;
            DropDownStyle = ComboBoxStyle.DropDownList;
            DrawMode = DrawMode.OwnerDrawVariable;
            ItemHeight = dropDownItemHeight;
            Cursor = Cursors.Hand;

            // redraw control on resize and reduce flickering
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
        }

        // create custom arrow after control is created
        protected override void OnCreateControl()
        {
            base.OnCreateControl();

            if (IsInDesignMode)
                return;

            CreateArrowPictureBox();
            UpdateArrowPictureBoxPosition();
        }

        // recreate custom arrow when parent changes
        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);

            if (IsInDesignMode)
            {
                RemoveArrowPictureBox();
                return;
            }

            CreateArrowPictureBox();
            UpdateArrowPictureBoxPosition();
        }

        // update custom arrow position when ComboBox location changes
        protected override void OnLocationChanged(EventArgs e)
        {
            base.OnLocationChanged(e);

            UpdateArrowPictureBoxPosition();
        }

        // update custom arrow size and position when ComboBox size changes
        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);

            UpdateArrowPictureBoxPosition();
            Invalidate();
        }

        // update custom arrow visibility when ComboBox visibility changes
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (pictureBoxArrow != null)
                pictureBoxArrow.Visible = Visible;
        }

        // update custom arrow enabled state when ComboBox enabled state changes
        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);

            if (pictureBoxArrow != null)
                pictureBoxArrow.Enabled = Enabled;

            Invalidate();
        }

        // draw ComboBox item manually
        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Bounds.Width <= 0 || e.Bounds.Height <= 0)
                return;

            bool isComboBoxEdit =
                (e.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit;

            string itemText = e.Index >= 0 ? GetItemText(Items[e.Index]) : Text;

            if (!isComboBoxEdit && IsSeparatorItemText(itemText))
            {
                using (SolidBrush backgroundBrush = new SolidBrush(BackColor))
                    e.Graphics.FillRectangle(backgroundBrush, e.Bounds);

                int lineHeight = 2;
                int lineY = e.Bounds.Top + (e.Bounds.Height - lineHeight) / 2;

                Rectangle lineRectangle = new Rectangle(e.Bounds.Left + 10, lineY,
                    e.Bounds.Width - 20, lineHeight);

                using SolidBrush lineBrush = new SolidBrush(Color.FromArgb(195, 195, 195));
                e.Graphics.FillRectangle(lineBrush, lineRectangle);

                return;
            }

            bool isDropDownItemSelected = !isComboBoxEdit &&
                (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            Color backgroundColor = isDropDownItemSelected ? DropDownItemHoverBackColor : BackColor;

            Color textColor = isDropDownItemSelected ? DropDownItemHoverForeColor : Enabled 
                ? ForeColor : SystemColors.GrayText;

            using (SolidBrush backgroundBrush = new SolidBrush(backgroundColor))
                e.Graphics.FillRectangle(backgroundBrush, e.Bounds);

            Rectangle textBounds = new Rectangle(e.Bounds.X + 6, e.Bounds.Y,
                e.Bounds.Width - 12, e.Bounds.Height);

            TextRenderer.DrawText(e.Graphics, itemText, Font, textBounds, textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | 
                TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }

        // check if ComboBox item text is separator
        private bool IsSeparatorItemText(string itemText)
        {
            if (string.IsNullOrWhiteSpace(itemText))
                return false;

            string trimmedText = itemText.Trim();

            if (trimmedText.Length < 3)
                return false;

            foreach (char character in trimmedText)
            {
                if (character != '-' && character != '─' &&
                    character != '—' && character != '━')
                    return false;
            }

            return true;
        }

        // dispose custom arrow resources
        protected override void Dispose(bool disposing)
        {
            if (disposing)
                RemoveArrowPictureBox();

            base.Dispose(disposing);
        }

        // remove custom arrow picture box
        private void RemoveArrowPictureBox()
        {
            if (pictureBoxArrow == null)
                return;

            pictureBoxArrow.Paint -= PictureBoxArrow_Paint;
            pictureBoxArrow.MouseDown -= PictureBoxArrow_MouseDown;

            pictureBoxArrow.Parent?.Controls.Remove(pictureBoxArrow);

            pictureBoxArrow.Dispose();
            pictureBoxArrow = null;
        }

        // create custom arrow picture box
        private void CreateArrowPictureBox()
        {
            if (IsInDesignMode || Parent == null)
                return;

            if (pictureBoxArrow != null && pictureBoxArrow.Parent == Parent)
                return;

            // remove old arrow if it exists
            RemoveArrowPictureBox();

            // create new arrow picture box
            pictureBoxArrow = new PictureBox()
            {
                Image = null,
                BackColor = BackColor,
                Visible = Visible,
                Enabled = Enabled,
                Cursor = Cursors.Hand
            };

            pictureBoxArrow.Paint += PictureBoxArrow_Paint;
            pictureBoxArrow.MouseDown += PictureBoxArrow_MouseDown;

            Parent.Controls.Add(pictureBoxArrow);
            pictureBoxArrow.BringToFront();
        }

        // measure ComboBox item height
        protected override void OnMeasureItem(MeasureItemEventArgs e)
        {
            if (e.Index < 0)
            {
                base.OnMeasureItem(e);
                return;
            }

            string itemText = GetItemText(Items[e.Index]);

            if (IsSeparatorItemText(itemText))
            {
                e.ItemHeight = separatorItemHeight;
                return;
            }

            e.ItemHeight = dropDownItemHeight;
        }

        // paint custom dropdown arrow
        private void PictureBoxArrow_Paint(object sender, PaintEventArgs e)
        {
            if (pictureBoxArrow == null)
                return;

            e.Graphics.Clear(BackColor);

            int arrowSize = (int)(Height * arrowImageSizeFactor);

            int arrowX = pictureBoxArrow.Width - arrowSize - arrowImageRightOffset;
            int arrowY = pictureBoxArrow.Height - arrowSize;

            // draw arrow image
            e.Graphics.DrawImage(Properties.Resources.arrow_down, arrowX, arrowY, arrowSize, arrowSize);
        }

        // update custom arrow picture box position and size
        private void UpdateArrowPictureBoxPosition()
        {
            if (IsInDesignMode)
                return;

            if (pictureBoxArrow == null || Parent == null)
                return;

            int arrowAreaWidth = Height;

            pictureBoxArrow.Size = new Size(arrowAreaWidth, Height);

            // place arrow on the right side of ComboBox
            pictureBoxArrow.Location = new Point(Left + Width - arrowAreaWidth - 1, Top);

            pictureBoxArrow.BackColor = BackColor;
            pictureBoxArrow.BringToFront();
            pictureBoxArrow.Invalidate();
        }

        // refresh custom ComboBox visual layout
        public void RefreshVisualLayout()
        {
            UpdateArrowPictureBoxPosition();

            Invalidate();

            pictureBoxArrow?.Invalidate();
        }

        // open ComboBox dropdown after arrow click
        private void PictureBoxArrow_MouseDown(object sender, MouseEventArgs e)
        {
            if (!Enabled)
                return;

            Focus();
            DroppedDown = true;
        }

        // process window messages
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (IsInDesignMode)
                return;

            // hide native ComboBox border after repaint or mouse state changes
            if (m.Msg == WM_PAINT || m.Msg == WM_NCPAINT)
                DrawBorder();
        }

        // draw combobox border
        private void DrawBorder()
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            using Graphics graphics = Graphics.FromHwnd(Handle);
            Rectangle borderRectangle = new Rectangle(0, 0, Width - 1, Height - 1);

            ControlPaint.DrawBorder(graphics, borderRectangle, BackColor, ButtonBorderStyle.Solid);
        }
    }
}
