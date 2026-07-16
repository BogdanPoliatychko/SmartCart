using FontAwesome.Sharp;
using SmartCart.Helpers;
using SmartCart.Models;
using SmartCart.ViewModel;
using SmartCart.Views;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SmartCart
{
    public partial class MainWindow
    {
        private LoginView loginView; // login view
        private RegisterView registerView; // register view

        // login button on click
        private void IconButtonLogin_Click(object sender, EventArgs e)
        {
            SetClearShoppingListButtonVisible(false);
            SetClearProductMarketScopeButtonVisible(false);

            SetLoadingCursor(false);
            ResetSearchBarToPlaceholder();

            ActivateIconButton(sender);

            if (!IsCurrentUserLoggedIn()) // if user is going to login, show login form
            {
                ChangePageTitle(sender);

                loginView = new LoginView();

                // open login form
                OpenChildForm(loginView);

                if (!loginView.isServerAvailable) // if URL is unreachable then show message
                {
                    loginView.Close();
                    ShowDesktopServerAPIError();

                    return;
                }
                else HideDesktopMessage();

                // show login panel after loginView open operation is completed
                BeginInvoke(new Action(() =>
                {
                    if (loginView == null || loginView.IsDisposed)
                        return;

                    loginView.ShowLoginPanel();
                }));

                // initialize LoginViewModel handlers
                OutputDatabaseErrorIfLoginUsersNullData();
                OutputWrongPasswordWarningOnLoginButtonClick();
                OutputCurrentUserNotFoundOnLoginButtonClick();
                LoginUserByLoginButtonClick();
                RegisterUserFromLoginByLabelClick();
            }
            else // if user already logged in, show profile form
            {
                ChangePageIcon(IconChar.UserAlt);
                ChangePageTitle(" Profile");

                // pass current user to ProfileView
                ProfileView profileView = new ProfileView(currentUser);

                // open profile form
                OpenChildForm(profileView);

                // show profile panel after profileView open operation is completed
                BeginInvoke(new Action(() =>
                {
                    if (profileView == null || profileView.IsDisposed)
                        return;

                    profileView.ShowProfilePanel();

                    // initialize ProfileViewModel handlers
                    LogoutUserByLogoutButtonClick();

                    // initialize ShoppingListHistory handlers
                    OpenShoppingListHistoryFromProfileButtonClick();
                }));
            }
        }

        // login user without pressing buttons
        private void LoginUserManually()
        {
            loginView = new LoginView(true);

            // login user after LoginView got user data from ServerAPI
            var loginFirstPaintTimer = new Timer { Interval = 100 };
            loginFirstPaintTimer.Tick += (s, e) =>
            {
                if (loginView.isSuccess) // if success
                {
                    loginFirstPaintTimer.Stop();

                    // save current logged in user
                    currentUser = loginView.currentUser;

                    // change login button to user first name
                    iconButtonLogin.IconChar = IconChar.UserAlt;
                    iconButtonLogin.Text = " " + currentUser.FirstName;

                    // set current user profile picture image
                    if (currentUser.ProfilePicture != null)
                    {
                        roundedPictureBoxProfilePicture.Image = ImageHelper.LoadProfilePicture();

                        // load server profile picture if user profile picture is stored on server
                        LoadServerProfilePictureIfNeeded();

                        roundedPictureBoxProfilePicture.Visible = true;
                        RoundedPictureBoxProfilePicturePosition();
                    }
                }
            };
            loginFirstPaintTimer.Start();
        }

        // load server profile picture if user profile picture is stored on server
        private async void LoadServerProfilePictureIfNeeded()
        {
            if (currentUser == null)
                return;

            if (string.IsNullOrWhiteSpace(currentUser.ProfilePicture))
                return;

            if (!ServerImageHelper.IsServerImagePath(currentUser.ProfilePicture))
                return;

            try
            {
                // load profile picture from server
                Image serverProfilePicture =
                    await ServerImageHelper.LoadServerImageAsync(currentUser.ProfilePicture);

                if (serverProfilePicture == null)
                    return;

                // dispose loaded image if profile picture control was already disposed
                if (roundedPictureBoxProfilePicture.IsDisposed)
                {
                    serverProfilePicture.Dispose();
                    return;
                }

                Image oldImage = roundedPictureBoxProfilePicture.Image;

                // set loaded server image to profile picture control
                roundedPictureBoxProfilePicture.Image = serverProfilePicture;

                oldImage?.Dispose();
            }
            catch { }
        }

        // open register form from login by label on click
        public void RegisterUserFromLoginByLabelClick()
        {
            var loginViewModelControl = (LoginViewModel)panelDesktop.Controls
                .Find("panelLoginDisplay", true).First().Controls[0];

            // set on click event for labelRegister in LoginViewModel
            loginViewModelControl.OnRegisterLinkClick += (s, e) =>
            {
                ResetSearchBarToPlaceholder();

                ChangePageTitle(" Register");

                registerView = new RegisterView();

                // open register form hidden and prepared before first paint
                OpenChildForm(registerView, () => registerView.PrepareRegisterPanelBeforeFirstPaint());

                if (!registerView.isServerAvailable) // if URL is unreachable then show message
                {
                    registerView.Close();
                    ShowDesktopServerAPIError();

                    return;
                }
                else
                {
                    HideDesktopMessage();

                    // show form after RegisterView loaded all users
                    var registerFirstPaintTimer = new Timer { Interval = 100 };
                    registerFirstPaintTimer.Tick += (s, e) =>
                    {
                        if (registerView == null)
                        {
                            registerFirstPaintTimer.Stop();
                            return;
                        }

                        if (registerView.isUsersLoaded) // if success
                        {
                            registerFirstPaintTimer.Stop();

                            // initialize RegisterViewModel handlers
                            OutputDatabaseErrorIfRegisterUsersNullData();
                            ShowLoadingOverlayOnRegisterButtonClickAfterValidation();
                            RegisterUserByRegisterButtonClick();
                            LoginUserFromRegisterByLabelClick();

                            registerView.Show();
                            registerView.ShowRegisterPanel();
                        }
                        else if (registerView.isUsersNotFound) // if data is null then show message
                        {
                            ShowDesktopDatabaseError();
                            registerView = null;
                        }
                    };
                    registerView.Hide();
                    registerFirstPaintTimer.Start();
                }
            };
        }

        // register user by clicking on Register button
        public void RegisterUserByRegisterButtonClick()
        {
            // set on click event for for successfully added user in RegisterView
            registerView.OnUserCreated += (sender, e) =>
            {
                // hide loading overlay
                HideLoadingOverlayImmediately();

                users = registerView.users;

                // open login form
                IconButtonLogin_Click(iconButtonLogin, null);

                MessageBox.Show($"{registerView.newUser.Role} " +
                    $"\"{registerView.newUser.FirstName} {registerView.newUser.LastName}\"\n" +
                    $"was registered successfully!\n\nNow you need to log in.",
                    "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
        }

        // login user by clicking on Login button
        public void LoginUserByLoginButtonClick()
        {
            // set on click event for successfully authorized current user in LoginView
            loginView.OnCurrentUserLoginAuth += (sender, e) =>
            {
                // if logged in successfully
                if (loginView.isSuccess)
                {
                    // save current logged in user
                    currentUser = loginView.currentUser;

                    // change login button to user first name
                    iconButtonLogin.IconChar = IconChar.UserAlt;
                    iconButtonLogin.Text = " " + currentUser.FirstName;

                    // set current user profile picture image
                    if (currentUser.ProfilePicture != null)
                    {
                        roundedPictureBoxProfilePicture.Image = ImageHelper.LoadProfilePicture();

                        // load server profile picture if user profile picture is stored on server
                        LoadServerProfilePictureIfNeeded();

                        roundedPictureBoxProfilePicture.Visible = true;
                        RoundedPictureBoxProfilePicturePosition();
                    }

                    // open markets form
                    IconButtonMarkets_Click(iconButtonMarkets, null);
                }
            };
        }

        // open login form from register by label on click
        public void LoginUserFromRegisterByLabelClick()
        {
            var registerViewModelControl = (RegisterViewModel)panelDesktop.Controls
                .Find("panelRegisterDisplay", true).First().Controls[0];

            // set on click event for labelLogin in RegisterViewModel
            registerViewModelControl.OnLoginLinkClick += (s, e) =>
                // open login form
                IconButtonLogin_Click(iconButtonLogin, null);
        }

        // logout user by clicking on Logout button
        public void LogoutUserByLogoutButtonClick()
        {
            var logoutViewModelControl = (ProfileViewModel)panelDesktop.Controls
                .Find("panelProfileDisplay", true).First().Controls[0];

            // set on click event for buttonSendLogout in ProfileViewModel
            logoutViewModelControl.OnLogoutButtonClick += (s, e) =>
            {
                // forget current user
                currentUser = new UserModel();

                // reset login button to Login text
                iconButtonLogin.IconChar = IconChar.RightFromBracket;
                iconButtonLogin.Text = " Login";

                // hide current user profile picture image
                roundedPictureBoxProfilePicture.Image = null;
                roundedPictureBoxProfilePicture.Visible = false;

                // forget current user
                Properties.Settings.Default.AuthToken = null;
                Properties.Settings.Default.KeepLogin = false;
                Properties.Settings.Default.Save();

                // open login form
                IconButtonLogin_Click(iconButtonLogin, null);
            };
        }

        // check if user is currently logged in
        private bool IsCurrentUserLoggedIn()
        {
            return currentUser != null &&
                !string.IsNullOrWhiteSpace(currentUser.ID) && 
                !string.IsNullOrWhiteSpace(currentUser.Email);
        }

        // if clicked on ProfilePicture then just do login logic
        private void RoundedPictureBoxProfilePicture_Click(object sender, EventArgs e)
        {
            IconButtonLogin_Click(iconButtonLogin, null);
        }

        // setting location for rounded profile picture
        public void RoundedPictureBoxProfilePicturePosition()
        {
            double moveLeftOffset = 2.5;
            Point targetLocation = new Point()
            {
                X = iconButtonLogin.Location.X + (int)(iconButtonLogin.Width / 10.9 - moveLeftOffset),
                Y = iconButtonLogin.Location.Y +
                    (iconButtonLogin.Height - roundedPictureBoxProfilePicture.Height) / 2
            };

            if (roundedPictureBoxProfilePicture.Location == targetLocation)
                return;

            roundedPictureBoxProfilePicture.Location = targetLocation;
        }

        // centralizing RegisterView position
        private void СentralizeRegisterViewPosition()
        {
            if (registerView == null || registerView.IsDisposed)
                return;

            registerView.QueueCenterRegisterPanel();
        }

        // centralizing LoginView position
        public void СentralizeLoginViewPosition()
        {
            if (loginView == null || loginView.IsDisposed)
                return;

            loginView.QueueCenterLoginPanel();
        }

        // centralizing ProfileView position
        private void СentralizeProfileViewPosition()
        {
            if (currentOpenedForm is ProfileView profileView && !profileView.IsDisposed)
                profileView.QueueCenterProfilePanel();
        }

        // output database error if login users null data
        public void OutputDatabaseErrorIfLoginUsersNullData()
        {
            loginView.OnUsersNotFound += (sender, e) =>
            {
                // if data is null then show message
                if (loginView.isNotFound)
                {
                    loginView.Close();

                    ShowDesktopDatabaseError();
                    return;
                }
            };
        }

        // output current user not found by clicking on Login button
        public void OutputCurrentUserNotFoundOnLoginButtonClick()
        {
            // set on click event for not found user warning for current user in LoginView
            loginView.OnCurrentUserNotFound += (sender, e) =>
            {
                // if current user is null
                if (loginView.isBadRequest)
                {
                    MessageBox.Show($"This user does not exist.\n" +
                        $"Please register if you don't have an account.",
                        "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            };
        }

        // output wrong password warning by clicking on Login button
        public void OutputWrongPasswordWarningOnLoginButtonClick()
        {
            // set on click event for wrong password warning for current user in LoginView
            loginView.OnCurrentUserWrongPassword += (sender, e) =>
            {
                // if current user entered wrong password
                if (loginView.isWrongPassword)
                {
                    MessageBox.Show($"You entered the wrong password.\n" +
                        $"Please remember your password and try again.",
                        "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            };
        }

        // show loading overlay by clicking on Register button after validation is successful
        public void ShowLoadingOverlayOnRegisterButtonClickAfterValidation()
        {
            // set on click event for showing loading overlay
            // after Register button click with successful validation in RegisterView
            registerView.OnRegisterButtonClickAfterValidation += (sender, e) =>
            {
                registerView.Hide();

                // show loading overlay
                ShowLoadingOverlay($"Creating your account...");
            };
        }

        // output database error if register users null data
        public void OutputDatabaseErrorIfRegisterUsersNullData()
        {
            registerView.OnRegisterUsersNotFound += (sender, e) =>
            {
                // if users data is null then show message
                if (registerView.isRegisterUsersNotFound)
                {
                    ShowDesktopDatabaseError();
                    return;
                }
            };
        }
    }
}
