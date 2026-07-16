using ServerAPI.Models;

namespace ServerAPI.Services.Pdf
{
    public interface IShoppingListPdfService
    {
        // generate shopping list PDF file
        byte[] GenerateShoppingListPdf(UserModel user,
            List<ShoppingListHistoryItemModel> shoppingListHistoryItems);
    }
}
