using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartCart.Controls
{
    public class BorderlessDateTimePicker : DateTimePicker
    {
        private bool isCalendarOpening; // is dropdown calendar opening

        // default constructor
        public BorderlessDateTimePicker() : base()
        {
            // enable custom painting and reduce flickering
            SetStyle(ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer, true);

            Cursor = Cursors.Hand;
        }

        // paint custom DateTimePicker appearance
        protected override void OnPaint(PaintEventArgs e)
        {
            // draw selected date text
            using (SolidBrush textBrush = new SolidBrush(Color.Black))
                e.Graphics.DrawString(Text, Font, textBrush, 0, 3);

            // calculate arrow image size
            int arrowSize = (int)(Height * 0.97);

            // calculate arrow image position
            int arrowX = Width - arrowSize - 5;
            int arrowY = Height - arrowSize;

            // draw dropdown arrow image
            e.Graphics.DrawImage(Properties.Resources.arrow_down,
                arrowX, arrowY,
                arrowSize, arrowSize
            );
        }

        // open dropdown calendar after mouse click
        protected override void OnMouseDown(MouseEventArgs e) => OpenDropDownCalendar();

        // repaint control after selected date changes
        protected override void OnValueChanged(EventArgs eventargs)
        {
            base.OnValueChanged(eventargs);

            Invalidate();
        }

        // open date picker dropdown calendar from outside
        public void OpenCalendar() => OpenDropDownCalendar();

        // open date picker dropdown calendar
        private void OpenDropDownCalendar()
        {
            if (!Enabled || IsDisposed)
                return;

            if (isCalendarOpening)
                return;

            try
            {
                isCalendarOpening = true;

                Focus();

                // open dropdown calendar after current UI event finishes
                BeginInvoke(new Action(() =>
                {
                    if (IsDisposed || !Enabled)
                        return;

                    SendKeys.SendWait("%{DOWN}");

                    isCalendarOpening = false;
                }));
            }
            catch { isCalendarOpening = false; }
        }
    }
}
