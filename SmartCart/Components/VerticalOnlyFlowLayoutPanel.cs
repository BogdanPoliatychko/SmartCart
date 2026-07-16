using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SmartCart.Components
{
    public class VerticalOnlyFlowLayoutPanel : FlowLayoutPanel
    {
        private const int SB_HORZ = 0; // horizontal scrollbar identifier
        private const int WM_HSCROLL = 0x0114; // horizontal scroll Windows message
        private const int WM_MOUSEHWHEEL = 0x020E; // horizontal mouse wheel Windows message

        [DllImport("user32.dll")] 
        // show or hide control scrollbar
        private static extern bool ShowScrollBar(IntPtr hWnd, int wBar, bool bShow);

        // prevent horizontal autoscroll to focused child control
        protected override Point ScrollToControl(Control activeControl) =>
            new Point(0, DisplayRectangle.Y);

        // process window messages
        protected override void WndProc(ref Message m)
        {
            // block horizontal scrolling messages
            if (m.Msg == WM_HSCROLL || m.Msg == WM_MOUSEHWHEEL)
                return;

            base.WndProc(ref m);

            HideHorizontalScrollBar();
        }

        // handle control created
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            HideHorizontalScrollBar();
        }

        // handle size changed
        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);

            HideHorizontalScrollBar();
        }

        // handle layout
        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);

            HideHorizontalScrollBar();
        }

        // hide horizontal scrollbar
        public void HideHorizontalScrollBar()
        {
            if (!IsHandleCreated || IsDisposed)
                return;

            try
            {
                if (HorizontalScroll.Value != 0)
                    HorizontalScroll.Value = 0;

                HorizontalScroll.Enabled = false;

                ShowScrollBar(Handle, SB_HORZ, false);
            }
            catch { }
        }
    }
}
