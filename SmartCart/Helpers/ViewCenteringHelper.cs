using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartCart.Helpers
{
    public static class ViewCenteringHelper
    {
        // center fixed content inside non-scrollable container
        public static void CenterFixedContent(Control container, Control content,
            int horizontalMargin = 20, int verticalMargin = 20, int topLift = 0)
        {
            if (container == null || content == null)
                return;

            if (container.IsDisposed || content.IsDisposed)
                return;

            if (container.ClientSize.Width <= 0 || container.ClientSize.Height <= 0)
                return;

            // calculate centered content position
            int x = (container.ClientSize.Width - content.Width) / 2;
            int y = (container.ClientSize.Height - content.Height) / 2 - topLift;

            // keep minimum margins
            x = Math.Max(horizontalMargin, x);
            y = Math.Max(verticalMargin, y);

            // move content to calculated position
            content.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            content.Location = new Point(x, y);
        }

        // center content inside scrollable container, but keep only vertical scrolling
        public static void CenterScrollableContent(ScrollableControl container, Control content,
            int horizontalMargin = 20, int topMargin = 20, int bottomMargin = 20)
        {
            if (container == null || content == null)
                return;

            if (container.IsDisposed || content.IsDisposed)
                return;

            if (container.ClientSize.Width <= 0 || container.ClientSize.Height <= 0)
                return;

            container.SuspendLayout();
            try
            {
                // fully reset old scroll state before calculating new content position
                container.AutoScroll = false;
                container.AutoScrollMinSize = Size.Empty;
                container.AutoScrollPosition = Point.Empty;

                content.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                Size clientSize = container.ClientSize;

                // always reserve vertical scrollbar width to prevent horizontal one flickering
                int availableWidth = container.ClientSize.Width - SystemInformation.VerticalScrollBarWidth;

                availableWidth = Math.Max(0, availableWidth);

                // check if content fits with margins
                bool contentFitsHorizontally = content.Width + horizontalMargin * 2 <= availableWidth;
                bool contentFitsVertically =
                    content.Height + topMargin + bottomMargin <= container.ClientSize.Height;

                // center content if it fits, otherwise keep margin
                int x = contentFitsHorizontally
                    ? (availableWidth - content.Width) / 2 : horizontalMargin;
                int y = contentFitsVertically
                    ? (container.ClientSize.Height - content.Height) / 2 : topMargin;

                // keep minimum margins
                x = Math.Max(horizontalMargin, x);
                y = Math.Max(topMargin, y);

                // move content to calculated position
                content.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                content.Location = new Point(x, y);

                // Re-enable vertical scrolling after content was placed.
                container.AutoScroll = true;

                // width is 0 to not request horizontal scrolling manually
                container.AutoScrollMinSize = new Size(0, content.Height + y + bottomMargin);

                // reset scroll position
                container.AutoScrollPosition = Point.Empty;
            }
            finally { container.ResumeLayout(true); }
        }
    }
}
