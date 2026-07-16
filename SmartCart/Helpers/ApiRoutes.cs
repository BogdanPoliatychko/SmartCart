namespace SmartCart.Helpers
{
    public static class ApiRoutes
    {
        public const string BaseURL = "https://localhost:5001"; // ServerAPI base endpoint

        public const string Users = BaseURL + "/api/users"; // users API endpoint
        public const string Markets = BaseURL + "/api/markets"; // markets API endpoint
        public const string Products = BaseURL + "/api/products"; // products API endpoint
        public const string ServerState = BaseURL + "/api/server-state"; // server state API endpoint

        // get route to user by ID
        public static string UserById(string userID) => $"{Users}/{userID}";
        // get route to market by ID
        public static string MarketById(string marketID) => $"{Markets}/{marketID}";
        // get route to product by ID
        public static string ProductById(string productID) => $"{Products}/{productID}";

        // get route to user authentication by token
        public static string UserAuthenticationByToken(string authToken) => 
            $"{Users}/login-by-token?authToken={authToken}";

        // save shopping list history from current shopping list
        public static string ShoppingListHistoryFromShoppingList(string userID) =>
            $"{UserById(userID)}/save-shopping-list-history";

        // export current shopping list to PDF
        public static string ExportShoppingListToPdf(string userID) =>
            $"{UserById(userID)}/shopping-list/export/pdf";

        // export current shopping list to user email
        public static string ExportShoppingListToEmail(string userID) =>
            $"{UserById(userID)}/shopping-list/export/email";

        // create Telegram link code for current user
        public static string CreateTelegramLinkCode(string userID) =>
            $"{UserById(userID)}/telegram/link-code";

        // get route to products by category
        public static string ProductsByCategory(int categoryID) =>
            $"{Products}/category/{categoryID}";

        // get route to products by market and category
        public static string ProductsByMarketAndCategory(string marketID, int categoryID) =>
            $"{Products}/market/{marketID}/category/{categoryID}";

        // get route to image upload endpoint
        public static string ImageUpload(string imageType) =>
            $"{BaseURL}/api/images/upload/{imageType}";

        // get full server image URL from relative image path
        public static string ServerImage(string relativeImagePath)
        {
            if (string.IsNullOrWhiteSpace(relativeImagePath))
                return string.Empty;

            relativeImagePath = relativeImagePath.Replace("\\", "/").TrimStart('/');

            return $"{BaseURL}/{relativeImagePath}";
        }
    }
}
