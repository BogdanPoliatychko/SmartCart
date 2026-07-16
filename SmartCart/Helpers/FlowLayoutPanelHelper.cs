using System;
using System.Linq;
using System.Windows.Forms;

namespace SmartCart.Helpers
{
    public static class FlowLayoutPanelHelper
    {
        // center fixed-size widgets inside FlowLayoutPanel
        public static void CenterWidgetsGrid(FlowLayoutPanel flowLayoutPanel)
        {
            if (flowLayoutPanel == null || flowLayoutPanel.IsDisposed)
                return;

            Control firstVisibleControl = flowLayoutPanel.Controls
                .Cast<Control>().FirstOrDefault(control => control.Visible);

            if (firstVisibleControl == null)
            {
                SetLeftPadding(flowLayoutPanel, 0);
                return;
            }

            int visibleControlsCount = flowLayoutPanel.Controls
                .Cast<Control>().Count(control => control.Visible);

            if (visibleControlsCount == 0)
            {
                SetLeftPadding(flowLayoutPanel, 0);
                return;
            }

            // calculate full item width with margins
            int itemFullWidth = firstVisibleControl.Width 
                + firstVisibleControl.Margin.Left + firstVisibleControl.Margin.Right;

            if (itemFullWidth <= 0)
                return;

            // reserve vertical scrollbar width to keep layout stable
            int availableWidth = flowLayoutPanel.ClientSize.Width 
                - SystemInformation.VerticalScrollBarWidth;

            if (availableWidth <= 0)
                return;

            // calculate how many columns can fit in one row
            int columnsCount = Math.Max(1, availableWidth / itemFullWidth);
            // limit columns count by visible controls count
            columnsCount = Math.Min(columnsCount, visibleControlsCount);

            // make sure that selected columns still fit after centering
            while (columnsCount > 1)
            {
                int rowWidth = columnsCount * itemFullWidth;
                int leftPadding = Math.Max(0, (availableWidth - rowWidth) / 2);

                if (leftPadding + rowWidth <= availableWidth)
                    break;

                columnsCount--;
            }

            // calculate row width
            int finalRowWidth = columnsCount * itemFullWidth;

            // calculate left padding to center widgets
            int finalLeftPadding = Math.Max(0, (availableWidth - finalRowWidth) / 2);

            SetLeftPadding(flowLayoutPanel, finalLeftPadding);
        }

        // queue centering after FlowLayoutPanel recalculates layout
        public static void CenterWidgetsGridAfterLayout(FlowLayoutPanel flowLayoutPanel)
        {
            if (flowLayoutPanel == null || flowLayoutPanel.IsDisposed)
                return;

            // center widgets immediately
            CenterWidgetsGrid(flowLayoutPanel);

            // wait for handle creation if FlowLayoutPanel handle is not created yet
            if (!flowLayoutPanel.IsHandleCreated)
            {
                flowLayoutPanel.HandleCreated -= FlowLayoutPanel_HandleCreated;
                flowLayoutPanel.HandleCreated += FlowLayoutPanel_HandleCreated;
                return;
            }

            // center widgets again after layout recalculation
            flowLayoutPanel.BeginInvoke(new Action(() =>
            {
                if (flowLayoutPanel.IsDisposed)
                    return;

                CenterWidgetsGrid(flowLayoutPanel);

                flowLayoutPanel.BeginInvoke(new Action(() =>
                {
                    if (flowLayoutPanel.IsDisposed)
                        return;

                    CenterWidgetsGrid(flowLayoutPanel);
                }));
            }));
        }

        // handle FlowLayoutPanel handle creation
        private static void FlowLayoutPanel_HandleCreated(object sender, EventArgs e)
        {
            // stop if sender is not FlowLayoutPanel or it is disposed
            if (!(sender is FlowLayoutPanel flowLayoutPanel) || flowLayoutPanel.IsDisposed)
                return;

            flowLayoutPanel.HandleCreated -= FlowLayoutPanel_HandleCreated;

            // center widgets after handle was created
            CenterWidgetsGridAfterLayout(flowLayoutPanel);
        }

        // set only left padding and remove other padding
        private static void SetLeftPadding(FlowLayoutPanel flowLayoutPanel, int leftPadding)
        {
            Padding targetPadding = new Padding(leftPadding, 0, 0, 0);

            if (flowLayoutPanel.Padding == targetPadding)
                return;

            flowLayoutPanel.Padding = targetPadding;
        }
    }
}
