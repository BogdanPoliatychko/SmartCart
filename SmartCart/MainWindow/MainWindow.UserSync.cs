using Newtonsoft.Json;
using SmartCart.Helpers;
using SmartCart.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartCart
{
    public partial class MainWindow
    {
        // cancellation token source for delayed current user saving
        private CancellationTokenSource currentUserSaveCancellationTokenSource;
        // semaphore for preventing simultaneous current user saving
        private readonly SemaphoreSlim currentUserSaveSemaphore = new SemaphoreSlim(1, 1);

        // save current user data to ServerAPI
        private async Task<bool> SaveCurrentUserToServerAPI()
        {
            if (currentUser == null || string.IsNullOrWhiteSpace(currentUser.ID))
                return false;

            // send updated current user data to ServerAPI
            using var httpClient = new HttpClient();
            using var response = await httpClient.PutAsJsonAsync(
                ApiRoutes.UserById(currentUser.ID), currentUser);

            if (response.StatusCode != HttpStatusCode.OK)
                return false;

            // read updated user from response
            string responseString = await response.Content.ReadAsStringAsync();

            UserModel updatedUser = JsonConvert.DeserializeObject<UserModel>(responseString);

            if (updatedUser == null)
                return false;

            updatedUser.Normalize();

            // keep current user synchronized with server response
            SyncCurrentUserFromServer(updatedUser);

            // update local users list
            UpdateUserInLocalUsersList(updatedUser);

            return true;
        }

        // update current user data from server response without losing object usage
        private void SyncCurrentUserFromServer(UserModel updatedUser)
        {
            if (currentUser == null || updatedUser == null)
                return;

            currentUser.ID = updatedUser.ID;
            currentUser.Role = updatedUser.Role;

            currentUser.FirstName = updatedUser.FirstName;
            currentUser.LastName = updatedUser.LastName;

            currentUser.Email = updatedUser.Email;
            currentUser.Password = updatedUser.Password;

            currentUser.Birthdate = updatedUser.Birthdate;
            currentUser.Address = updatedUser.Address;

            currentUser.Phone = updatedUser.Phone;
            currentUser.ProfilePicture = updatedUser.ProfilePicture;

            currentUser.ShoppingListItems = updatedUser.ShoppingListItems;
            currentUser.ShoppingListHistoryItems = updatedUser.ShoppingListHistoryItems;

            currentUser.FavoriteProductIDs = updatedUser.FavoriteProductIDs;
            currentUser.FavoriteMarketIDs = updatedUser.FavoriteMarketIDs;

            currentUser.ManagedMarketIDs = updatedUser.ManagedMarketIDs;

            currentUser.IsBlocked = updatedUser.IsBlocked;
            currentUser.IsEmailConfirmed = updatedUser.IsEmailConfirmed;

            currentUser.CreatedAt = updatedUser.CreatedAt;
            currentUser.UpdatedAt = updatedUser.UpdatedAt;
            currentUser.LastLoginAt = updatedUser.LastLoginAt;

            currentUser.IsDeleted = updatedUser.IsDeleted;

            currentUser.Normalize();
        }

        // add or replace user in local users list
        private void UpdateUserInLocalUsersList(UserModel updatedUser)
        {
            if (updatedUser == null)
                return;

            users ??= new List<UserModel>();

            int existingUserIndex = users.FindIndex(user => user.ID == updatedUser.ID);

            if (existingUserIndex >= 0)
                users[existingUserIndex] = updatedUser;
            else users.Add(updatedUser);
        }

        // queue current user save to ServerAPI after short delay
        private void QueueCurrentUserSaveToServerAPI(int delayMilliseconds = 500)
        {
            // cancel previous delayed save request
            currentUserSaveCancellationTokenSource?.Cancel();
            currentUserSaveCancellationTokenSource?.Dispose();

            // create new cancellation token source for current save request
            currentUserSaveCancellationTokenSource = new CancellationTokenSource();
            CancellationToken cancellationToken = currentUserSaveCancellationTokenSource.Token;

            // start delayed save without blocking UI thread
            _ = SaveCurrentUserToServerAPIAfterDelay(delayMilliseconds, cancellationToken);
        }

        // save current user to ServerAPI after delay
        private async Task SaveCurrentUserToServerAPIAfterDelay(
            int delayMilliseconds, CancellationToken cancellationToken)
        {
            try
            {
                // wait before saving to reduce number of requests after fast repeated clicks
                await Task.Delay(delayMilliseconds, cancellationToken);

                // allow only one current user save request at a time
                await currentUserSaveSemaphore.WaitAsync(cancellationToken);

                try
                {
                    // save updated current user data to ServerAPI
                    bool isSaved = await SaveCurrentUserToServerAPI();

                    if (!isSaved)
                        MessageBox.Show("Failed to save shopping list on server.",
                            "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                finally { currentUserSaveSemaphore.Release(); }
            }
            catch (OperationCanceledException) { }
        }
    }
}
