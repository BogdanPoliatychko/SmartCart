using FontAwesome.Sharp;
using Newtonsoft.Json;
using SmartCart.Helpers;
using SmartCart.Models;
using System;
using System.ComponentModel.Composition.Primitives;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartCart
{
    public partial class MainWindow
    {
        private ExportShoppingListView exportShoppingListView; // export shopping list view

        private const string TelegramBotUrl = "https://t.me/SmartCartShoppingListBot"; // Telegram bot URL

        private const string ExportCancelledMessage = "EXPORT_CANCELLED"; // export cancelled result message

        // shopping list export button click
        private void ShoppingListView_OnExportShoppingListClick(object sender, EventArgs e) => 
            OpenExportShoppingListView();

        // open export shopping list view
        private void OpenExportShoppingListView()
        {
            ResetSearchBarToPlaceholder();

            HideDesktopMessage();

            SetClearProductMarketScopeButtonVisible(false);

            // change current page icon and title
            ChangePageIcon(IconChar.FileExport);
            ChangePageTitle(" Export");

            exportShoppingListView = new ExportShoppingListView();

            // subscribe export click events
            exportShoppingListView.OnPdfExportClick += ExportShoppingListView_OnPdfExportClick;
            exportShoppingListView.OnEmailExportClick += ExportShoppingListView_OnEmailExportClick;
            exportShoppingListView.OnTelegramExportClick += ExportShoppingListView_OnTelegramExportClick;

            // open export shopping list view inside main window
            OpenChildForm(exportShoppingListView, () => exportShoppingListView.RefreshExportDisplayLayout());
        }

        // save current shopping list to shopping list history
        private async Task<bool> SaveShoppingListHistoryFromShoppingListAsync()
        {
            if (currentUser == null || string.IsNullOrWhiteSpace(currentUser.ID))
                return false;

            if (currentUser.ShoppingListItems == null || currentUser.ShoppingListItems.Count == 0)
                return false;

            using var httpClient = new HttpClient();

            // send POST request to create shopping list history from current shopping list
            using var response = await httpClient.PostAsync(
                ApiRoutes.ShoppingListHistoryFromShoppingList(currentUser.ID), null);

            if (response.StatusCode != HttpStatusCode.OK)
                return false;

            // read response content
            string responseString = await response.Content.ReadAsStringAsync();

            // deserialize updated user from response
            UserModel updatedUser = JsonConvert.DeserializeObject<UserModel>(responseString);

            if (updatedUser == null)
                return false;

            updatedUser.Normalize();

            // sync current user data from server response
            SyncCurrentUserFromServer(updatedUser);
            // update user in local users list
            UpdateUserInLocalUsersList(updatedUser);

            return true;
        }

        // PDF export click
        private async void ExportShoppingListView_OnPdfExportClick(object sender, EventArgs e)
        {
            SetExportShoppingListViewEnabled(false);

            // show save file dialog for shopping list PDF
            string pdfFilePath = ShowShoppingListPdfSaveDialog();
            if (pdfFilePath == ExportCancelledMessage)
            {
                SetExportShoppingListViewEnabled(true);
                return;
            }

            // show loading overlay instead of export options view
            await ShowExportLoadingOverlayAsync("Exporting Shopping List to PDF...");

            string warningMessage;
            try
            {
                // export shopping list to user email and get warning message if export failed
                warningMessage = await ExportShoppingListToPdfAsync(pdfFilePath);
            }
            finally
            {
                HideExportLoadingOverlay();
                SetExportShoppingListViewEnabled(true);
            }

            if (!string.IsNullOrWhiteSpace(warningMessage))
            {
                MessageBox.Show(warningMessage,
                    "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // show success message
            MessageBox.Show("Shopping List was successfully exported\n" +
                "to PDF and saved to history.",
                "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // show save file dialog for shopping list PDF
        private static string ShowShoppingListPdfSaveDialog()
        {
            using SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                Title = "Save Shopping List PDF",
                FileName = $"SmartCart_ShoppingList_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
            };

            if (saveFileDialog.ShowDialog() != DialogResult.OK)
                return ExportCancelledMessage;

            return saveFileDialog.FileName;
        }

        // export current shopping list to PDF through ServerAPI
        private async Task<string> ExportShoppingListToPdfAsync(string pdfFilePath)
        {
            if (currentUser == null || string.IsNullOrWhiteSpace(currentUser.ID))
                return "Current user was not found.";

            if (currentUser.ShoppingListItems == null || currentUser.ShoppingListItems.Count == 0)
                return "Shopping List is empty.";

            if (string.IsNullOrWhiteSpace(pdfFilePath))
                return "PDF file path is empty.";

            try
            {
                using HttpClient httpClient = new HttpClient();

                // export current shopping list to PDF
                using HttpResponseMessage response = await httpClient.PostAsync(
                    ApiRoutes.ExportShoppingListToPdf(currentUser.ID), null);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    string responseString = await response.Content.ReadAsStringAsync();
                    return CreateExportErrorMessage(responseString);
                }

                // get PDF response
                byte[] pdfBytes = await response.Content.ReadAsByteArrayAsync();

                if (pdfBytes == null || pdfBytes.Length == 0)
                    return "Server returned empty PDF file.";

                File.WriteAllBytes(pdfFilePath, pdfBytes);

                // refresh current user after export
                await RefreshCurrentUserAfterExportAsync();

                // open exported file
                OpenFile(pdfFilePath);

                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Shopping List PDF export failed.\n{ex.Message}";
            }
        }

        // refresh current user after export
        private async Task<bool> RefreshCurrentUserAfterExportAsync()
        {
            if (currentUser == null || string.IsNullOrWhiteSpace(currentUser.ID))
                return false;

            using HttpClient httpClient = new HttpClient();

            // send GET request to get updated user data
            using HttpResponseMessage response = await httpClient.GetAsync(
                ApiRoutes.UserById(currentUser.ID));

            if (response.StatusCode != HttpStatusCode.OK)
                return false;

            // read response content
            string responseString = await response.Content.ReadAsStringAsync();

            // deserialize updated user from response
            UserModel updatedUser = JsonConvert.DeserializeObject<UserModel>(responseString);

            if (updatedUser == null)
                return false;

            updatedUser.Normalize();

            // sync current user data from server response
            SyncCurrentUserFromServer(updatedUser);
            // update user in local users list
            UpdateUserInLocalUsersList(updatedUser);

            return true;
        }

        // open exported file
        private static void OpenFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return;

            // open file with default system application
            Process.Start(new ProcessStartInfo
            {
                FileName = filePath,
                UseShellExecute = true
            });
        }

        // Email export click
        private async void ExportShoppingListView_OnEmailExportClick(object sender, EventArgs e)
        {
            SetExportShoppingListViewEnabled(false);

            // show loading overlay instead of export options view
            await ShowExportLoadingOverlayAsync("Sending Shopping List to Email...");

            string warningMessage;
            try
            {
                // export shopping list to user email and get warning message if export failed
                warningMessage = await ExportShoppingListToEmailAsync();
            }
            finally
            {
                HideExportLoadingOverlay();
                SetExportShoppingListViewEnabled(true);
            }

            if (!string.IsNullOrWhiteSpace(warningMessage))
            {
                MessageBox.Show(warningMessage,
                    "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // show success message
            MessageBox.Show("Shopping List was successfully sent\n" +
                "to your Email and saved to history.",
                "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // export current shopping list to user email through ServerAPI
        private async Task<string> ExportShoppingListToEmailAsync()
        {
            if (currentUser == null || string.IsNullOrWhiteSpace(currentUser.ID))
                return "Current user was not found.";

            if (string.IsNullOrWhiteSpace(currentUser.Email))
                return "Current user email was not found.";

            if (currentUser.ShoppingListItems == null || currentUser.ShoppingListItems.Count == 0)
                return "Shopping List is empty.";

            try
            {
                using var httpClient = new HttpClient();

                // send POST request to export shopping list to email
                using var response = await httpClient.PostAsync(
                    ApiRoutes.ExportShoppingListToEmail(currentUser.ID), null);

                string responseString = await response.Content.ReadAsStringAsync();

                // return readable error message if export failed
                if (response.StatusCode != HttpStatusCode.OK)
                    return CreateExportErrorMessage(responseString);

                // deserialize updated user from response
                UserModel updatedUser = JsonConvert.DeserializeObject<UserModel>(responseString);

                if (updatedUser == null)
                    return "Server returned empty user data after email export.";

                updatedUser.Normalize();

                // sync current user data from server response
                SyncCurrentUserFromServer(updatedUser);
                // update user in local users list
                UpdateUserInLocalUsersList(updatedUser);

                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Shopping list email export failed.\n{ex.Message}";
            }
        }

        // create readable server error message from ServerAPI response
        private static string CreateExportErrorMessage(string serverResponse)
        {
            if (string.IsNullOrWhiteSpace(serverResponse))
                return "Server request failed.";

            string cleanedResponse = serverResponse.Trim().Trim('"');

            return $"Server request failed.\n{cleanedResponse}";
        }

        // show loading overlay instead of export options view
        private async Task ShowExportLoadingOverlayAsync(string loadingText)
        {
            if (exportShoppingListView != null && !exportShoppingListView.IsDisposed)
                exportShoppingListView.Visible = false;

            SetBackButtonVisible(false);

            ShowLoadingOverlay(loadingText);

            // give WinForms time to repaint spinner before awaiting export request
            await Task.Yield();
        }

        // hide loading overlay and show export options view again
        private void HideExportLoadingOverlay()
        {
            HideLoadingOverlayImmediately();

            if (exportShoppingListView == null || exportShoppingListView.IsDisposed)
                return;

            exportShoppingListView.Visible = true;
            exportShoppingListView.Enabled = true;
            exportShoppingListView.BringToFront();
            exportShoppingListView.RefreshExportDisplayLayout();

            SetBackButtonVisible(true);
        }

        // enable or disable export shopping list view during export
        private void SetExportShoppingListViewEnabled(bool isEnabled)
        {
            if (exportShoppingListView == null || exportShoppingListView.IsDisposed)
                return;

            exportShoppingListView.Enabled = isEnabled;
        }

        // Telegram export click
        private async void ExportShoppingListView_OnTelegramExportClick(object sender, EventArgs e)
        {
            if (currentUser == null || string.IsNullOrWhiteSpace(currentUser.ID))
            {
                MessageBox.Show("Current user was not found.",
                    "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (currentUser.ShoppingListItems == null || currentUser.ShoppingListItems.Count == 0)
            {
                MessageBox.Show("Shopping list is empty.",
                    "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetExportShoppingListViewEnabled(false);

            // show loading overlay
            await ShowExportLoadingOverlayAsync("Preparing Telegram export...");

            Tuple<bool, string> telegramLinkCodeResult;
            string historyWarningMessage = string.Empty;

            try
            {
                // create Telegram link code
                telegramLinkCodeResult = await CreateTelegramLinkCodeAsync();

                // save current shopping list to history after Telegram export
                if (telegramLinkCodeResult.Item1)
                    historyWarningMessage = await SaveShoppingListHistoryForTelegramExportAsync();
            }
            finally
            {
                HideExportLoadingOverlay();
                SetExportShoppingListViewEnabled(true);
            }

            if (!telegramLinkCodeResult.Item1)
            {
                MessageBox.Show(telegramLinkCodeResult.Item2,
                    "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(historyWarningMessage))
            {
                MessageBox.Show(historyWarningMessage,
                    "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // get created Telegram link code
            string telegramLinkCode = $"/connect {telegramLinkCodeResult.Item2}";

            // copy Telegram link code to Clipboard
            try { Clipboard.SetText(telegramLinkCode); }
            catch { }

            // show Telegram connection instructions
            MessageBox.Show($"Shopping List was successfully saved to history.\n\n" +
                $"Telegram connection code:\n" +
                $"{telegramLinkCodeResult.Item2}\n\n" +
                $"The code has been copied to Clipboard.\n" +
                $"It is valid for 10 minutes.\n\n" +
                $"Send this command to the Smart Cart bot:\n" +
                $"{telegramLinkCode}",
                "TELEGRAM CONNECTION",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // open Telegram bot link
            OpenTelegramBotLink();
        }

        // create Telegram link code through ServerAPI
        private async Task<Tuple<bool, string>> CreateTelegramLinkCodeAsync()
        {
            if (currentUser == null || string.IsNullOrWhiteSpace(currentUser.ID))
                return Tuple.Create(false, "Current user was not found.");

            try
            {
                using HttpClient httpClient = new HttpClient();

                // send POST request to create Telegram link code
                using HttpResponseMessage response = await httpClient.PostAsync(
                    ApiRoutes.CreateTelegramLinkCode(currentUser.ID), null);

                // read response content
                string responseString = await response.Content.ReadAsStringAsync();
                if (response.StatusCode != HttpStatusCode.OK)
                    return Tuple.Create(false, CreateExportErrorMessage(responseString));

                // get Telegram link code from response
                string telegramLinkCode = responseString.Trim().Trim('"');
                if (string.IsNullOrWhiteSpace(telegramLinkCode))
                    return Tuple.Create(false, "Server returned empty Telegram link code.");

                // refresh current user data after Telegram link code creation
                await RefreshCurrentUserAfterExportAsync();

                return Tuple.Create(true, telegramLinkCode);
            }
            catch (Exception ex)
            {
                return Tuple.Create(false, $"Telegram link code creation failed.\n{ex.Message}");
            }
        }

        // open Telegram bot link in default browser
        private static void OpenTelegramBotLink()
        {
            try
            {
                // open Telegram bot link in default browser
                Process.Start(new ProcessStartInfo
                {
                    FileName = TelegramBotUrl,
                    UseShellExecute = true
                });
            }
            catch
            {
                MessageBox.Show("Could not open Telegram bot link.",
                    "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // save current shopping list to history after Telegram export
        private async Task<string> SaveShoppingListHistoryForTelegramExportAsync()
        {
            if (currentUser == null || string.IsNullOrWhiteSpace(currentUser.ID))
                return "Current user was not found.";

            if (currentUser.ShoppingListItems == null || currentUser.ShoppingListItems.Count == 0)
                return "Shopping list is empty.";

            try
            {
                using HttpClient httpClient = new HttpClient();

                // send POST request to create shopping list history from current shopping list
                using HttpResponseMessage response = await httpClient.PostAsync(
                    ApiRoutes.ShoppingListHistoryFromShoppingList(currentUser.ID), null);

                // read response content
                string responseString = await response.Content.ReadAsStringAsync();
                if (response.StatusCode != HttpStatusCode.OK)
                    return CreateExportErrorMessage(responseString);

                // deserialize updated user from response
                UserModel updatedUser = JsonConvert.DeserializeObject<UserModel>(responseString);
                if (updatedUser == null)
                    return "Server returned empty user data after Telegram export.";

                updatedUser.Normalize();

                // sync current user data from server response
                SyncCurrentUserFromServer(updatedUser);
                // update user in local users list
                UpdateUserInLocalUsersList(updatedUser);

                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Telegram export history saving failed.\n{ex.Message}";
            }
        }

        // show or hide back button
        private void SetBackButtonVisible(bool isVisible)
        {
            iconButtonBack.Visible = isVisible;

            if (!isVisible)
                return;

            iconButtonBack.BringToFront();
        }

        // back button click
        private void IconButtonBack_Click(object sender, EventArgs e)
        {
            // return from shopping list history to profile
            if (currentOpenedForm is ShoppingListHistoryView)
            {
                StopShoppingListHistoryLoadingTimer();
                HideLoadingOverlayImmediately();

                IconButtonLogin_Click(iconButtonLogin, EventArgs.Empty);
                return;
            }
            // return from export view to shopping list
            if (currentOpenedForm is ExportShoppingListView)
            {
                IconButtonShoppingList_Click(iconButtonShoppingList, EventArgs.Empty); 
                return;
            }
        }
    }
}
