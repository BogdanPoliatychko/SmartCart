using ServerAPI.Models;

namespace ServerAPI.Services.Email
{
    public interface IEmailService
    {
        // send email to recipient
        Task SendEmailAsync(string recipientEmail, string subject, string body, bool isHtml = true);

        // send welcome email to new user
        Task SendWelcomeEmailAsync(UserModel user);

        // send current shopping list to user's email
        Task SendShoppingListEmailAsync(UserModel user,
            List<ShoppingListHistoryItemModel> shoppingListHistoryItems);
    }
}
