using MongoDB.Driver;
using ServerAPI.Data.MongoDB;
using ServerAPI.Models;

namespace ServerAPI.Repositories
{
    public class MongoUserRepository(MongoDbContext mongoDbContext) : IUserRepository
    {
        // users collection
        private readonly IMongoCollection<UserModel> usersCollection = mongoDbContext.Users;

        // get all users
        public async Task<List<UserModel>> GetAllAsync()
        {
            List<UserModel> users = await usersCollection.Find(user => true).ToListAsync();

            foreach (UserModel user in users)
                user.Normalize();

            return users;
        }

        // get user by ID
        public async Task<UserModel?> GetByIdAsync(string userID)
        {
            UserModel? user = await usersCollection
                .Find(user => user.ID == userID).FirstOrDefaultAsync();

            user?.Normalize();

            return user;
        }

        // get user by email
        public async Task<UserModel?> GetByEmailAsync(string email)
        {
            UserModel? user = await usersCollection
                .Find(user => user.Email == email).FirstOrDefaultAsync();

            user?.Normalize();

            return user;
        }

        // get user by Telegram chat ID
        public async Task<UserModel?> GetByTelegramChatIDAsync(long telegramChatID)
        {
            UserModel? user = await usersCollection
                .Find(user => user.TelegramChatID == telegramChatID)
                .FirstOrDefaultAsync();

            user?.Normalize();

            return user;
        }

        // get user by active Telegram link code
        public async Task<UserModel?> GetByTelegramLinkCodeAsync(string telegramLinkCode)
        {
            if (string.IsNullOrWhiteSpace(telegramLinkCode))
                return null;

            DateTime now = DateTime.Now;

            UserModel? user = await usersCollection
                .Find(user => user.TelegramLinkCode == telegramLinkCode &&
                              user.TelegramLinkCodeExpiresAt != null &&
                              user.TelegramLinkCodeExpiresAt > now)
                .FirstOrDefaultAsync();

            user?.Normalize();

            return user;
        }

        // create new user
        public async Task<UserModel> CreateAsync(UserModel user)
        {
            user.Normalize();

            if (string.IsNullOrWhiteSpace(user.ID))
                user.ID = GenerateID();

            user.CreatedAt = DateTime.Now;
            user.UpdatedAt = DateTime.Now;
            user.IsDeleted = false;

            await usersCollection.InsertOneAsync(user);

            return user;
        }

        // update existing user by ID
        public async Task<UserModel?> UpdateAsync(string userID, UserModel updatedUser)
        {
            UserModel? existingUser = await GetByIdAsync(userID);

            if (existingUser == null)
                return null;

            updatedUser.Normalize();

            updatedUser.ID = userID;
            updatedUser.CreatedAt = existingUser.CreatedAt;
            updatedUser.UpdatedAt = DateTime.Now;
            updatedUser.IsDeleted = existingUser.IsDeleted;

            // preserve server-controlled shopping list history during regular user update
            updatedUser.ShoppingListHistoryItems = existingUser.ShoppingListHistoryItems;

            ReplaceOneResult result = await usersCollection.ReplaceOneAsync(
                currentUser => currentUser.ID == userID, updatedUser);

            if (result.MatchedCount == 0)
                return null;

            updatedUser.Normalize();

            return updatedUser;
        }

        // add shopping list history items to user
        public async Task<UserModel?> AddShoppingListHistoryItemsAsync(string userID,
            List<ShoppingListHistoryItemModel> shoppingListHistoryItems)
        {
            UserModel? existingUser = await GetByIdAsync(userID);

            if (existingUser == null)
                return null;

            existingUser.Normalize();

            if (shoppingListHistoryItems == null || shoppingListHistoryItems.Count == 0)
                return existingUser;

            foreach (ShoppingListHistoryItemModel shoppingListHistoryItem in shoppingListHistoryItems)
                shoppingListHistoryItem.Normalize();

            // get previous export group
            List<ShoppingListHistoryItemModel> previousHistoryGroup =
                GetLastShoppingListHistoryGroup(existingUser.ShoppingListHistoryItems);

            // if new export has the same shopping list as previous export, then replace it
            if (AreShoppingListHistoryGroupsEqual(previousHistoryGroup, shoppingListHistoryItems))
            {
                DateTime previousSavedAt = previousHistoryGroup.First().SavedAt;

                List<ShoppingListHistoryItemModel> updatedHistoryItems =
                    [.. existingUser.ShoppingListHistoryItems.Where(item => item.SavedAt != previousSavedAt)];

                updatedHistoryItems.AddRange(shoppingListHistoryItems);

                UpdateDefinition<UserModel> replaceHistoryUpdate = Builders<UserModel>.Update
                    .Set(user => user.ShoppingListHistoryItems, updatedHistoryItems)
                    .Set(user => user.UpdatedAt, DateTime.Now);

                UpdateResult replaceResult = await usersCollection.UpdateOneAsync(
                    user => user.ID == userID, replaceHistoryUpdate);

                if (replaceResult.MatchedCount == 0)
                    return null;

                return await GetByIdAsync(userID);
            }

            // create MongoDB update definition
            UpdateDefinition<UserModel> update = Builders<UserModel>.Update
                .PushEach(user => user.ShoppingListHistoryItems, shoppingListHistoryItems)
                .Set(user => user.UpdatedAt, DateTime.Now);

            // add history items to user shopping list history
            UpdateResult result = await usersCollection.UpdateOneAsync(
                user => user.ID == userID, update);

            if (result.MatchedCount == 0)
                return null;

            return await GetByIdAsync(userID);
        }

        // get last shopping list history group by SavedAt
        private static List<ShoppingListHistoryItemModel> GetLastShoppingListHistoryGroup(
            List<ShoppingListHistoryItemModel> shoppingListHistoryItems)
        {
            if (shoppingListHistoryItems == null || shoppingListHistoryItems.Count == 0)
                return [];

            return [.. shoppingListHistoryItems
                .OrderByDescending(item => item.SavedAt)
                .GroupBy(item => item.SavedAt).First()];
        }

        // compare two shopping list history groups by products, quantities and notes
        private static bool AreShoppingListHistoryGroupsEqual(
            List<ShoppingListHistoryItemModel> firstHistoryGroup,
            List<ShoppingListHistoryItemModel> secondHistoryGroup)
        {
            if (firstHistoryGroup == null || secondHistoryGroup == null)
                return false;

            if (firstHistoryGroup.Count == 0 || secondHistoryGroup.Count == 0)
                return false;

            if (firstHistoryGroup.Count != secondHistoryGroup.Count)
                return false;

            List<string> firstSignatures = [.. firstHistoryGroup
                .Select(CreateShoppingListHistoryItemSignature)
                .OrderBy(signature => signature, StringComparer.Ordinal)];

            List<string> secondSignatures = [.. secondHistoryGroup
                .Select(CreateShoppingListHistoryItemSignature)
                .OrderBy(signature => signature, StringComparer.Ordinal)];

            return firstSignatures.SequenceEqual(secondSignatures);
        }

        // create comparable shopping list history item signature
        private static string CreateShoppingListHistoryItemSignature(ShoppingListHistoryItemModel item)
        {
            if (item == null)
                return string.Empty;

            string productID = item.ProductID?.Trim().ToUpperInvariant() ?? string.Empty;
            string note = item.Note?.Trim() ?? string.Empty;

            return $"{productID}|{item.Quantity}|{note}";
        }

        // set Telegram link code for user
        public async Task<UserModel?> SetTelegramLinkCodeAsync(string userID,
            string telegramLinkCode, DateTime expiresAt)
        {
            // add Telegram fields for user
            UpdateDefinition<UserModel> update = Builders<UserModel>.Update
                .Set(user => user.TelegramLinkCode, telegramLinkCode)
                .Set(user => user.TelegramLinkCodeExpiresAt, expiresAt)
                .Set(user => user.UpdatedAt, DateTime.Now);

            // update user
            UpdateResult result = await usersCollection.UpdateOneAsync(
                user => user.ID == userID, update);

            if (result.MatchedCount == 0)
                return null;

            return await GetByIdAsync(userID);
        }
        
        // link Telegram chat to user
        public async Task<UserModel?> LinkTelegramChatAsync(string userID, long telegramChatID)
        {
            // remove this Telegram chat from another user if it was linked before
            UpdateDefinition<UserModel> unlinkSameChatUpdate = Builders<UserModel>.Update
                .Set(user => user.TelegramChatID, null)
                .Set(user => user.UpdatedAt, DateTime.Now);

            await usersCollection.UpdateManyAsync(
                user => user.TelegramChatID == telegramChatID,
                unlinkSameChatUpdate);

            // link Telegram chat to selected user and clear one-time code
            UpdateDefinition<UserModel> linkUpdate = Builders<UserModel>.Update
                .Set(user => user.TelegramChatID, telegramChatID)
                .Set(user => user.TelegramLinkCode, string.Empty)
                .Set(user => user.TelegramLinkCodeExpiresAt, null)
                .Set(user => user.UpdatedAt, DateTime.Now);

            // update user
            UpdateResult result = await usersCollection.UpdateOneAsync(
                user => user.ID == userID, linkUpdate);

            if (result.MatchedCount == 0)
                return null;

            return await GetByIdAsync(userID);
        }

        // clear shopping list history for user
        public async Task<UserModel?> ClearShoppingListHistoryAsync(string userID)
        {
            UserModel? existingUser = await GetByIdAsync(userID);

            if (existingUser == null)
                return null;

            // create MongoDB update definition with empty shopping list history for user
            UpdateDefinition<UserModel> update = Builders<UserModel>.Update
                .Set(user => user.ShoppingListHistoryItems, [])
                .Set(user => user.UpdatedAt, DateTime.Now);

            // add history items to user shopping list history
            UpdateResult result = await usersCollection.UpdateOneAsync(
                user => user.ID == userID, update);

            if (result.MatchedCount == 0)
                return null;

            return await GetByIdAsync(userID);
        }

        // remove shopping list item for user
        public async Task<UserModel?> RemoveShoppingListItemAsync(string userID, string productID)
        {
            if (string.IsNullOrWhiteSpace(userID) || string.IsNullOrWhiteSpace(productID))
                return null;

            // get existing user by ID
            UserModel? existingUser = await GetByIdAsync(userID);

            if (existingUser == null)
                return null;

            // create MongoDB update definition
            UpdateDefinition<UserModel> update = Builders<UserModel>.Update
                .PullFilter(user => user.ShoppingListItems,
                    shoppingListItem => shoppingListItem.ProductID == productID)
                .Set(user => user.UpdatedAt, DateTime.Now);

            // remove shopping list item from user
            UpdateResult result = await usersCollection.UpdateOneAsync(
                user => user.ID == userID, update);

            if (result.MatchedCount == 0)
                return null;

            return await GetByIdAsync(userID);
        }

        // unlink Telegram chat from user
        public async Task<UserModel?> UnlinkTelegramChatAsync(long telegramChatID)
        {
            // get user by Telegram chat ID
            UserModel? existingUser = await GetByTelegramChatIDAsync(telegramChatID);

            if (existingUser == null)
                return null;

            // delete all Telegram fields for user
            UpdateDefinition<UserModel> update = Builders<UserModel>.Update
                .Set(user => user.TelegramChatID, null)
                .Set(user => user.TelegramLinkCode, string.Empty)
                .Set(user => user.TelegramLinkCodeExpiresAt, null)
                .Set(user => user.UpdatedAt, DateTime.Now);

            // update user
            UpdateResult result = await usersCollection.UpdateOneAsync(
                user => user.TelegramChatID == telegramChatID, update);

            if (result.MatchedCount == 0)
                return null;

            return await GetByIdAsync(existingUser.ID);
        }

        // delete user by ID
        public async Task<bool> DeleteAsync(string userID)
        {
            DeleteResult result = await usersCollection.DeleteOneAsync(
                user => user.ID == userID);

            return result.DeletedCount > 0;
        }

        // generate unique user ID
        private static string GenerateID() => Guid.NewGuid().ToString("N")[..16].ToUpperInvariant();
    }
}
