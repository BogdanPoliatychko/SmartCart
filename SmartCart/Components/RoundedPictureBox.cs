using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SmartCart.Controls
{
    public partial class RoundedPictureBox : PictureBox
    {
        // initialize rounded picture box settings
        public RoundedPictureBox()
        {
            // enable custom painting and reduce flickering
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            
            // enable double buffering
            DoubleBuffered = true;

            UpdateStyles();
        }

        // paint rounded picture box with smooth edges
        protected override void OnPaint(PaintEventArgs pe)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, Width, Height);
            Region = new Region(path);

            pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            base.OnPaint(pe);
        }
    }
}
