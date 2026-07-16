using System.Drawing;

namespace SmartCart
{
    public partial class MainWindow
    {
        // show desktop message
        private void ShowDesktopMessage(string message)
        {
            labelDesktopMessage.Visible = true;
            labelDesktopMessage.Text = message;
            labelDesktopMessage.BringToFront();

            SentralizeDesktopMessage();
        }

        // hide desktop message
        private void HideDesktopMessage()
        {
            if (currentOpenedForm == null 
                && labelDesktopMessage.Text.Contains("Choose the market"))
                return;

            labelDesktopMessage.Visible = false;

            SentralizeDesktopMessage();
        }

        // centralizing desktop message inside panel
        private void SentralizeDesktopMessage()
        {
            labelDesktopMessage.Location = new Point()
            {
                X = panelDesktop.Width / 2 - labelDesktopMessage.Width / 2,
                Y = panelDesktop.Height / 2 - labelDesktopMessage.Height
            };
        }

        // show desktop Server API error
        private void ShowDesktopServerAPIError()
        {
            currentOpenedForm?.Close();

            ShowDesktopMessage($"Error connection with Server API.\n" +
                $"Server API is not running.");
        }

        // show desktop Database error
        private void ShowDesktopDatabaseError()
        {
            currentOpenedForm?.Close();

            ShowDesktopMessage($"Error connection with Database.\n" +
                $"Database is not running.");
        }
    }
}
