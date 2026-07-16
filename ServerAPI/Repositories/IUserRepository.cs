using ServerAPI.Models;

namespace ServerAPI.Repositories
{
    public interface IUserRepository
    {
        // get all users
        Task<List<UserModel>> GetAllAsync();

        // get user by ID
        Task<UserModel?> GetByIdAsync(string userID);

        // get user by email
        Task<UserModel?> GetByEmailAsync(string email);

        // get user by Telegram chat ID
        Task<UserModel?> GetByTelegramChatIDAsync(long telegramChatID);

        // get user by active Telegram link code
        Task<UserModel?> GetByTelegramLinkCodeAsync(string telegramLinkCode);

        // create new user
        Task<UserModel> CreateAsync(UserModel user);

        // update existing user by ID
        Task<UserModel?> UpdateAsync(string userID, UserModel user);

        // add shopping list history items to user
        Task<UserModel?> AddShoppingListHistoryItemsAsync(string userID,
            List<ShoppingListHistoryItemModel> shoppingListHistoryItems);

        // set Telegram link code for user
        Task<UserModel?> SetTelegramLinkCodeAsync(string userID, string telegramLinkCode,
            DateTime expiresAt);

        // link Telegram chat to user
        Task<UserModel?> LinkTelegramChatAsync(string userID, long telegramChatID);

        // clear shopping list history for user
        Task<UserModel?> ClearShoppingListHistoryAsync(string userID);

        // remove shopping list item for user
        Task<UserModel?> RemoveShoppingListItemAsync(string userID, string productID);

        // unlink Telegram chat from user
        Task<UserModel?> UnlinkTelegramChatAsync(long telegramChatID);

        // delete user by ID
        Task<bool> DeleteAsync(string userID);
    }
}
