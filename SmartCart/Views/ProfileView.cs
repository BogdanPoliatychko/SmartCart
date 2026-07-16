using FontAwesome.Sharp;
using SmartCart.Helpers;
using SmartCart.Models;
using SmartCart.ViewModel;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SmartCart.Views
{
    public partial class ProfileView : Form
    {
        public UserModel currentUser; // current logged in user

        private readonly ProfileViewModel profileViewModel; // profile view model
        private bool isProfileCenterQueued = false; // is login view model centering queued

        // constructor
        public ProfileView(UserModel user)
        {
            InitializeComponent();

            ConfigureProfileDisplayPanel();

            // save given user
            currentUser = user;

            // add profile control to panelProfileDisplay
            profileViewModel = new ProfileViewModel();
            panelProfileDisplay.Controls.Add(profileViewModel);

            ChangeAllIconButtonsIconSize();

            // change label greeting text for current user
            profileViewModel.ChangeTextLabelGreetingUser(
                $"{currentUser.FirstName} {currentUser.LastName}");
        }

        // configure profile display panel
        private void ConfigureProfileDisplayPanel()
        {
            panelProfileDisplay.Visible = false;

            panelProfileDisplay.Resize += (sender, e) => { QueueCenterProfilePanel(); };
        }

        // queue profile panel centering after layout is completed
        public void QueueCenterProfilePanel()
        {
            if (IsDisposed || panelProfileDisplay.IsDisposed)
                return;

            if (isProfileCenterQueued)
                return;

            isProfileCenterQueued = true;

            // center immediately if profile display panel handle is not created yet
            if (!panelProfileDisplay.IsHandleCreated)
            {
                isProfileCenterQueued = false;
                CenterProfilePanel();
                return;
            }

            try // run centering after current layout operation is completed
            {
                panelProfileDisplay.BeginInvoke(new Action(() =>
                {
                    isProfileCenterQueued = false;

                    if (IsDisposed || panelProfileDisplay.IsDisposed)
                        return;

                    CenterProfilePanel();
                }));
            }
            catch { isProfileCenterQueued = false; }
        }

        // center profile view model inside display panel
        public void CenterProfilePanel()
        {
            if (profileViewModel == null || profileViewModel.IsDisposed)
                return;

            // center profile view model inside profile display panel
            ViewCenteringHelper.CenterFixedContent(panelProfileDisplay, profileViewModel, 20, 20);
        }

        // show profile panel after layout is ready
        public void ShowProfilePanel()
        {
            if (IsDisposed)
                return;

            panelProfileDisplay.Visible = true;

            QueueCenterProfilePanel();
        }

        // change icon size of FontAwesome.Sharp.IconButton to fix scaling issue
        public void ChangeAllIconButtonsIconSize()
        {
            List<IconButton> iconButtons = ControlHelper.FindControlsOfType<IconButton>(Controls);

            IconButtonHelper.ApplyAllIconsSize(iconButtons, DeviceDpi, 22);
        }
    }
}
