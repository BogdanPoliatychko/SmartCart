using FontAwesome.Sharp;
using Newtonsoft.Json;
using SmartCart.Helpers;
using SmartCart.Models;
using SmartCart.ViewModel;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartCart.Views
{
    public partial class RegisterView : Form
    {
        public string usersURL = ApiRoutes.Users; // users API endpoint
        public bool isServerAvailable = true; // is ServerAPI available
        public bool isUsersNotFound = false; // are users not found
        public bool isRegisterUsersNotFound = false; // are register users not found
        public bool isSuccess = false; // is register request successful
        public bool isUsersLoaded = false; // are users loaded

        public bool isFirstPollEntry = true; // is first polling entry
        public bool isPollingRunning = true; // is users polling running

        public List<UserModel> users; // all users
        public UserModel newUser; // new user data

        public RegisterViewModel registerViewModel; // register view model
        private bool isRegisterCenterQueued = false; // is register view model centering queued

        // event for register button click after successfull validation
        public event EventHandler OnRegisterButtonClickAfterValidation; 
        public event EventHandler OnUserCreated; // event for user created
        public event EventHandler OnRegisterUsersNotFound; // event for register users not found

        // constructor
        public RegisterView()
        {
            InitializeComponent();

            ConfigureRegisterDisplayPanel();

            // init lists and models
            users = new List<UserModel>();
            newUser = new UserModel();

            // check if ServerAPI is running
            isServerAvailable = ServerApiHelper.IsServerAvailable();

            // get users data from ServerAPI
            if (isServerAvailable)
                _ = GetUsersDataWithPollingFromServerAPI();

            // add register control to panelRegisterDisplay
            registerViewModel = new RegisterViewModel { Visible = false };

            panelRegisterDisplay.Controls.Add(registerViewModel);

            ChangeAllIconButtonsIconSize();

            // set on register button event the creation of new user
            registerViewModel.OnRegisterButtonClick += (senderUserInput, e) =>
            {
                var userInput = (RegisterViewModel)senderUserInput;
                newUser = new UserModel(userInput.Role, userInput.FirstName, userInput.LastName,
                    userInput.Email, userInput.Password, userInput.Birthdate, userInput.Address,
                    userInput.Phone, userInput.ProfilePicture);

                foreach (UserModel user in users)
                    if (newUser.Email == user.Email)
                    {
                        MessageBox.Show($"This email is already taken.\n" +
                            $"Please choose another email.",
                            "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        newUser.Email = null;

                        return;
                    }

                OnRegisterButtonClickAfterValidation?.Invoke(null, null);

                // check if ServerAPI is running
                isServerAvailable = ServerApiHelper.IsServerAvailable();

                // add new user to ServerAPI
                if (isServerAvailable)
                    _ = AddNewUserToServerAPI();
            };
        }

        // add new user to ServerAPI
        public async Task AddNewUserToServerAPI()
        {
            using var httpClient = new HttpClient();

            // send POST request to create new user
            using var response = await httpClient.PostAsJsonAsync(usersURL, newUser);

            // handle successful user creation
            if (response.StatusCode == HttpStatusCode.Created ||
                response.StatusCode == HttpStatusCode.OK)
            {
                string responseString = await response.Content.ReadAsStringAsync();

                // deserialize created user from response
                UserModel createdUser = JsonConvert.DeserializeObject<UserModel>(responseString);

                if (createdUser == null)
                    return;

                createdUser.Normalize();

                // update current new user data from server response
                newUser = createdUser;

                int existingUserIndex = users.FindIndex(user => user.ID == createdUser.ID);

                // update existing user or add created user to list
                if (existingUserIndex >= 0)
                    users[existingUserIndex] = createdUser;
                else users.Add(createdUser);

                isSuccess = true;

                OnUserCreated?.Invoke(null, null);
            }
            // handle users data not found
            else if (response.StatusCode == HttpStatusCode.NotFound)
            {
                isRegisterUsersNotFound = true;

                OnRegisterUsersNotFound?.Invoke(null, null);
            }
            // handle validation or duplicate email error
            else if (response.StatusCode == HttpStatusCode.BadRequest ||
                     response.StatusCode == HttpStatusCode.Conflict)
                MessageBox.Show("Failed to create user.\nThis email may already be taken.",
                    "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // get users data with polling from ServerAPI
        public async Task GetUsersDataWithPollingFromServerAPI()
        {
            // poll every 3 seconds
            TimeSpan pollInterval = TimeSpan.FromSeconds(3);

            using var httpClient = new HttpClient();
            while (isPollingRunning)
            {
                using var response = await httpClient.GetAsync(usersURL);

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    var responseString = await response.Content.ReadAsStringAsync();

                    users = JsonConvert.DeserializeObject<List<UserModel>>(responseString)
                        ?? new List<UserModel>();

                    isUsersLoaded = true;
                }
                else if (response.StatusCode == HttpStatusCode.NotFound)
                    isUsersNotFound = true;

                // wait before polling again
                await Task.Delay(pollInterval);
            }
        }

        // stop polling on form closed
        private void RegisterView_FormClosed(object sender, FormClosedEventArgs e) => 
            isPollingRunning = false;

        // configure register display panel
        private void ConfigureRegisterDisplayPanel()
        {
            panelRegisterDisplay.Visible = false;

            panelRegisterDisplay.Resize += (sender, e) => { QueueCenterRegisterPanel(); };
        }

        // queue register panel centering after layout is completed
        public void QueueCenterRegisterPanel()
        {
            if (IsDisposed || panelRegisterDisplay.IsDisposed)
                return;

            if (isRegisterCenterQueued)
                return;

            isRegisterCenterQueued = true;

            // center immediately if register display panel handle is not created yet
            if (!panelRegisterDisplay.IsHandleCreated)
            {
                isRegisterCenterQueued = false;
                CenterRegisterPanel();
                return;
            }

            try // run centering after current layout operation is completed
            {
                panelRegisterDisplay.BeginInvoke(new Action(() =>
                {
                    isRegisterCenterQueued = false;

                    if (IsDisposed || panelRegisterDisplay.IsDisposed)
                        return;

                    CenterRegisterPanel();
                }));
            }
            catch { isRegisterCenterQueued = false; }
        }

        // center register view model inside display panel
        public void CenterRegisterPanel()
        {
            if (registerViewModel == null || registerViewModel.IsDisposed)
                return;

            // center register view model inside register display panel
            ViewCenteringHelper.CenterScrollableContent(
                panelRegisterDisplay, registerViewModel, 20, 0, 10);
        }

        // show register panel after content was centered
        public void ShowRegisterPanel()
        {
            if (IsDisposed)
                return;

            panelRegisterDisplay.SuspendLayout();
            try
            {
                panelRegisterDisplay.Visible = false;

                if (registerViewModel != null && !registerViewModel.IsDisposed)
                    registerViewModel.Visible = false;

                CenterRegisterPanel();

                if (registerViewModel != null && !registerViewModel.IsDisposed)
                    registerViewModel.Visible = true;

                panelRegisterDisplay.Visible = true;
            }
            finally { panelRegisterDisplay.ResumeLayout(true); }

            QueueCenterRegisterPanel();
        }

        // keep register panel hidden before first content display
        public void PrepareRegisterPanelBeforeFirstPaint()
        {
            if (IsDisposed)
                return;

            panelRegisterDisplay.Visible = false;

            if (registerViewModel != null && !registerViewModel.IsDisposed)
                registerViewModel.Visible = false;

            CenterRegisterPanel();
        }

        // change icon size of FontAwesome.Sharp.IconButton to fix scaling issue
        public void ChangeAllIconButtonsIconSize()
        {
            List<IconButton> iconButtons = ControlHelper.FindControlsOfType<IconButton>(Controls);

            IconButtonHelper.ApplyAllIconsSize(iconButtons, DeviceDpi, 22);
        }
    }
}
