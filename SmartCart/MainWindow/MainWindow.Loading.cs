using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace SmartCart
{
    public partial class MainWindow
    {
        private Panel panelLoadingOverlay; // loading overlay panel
        private PictureBox pictureBoxLoadingSpinner; // loading spinner PictureBox
        private Label labelLoadingText; // loading text label

        private MemoryStream loadingSpinnerMemoryStream; // loading spinner GIF memory stream

        private const int loadingSpinnerSize = 96; // loading spinner fixed size
        private const int loadingTextWidth = 600; // loading text fixed width
        private const int loadingTextHeight = 40; // loading text fixed height
        private const int loadingControlsSpacing = 18; // spacing between spinner and text

        private Image loadingOverlaySnapshotImage; // snapshot image shown before real controls finish repainting

        // initialize loading overlay
        private void InitializeLoadingOverlay()
        {
            if (panelLoadingOverlay != null)
                return;

            // create loading overlay panel
            panelLoadingOverlay = new Panel()
            {
                Size = new Size(600, 210),
                BackColor = SystemColors.Window,
                Visible = false
            };

            // enable double buffering for smoother repainting
            EnableDoubleBuffering(panelLoadingOverlay);

            // create loading spinner PictureBox
            pictureBoxLoadingSpinner = new PictureBox()
            {
                Size = new Size(loadingSpinnerSize, loadingSpinnerSize),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = SystemColors.Window,
                Image = LoadLoadingSpinnerImage()
            };

            // create loading text label
            labelLoadingText = new Label()
            {
                AutoSize = false,
                Size = new Size(loadingTextWidth, loadingTextHeight),
                Font = new Font("Microsoft Sans Serif", 13.875F, FontStyle.Regular),
                ForeColor = Color.FromArgb(80, 80, 80),
                TextAlign = ContentAlignment.MiddleCenter,
                Text = "Loading..."
            };

            // add loading controls to overlay
            panelLoadingOverlay.Controls.Add(pictureBoxLoadingSpinner);
            panelLoadingOverlay.Controls.Add(labelLoadingText);

            // center loading controls after overlay resize
            panelLoadingOverlay.Resize += (s, e) => CenterLoadingOverlayControls();

            // add overlay to desktop panel
            panelDesktop.Controls.Add(panelLoadingOverlay);

            // center loading overlay panel inside desktop panel
            panelDesktop.Resize += (s, e) => CenterLoadingOverlay();

            panelLoadingOverlay.BringToFront();

            CenterLoadingOverlayControls();
        }

        // load loading spinner image from resources
        private Image LoadLoadingSpinnerImage()
        {
            loadingSpinnerMemoryStream?.Dispose();

            // create stream from GIF resource bytes
            loadingSpinnerMemoryStream = new MemoryStream(Properties.Resources.LoadingSpinner);

            return Image.FromStream(loadingSpinnerMemoryStream);
        }

        // show loading overlay
        private void ShowLoadingOverlay(string loadingText)
        {
            InitializeLoadingOverlay();

            ClearLoadingOverlaySnapshot();

            labelLoadingText.Text = loadingText;

            panelLoadingOverlay.Visible = true;
            panelLoadingOverlay.BringToFront();

            SetLoadingCursor(true);

            CenterLoadingOverlay();

            panelLoadingOverlay.Update();
        }

        // hide loading overlay
        private void HideLoadingOverlay() => HideLoadingOverlayImmediately();

        // hide loading overlay immediately
        private void HideLoadingOverlayImmediately()
        {
            if (panelLoadingOverlay != null)
                panelLoadingOverlay.Visible = false;

            SetLoadingCursor(false);
        }

        // hide loading overlay immediately and keep current form above it
        private void HideLoadingOverlayBehindCurrentFormImmediately()
        {
            if (panelLoadingOverlay == null)
                return;

            panelLoadingOverlay.Visible = false;
            panelLoadingOverlay.SendToBack();

            UseWaitCursor = false;
            Cursor.Current = Cursors.Default;

            if (currentOpenedForm != null && !currentOpenedForm.IsDisposed)
                currentOpenedForm.BringToFront();
        }

        // center loading controls
        private void CenterLoadingOverlayControls()
        {
            if (panelLoadingOverlay == null || pictureBoxLoadingSpinner == null || labelLoadingText == null)
                return;

            // calculate total height of spinner and text
            int totalHeight = pictureBoxLoadingSpinner.Height + loadingControlsSpacing +
                labelLoadingText.Height;

            // calculate start Y position
            int startY = panelLoadingOverlay.ClientSize.Height / 2 - totalHeight / 2;

            // calculate center X position
            int centerX = panelLoadingOverlay.ClientSize.Width / 2;

            // set spinner location
            pictureBoxLoadingSpinner.Location = new Point(centerX - pictureBoxLoadingSpinner.Width / 2, startY);

            // set loading text location
            labelLoadingText.Location = new Point(centerX - labelLoadingText.Width / 2,
                pictureBoxLoadingSpinner.Bottom + loadingControlsSpacing);
        }

        // center loading overlay panel inside desktop panel
        private void CenterLoadingOverlay()
        {
            if (panelLoadingOverlay == null || panelDesktop == null)
                return;

            panelLoadingOverlay.Location = new Point(
                panelDesktop.ClientSize.Width / 2 - panelLoadingOverlay.Width / 2,
                panelDesktop.ClientSize.Height / 2 - panelLoadingOverlay.Height / 2);

            CenterLoadingOverlayControls();
        }

        // show target control snapshot on loading overlay
        private bool TryShowLoadingOverlaySnapshot(Control targetControl)
        {
            if (panelLoadingOverlay == null || targetControl == null || targetControl.IsDisposed || 
                !targetControl.IsHandleCreated || targetControl.Width <= 0 || targetControl.Height <= 0)
                return false;

            try
            {
                loadingOverlaySnapshotImage?.Dispose();
                loadingOverlaySnapshotImage = new Bitmap(targetControl.Width, targetControl.Height);

                targetControl.DrawToBitmap((Bitmap)loadingOverlaySnapshotImage,
                    new Rectangle(Point.Empty, targetControl.Size));

                panelLoadingOverlay.BackgroundImage = loadingOverlaySnapshotImage;
                panelLoadingOverlay.BackgroundImageLayout = ImageLayout.Stretch;

                pictureBoxLoadingSpinner.Visible = false;
                labelLoadingText.Visible = false;

                panelLoadingOverlay.Invalidate(true);

                return true;
            }
            catch
            {
                panelLoadingOverlay.BackgroundImage = null;
                return false;
            }
        }

        // clear loading overlay snapshot
        private void ClearLoadingOverlaySnapshot()
        {
            if (panelLoadingOverlay != null)
                panelLoadingOverlay.BackgroundImage = null;

            loadingOverlaySnapshotImage?.Dispose();
            loadingOverlaySnapshotImage = null;

            if (pictureBoxLoadingSpinner != null)
                pictureBoxLoadingSpinner.Visible = true;

            if (labelLoadingText != null)
                labelLoadingText.Visible = true;
        }

        // set or reset loading cursor
        private void SetLoadingCursor(bool isLoading)
        {
            Application.UseWaitCursor = isLoading;

            UseWaitCursor = isLoading;

            if (panelDesktop != null)
                panelDesktop.UseWaitCursor = isLoading;

            if (panelLoadingOverlay != null)
                panelLoadingOverlay.UseWaitCursor = isLoading;

            if (pictureBoxLoadingSpinner != null)
                pictureBoxLoadingSpinner.UseWaitCursor = isLoading;

            if (labelLoadingText != null)
                labelLoadingText.UseWaitCursor = isLoading;

            Cursor.Current = isLoading ? Cursors.WaitCursor : Cursors.Default;
        }

        // enable double buffering for smoother overlay repainting
        private void EnableDoubleBuffering(Control control)
        {
            if (control == null)
                return;

            typeof(Control).GetProperty("DoubleBuffered",BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(control, true, null);
        }
    }
}
