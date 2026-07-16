using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SmartCart
{
    public partial class MainWindow
    {
        // center a MessageBox over its parent

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hWnd, ref Rectangle lpRect);

        [DllImport("user32.dll")]
        private static extern int MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);

        protected override void WndProc(ref Message m)
        {
            // WM_ACTIVATE main window being deactivated, center the child window
            if (m.Msg == 6 && (int)m.WParam == 0)
                CenterWindow(this.Handle, m.LParam);

            base.WndProc(ref m);
        }

        private static void CenterWindow(IntPtr hParentWnd, IntPtr hChildWnd)
        {
            Rectangle rect = new Rectangle(0, 0, 0, 0);

            GetWindowRect(hChildWnd, ref rect);
            int width = rect.Width - rect.X;
            int height = rect.Height - rect.Y;

            GetWindowRect(hParentWnd, ref rect);
            int xCenter = rect.X + ((rect.Width - rect.X) / 2);
            int yCenter = rect.Y + ((rect.Height - rect.Y) / 2);

            int xWnd = xCenter - (width / 2);
            if (xWnd < 0)
                xWnd = 0;

            int yWnd = yCenter - (height / 2);
            if (yWnd < 0)
                yWnd = 0;

            MoveWindow(hChildWnd, xWnd, yWnd, width, height, false);
        }
    }
}
