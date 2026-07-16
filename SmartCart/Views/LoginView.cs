using FontAwesome.Sharp;
using Newtonsoft.Json;
using SmartCart.Helpers;
using SmartCart.Models;
using SmartCart.ViewModel;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartCart
{
    public partial class LoginView : Form
    {
        public bool isServerAvailable = true; // is ServerAPI available
        public bool isSuccess = false; // is login request successful
        public bool isNotFound = false; // are users not found
        public bool isBadRequest = false; // is login request bad
        public bool isWrongPassword = false; // is entered password wrong

        public UserModel currentUser; // current logged in user
        private string currentAuthToken; // current login auth token
        public bool isLoginUserManuallyValue = false; // is user login started manually

        public LoginViewModel loginViewModel; // login view model
        private bool isLoginCenterQueued = false; // is login view model centering queued

        public event EventHandler OnCurrentUserLoginAuth; // event for successful current user login
        public event EventHandler OnUsersNotFound; // event for users not found
        public event EventHandler OnCurrentUserNotFound; // event for current user not found
        public event EventHandler OnCurrentUserWrongPassword; // event for wrong current user password

        // constructor
        public LoginView(bool isLoginUserManually = false)
        {
            isLoginUserManuallyValue = isLoginUserManually;
            // if login manually
            if (isLoginUserManuallyValue)
            {
                // get saved AuthToken
                currentAuthToken = Properties.Settings.Default.AuthToken;

                // login user data from ServerAPI
                _ = GetLoginUserDataFromServerAPI(currentAuthToken);
            }

            InitializeComponent();

            ConfigureLoginDisplayPanel();

            // init lists
            currentUser = new UserModel();

            // add login control to panelLoginDisplay
            loginViewModel = new LoginViewModel();
            panelLoginDisplay.Controls.Add(loginViewModel);

            ChangeAllIconButtonsIconSize();

            // set on register button event the creation of new user
            loginViewModel.OnLoginButtonClick += (senderUserInput, e) =>
            {
                var userInput = (LoginViewModel)senderUserInput;

                // code authInfo from email + ' ' + password to hash authToken
                string authInfo = userInput.Email + ' ' + userInput.Password;
                currentAuthToken = Convert.ToBase64String(Encoding.Default.GetBytes(authInfo));

                // check if ServerAPI is running
                isServerAvailable = ServerApiHelper.IsServerAvailable();

                // login user data from ServerAPI
                if (isServerAvailable)
                    _ = GetLoginUserDataFromServerAPI(currentAuthToken);
            };

            // check if ServerAPI is running
            isServerAvailable = ServerApiHelper.IsServerAvailable();
        }

        // login user data from ServerAPI
        public async Task GetLoginUserDataFromServerAPI(string authToken)
        {
            using var httpClient = new HttpClient();
            using var response = await httpClient.GetAsync(ApiRoutes.UserAuthenticationByToken(authToken));

            if (response.StatusCode == HttpStatusCode.OK)
            {
                var responseString = await response.Content.ReadAsStringAsync();

                currentUser = JsonConvert.DeserializeObject<UserModel>(responseString);

                isSuccess = true;

                if (!isLoginUserManuallyValue)
                {
                    // remember current user if remember me checkbox was checked
                    if (loginViewModel.GetCheckBoxRememberUserCheckedValue())
                    {
                        Properties.Settings.Default.AuthToken = currentAuthToken;
                        Properties.Settings.Default.KeepLogin = true;
                        Properties.Settings.Default.Save();
                    }
                    else
                    {
                        Properties.Settings.Default.AuthToken = null;
                        Properties.Settings.Default.KeepLogin = false;
                        Properties.Settings.Default.Save();
                    }

                    OnCurrentUserLoginAuth?.Invoke(null, null);
                }
            }
            else if (response.StatusCode == HttpStatusCode.NotFound)
            {
                isNotFound = true;

                OnUsersNotFound?.Invoke(null, null);
            }
            else if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                isBadRequest = true;

                OnCurrentUserNotFound?.Invoke(null, null);
            }
            else if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                isWrongPassword = true;

                OnCurrentUserWrongPassword?.Invoke(null, null);
            }
        }

        // configure login display panel
        private void ConfigureLoginDisplayPanel()
        {
            panelLoginDisplay.Visible = false;

            panelLoginDisplay.Resize += (sender, e) => { QueueCenterLoginPanel(); };
        }

        // queue login panel centering after layout is completed
        public void QueueCenterLoginPanel()
        {
            if (IsDisposed || panelLoginDisplay.IsDisposed)
                return;

            if (isLoginCenterQueued)
                return;

            isLoginCenterQueued = true;

            // center immediately if login display panel handle is not created yet
            if (!panelLoginDisplay.IsHandleCreated)
            {
                isLoginCenterQueued = false;
                CenterLoginPanel();
                return;
            }

            try // run centering after current layout operation is completed
            {
                panelLoginDisplay.BeginInvoke(new Action(() =>
                {
                    isLoginCenterQueued = false;

                    if (IsDisposed || panelLoginDisplay.IsDisposed)
                        return;

                    CenterLoginPanel();
                }));
            }
            catch { isLoginCenterQueued = false; }
        }

        // center login view model inside display panel
        public void CenterLoginPanel()
        {
            if (loginViewModel == null || loginViewModel.IsDisposed)
                return;

            // center login view model inside login display panel
            ViewCenteringHelper.CenterFixedContent(panelLoginDisplay, loginViewModel, 20, 20);
        }

        // show login panel after layout is ready
        public void ShowLoginPanel()
        {
            if (IsDisposed)
                return;

            panelLoginDisplay.Visible = true;

            QueueCenterLoginPanel();
        }

        // change icon size of FontAwesome.Sharp.IconButton to fix scaling issue
        public void ChangeAllIconButtonsIconSize()
        {
            List<IconButton> iconButtons = ControlHelper.FindControlsOfType<IconButton>(Controls);

            IconButtonHelper.ApplyAllIconsSize(iconButtons, DeviceDpi, 22);
        }
    }
}
