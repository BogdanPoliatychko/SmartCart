using Microsoft.Extensions.Options;
using ServerAPI.Models;
using ServerAPI.Repositories;
using ServerAPI.Services.Email;
using ServerAPI.Services.Pdf;
using ServerAPI.Settings;
using System.Globalization;
using System.Text;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace ServerAPI.Services.Telegram
{
    public class SmartCartTelegramBotService : BackgroundService
    {
        private readonly TelegramBotSettings telegramBotSettings; // Telegram bot settings
        private readonly IServiceScopeFactory serviceScopeFactory; // service scope factory
        private readonly ILogger<SmartCartTelegramBotService> logger; // logger

        private readonly TelegramBotClient? botClient; // Telegram bot client
        private readonly IWebHostEnvironment webHostEnvironment; // web host environment

        // Telegram callback prefix for removing shopping list item
        private const string RemoveShoppingListItemCallbackPrefix = "rm:";

        // initialize Telegram bot background service
        public SmartCartTelegramBotService(IOptions<TelegramBotSettings> telegramBotOptions,
            IServiceScopeFactory serviceScopeFactory, IWebHostEnvironment webHostEnvironment,
            ILogger<SmartCartTelegramBotService> logger)
        {
            telegramBotSettings = telegramBotOptions.Value;
            this.serviceScopeFactory = serviceScopeFactory;
            this.webHostEnvironment = webHostEnvironment;
            this.logger = logger;

            if (telegramBotSettings.IsEnabled &&
                !string.IsNullOrWhiteSpace(telegramBotSettings.BotToken))
                botClient = new TelegramBotClient(telegramBotSettings.BotToken);
        }

        // Telegram current shopping list item data
        private sealed class TelegramShoppingListItemData
        {
            public int Number { get; set; } // item number in shopping list
            public ShoppingListItemModel ShoppingListItem { get; set; } // shopping list item
            public ProductModel Product { get; set; } // product data
            public MarketModel? Market { get; set; } // market data
            public decimal UnitPrice { get; set; } // actual unit price
            public decimal TotalPrice { get; set; } // total item price

            // default constructor
            public TelegramShoppingListItemData()
            {
                Number = 0;
                ShoppingListItem = new ShoppingListItemModel();
                Product = new ProductModel();
                Market = null;
                UnitPrice = 0;
                TotalPrice = 0;
            }
        }

        // run Telegram bot long polling
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!telegramBotSettings.IsEnabled)
            {
                logger.LogInformation("Smart Cart Telegram bot is disabled.");
                return;
            }

            if (botClient == null)
            {
                logger.LogWarning("Smart Cart Telegram bot token is empty.");
                return;
            }

            // get Telegram bot information
            User botInfo = await botClient.GetMe(cancellationToken: stoppingToken);

            logger.LogInformation("Smart Cart Telegram bot started as @{BotUsername}\n", botInfo.Username);

            int? offset = null;
            // poll Telegram updates until service is stopped
            while (!stoppingToken.IsCancellationRequested)
                try
                {
                    // get new Telegram updates
                    Update[] updates = await botClient.GetUpdates(
                        offset: offset, timeout: 30, cancellationToken: stoppingToken);

                    // process all received updates
                    foreach (Update update in updates)
                    {
                        offset = update.Id + 1;

                        // handle Telegram update
                        try { await HandleUpdateAsync(update, stoppingToken); }
                        catch (Exception ex)
                        {
                            logger.LogError(ex, 
                                "Telegram update handling failed. Update ID: {UpdateID}", update.Id);
                        }
                    }
                }
                catch (OperationCanceledException) { break; }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Telegram bot polling failed.");

                    await Task.Delay(3000, stoppingToken);
                }
        }

        // handle Telegram update
        private async Task HandleUpdateAsync(Update update, CancellationToken cancellationToken)
        {
            if (update.CallbackQuery != null)
            {
                await HandleCallbackQueryAsync(update.CallbackQuery, cancellationToken);
                return;
            }

            Message? message = update.Message;

            if (message?.Text == null)
                return;

            long chatID = message.Chat.Id;
            string messageText = message.Text.Trim();

            // Telegram menu options
            if (messageText.StartsWith("/start", StringComparison.OrdinalIgnoreCase))
            {
                await SendStartMessageAsync(chatID, cancellationToken);
                return;
            }
            if (messageText.StartsWith("/connect", StringComparison.OrdinalIgnoreCase))
            {
                await ConnectTelegramChatAsync(chatID, messageText, cancellationToken);
                return;
            }
            if (messageText.Equals("🛒 Shopping List (short)", StringComparison.OrdinalIgnoreCase) ||
                messageText.Equals("/list", StringComparison.OrdinalIgnoreCase))
            {
                await SendCurrentShoppingListShortAsync(chatID, cancellationToken);
                return;
            }
            if (messageText.Equals("🧾 Shopping List (full)", StringComparison.OrdinalIgnoreCase) ||
                messageText.Equals("/list_full", StringComparison.OrdinalIgnoreCase))
            {
                await SendCurrentShoppingListFullAsync(chatID, cancellationToken);
                return;
            }
            if (messageText.Equals("🖼 Shopping List (short) + Images", StringComparison.OrdinalIgnoreCase) ||
                messageText.Equals("/list_images", StringComparison.OrdinalIgnoreCase))
            {
                await SendCurrentShoppingListShortWithImagesAsync(chatID, cancellationToken);
                return;
            }
            if (messageText.Equals("✅ Cross off Shopping List item", StringComparison.OrdinalIgnoreCase) ||
                messageText.Equals("/remove", StringComparison.OrdinalIgnoreCase))
            {
                await SendShoppingListRemoveItemMenuAsync(chatID, cancellationToken);
                return;
            }
            if (messageText.Equals("📜 History (short)", StringComparison.OrdinalIgnoreCase) ||
                messageText.Equals("/history", StringComparison.OrdinalIgnoreCase))
            {
                await SendShoppingListHistoryShortAsync(chatID, cancellationToken);
                return;
            }
            if (messageText.Equals("📚 History (full)", StringComparison.OrdinalIgnoreCase) ||
                messageText.Equals("/history_full", StringComparison.OrdinalIgnoreCase))
            {
                await SendShoppingListHistoryFullAsync(chatID, cancellationToken);
                return;
            }
            if (messageText.Equals("📄 Send PDF", StringComparison.OrdinalIgnoreCase) ||
                messageText.Equals("/send_pdf", StringComparison.OrdinalIgnoreCase))
            {
                await SendCurrentShoppingListPdfAsync(chatID, cancellationToken);
                return;
            }
            if (messageText.Equals("📩 Send Email", StringComparison.OrdinalIgnoreCase) ||
                messageText.Equals("/send_email", StringComparison.OrdinalIgnoreCase))
            {
                await SendCurrentShoppingListEmailAsync(chatID, cancellationToken);
                return;
            }
            if (messageText.Equals("⛓️‍💥 Disconnect", StringComparison.OrdinalIgnoreCase) ||
                messageText.Equals("/disconnect", StringComparison.OrdinalIgnoreCase))
            {
                await DisconnectTelegramChatAsync(chatID, cancellationToken);
                return;
            }

            // create main menu keyboard
            await botClient!.SendMessage(chatID, "Unknown command. Use /start.",
                replyMarkup: CreateMainKeyboard(), cancellationToken: cancellationToken);
        }

        // send start message
        private async Task SendStartMessageAsync(long chatID, CancellationToken cancellationToken)
        {
            string message =
                "👋 Welcome to Smart Cart Telegram Bot!\n\n" +
                "To connect your Smart Cart account:\n" +
                "1. Open Smart Cart desktop app.\n" +
                "2. Generate Telegram link code.\n" +
                "3. Send the code here like this:\n\n" +
                "/connect 123456\n\n" +
                "After connection, you can use:\n" +
                "/list — short current shopping list\n" +
                "/list_full — full current shopping list\n" +
                "/list_images — short current shopping list with product images\n" +
                "/remove — cross off item from current shopping list\n" +
                "/history — short shopping list history\n" +
                "/history_full — full shopping list history\n" +
                "/send_pdf — send current shopping list as PDF\n" +
                "/send_email — send current shopping list to your email\n\n" +
                "/disconnect — disconnect Telegram from your Smart Cart account";

            await botClient!.SendMessage(chatID, message,
                replyMarkup: CreateMainKeyboard(), cancellationToken: cancellationToken);
        }

        // connect Telegram chat to Smart Cart user
        private async Task ConnectTelegramChatAsync(long chatID, string messageText,
            CancellationToken cancellationToken)
        {
            // check if link code was provided
            string[] parts = messageText.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2)
            {
                await botClient!.SendMessage(chatID, "Please send link code like this:\n/connect 123456",
                    cancellationToken: cancellationToken);
                return;
            }

            // get Telegram link code from command
            string telegramLinkCode = parts[1].Trim();

            // create service scope for repository access
            using IServiceScope scope = serviceScopeFactory.CreateScope();
            // get user repository from service scope
            IUserRepository userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();
            // get user by Telegram link code
            UserModel? user = await userRepository.GetByTelegramLinkCodeAsync(telegramLinkCode);

            if (user == null)
            {
                await botClient!.SendMessage(
                    chatID, "Invalid or expired link code.\nGenerate a new code in Smart Cart app.",
                    cancellationToken: cancellationToken);
                return;
            }

            // link Telegram chat ID to user account
            UserModel? linkedUser = await userRepository.LinkTelegramChatAsync(user.ID, chatID);

            if (linkedUser == null)
            {
                await botClient!.SendMessage(chatID, "Could not link Telegram account.\nTry again later.",
                    cancellationToken: cancellationToken);
                return;
            }

            string firstName = string.IsNullOrWhiteSpace(linkedUser.FirstName)
                ? "user" : linkedUser.FirstName;
            string lastName = string.IsNullOrWhiteSpace(linkedUser.LastName)
                ? "" : linkedUser.LastName;

            // send successful connection message with main keyboard
            await botClient!.SendMessage(
                chatID, $"✅ Telegram connected to Smart Cart account:\n\n{firstName} {lastName}",
                replyMarkup: CreateMainKeyboard(), cancellationToken: cancellationToken);
        }

        // handle Telegram callback query
        private async Task HandleCallbackQueryAsync(CallbackQuery callbackQuery,
            CancellationToken cancellationToken)
        {
            if (callbackQuery == null)
                return;

            string callbackData = callbackQuery.Data ?? string.Empty;

            // handle remove shopping list item callback
            if (callbackData.StartsWith(RemoveShoppingListItemCallbackPrefix, StringComparison.OrdinalIgnoreCase))
            {
                string productID = callbackData[RemoveShoppingListItemCallbackPrefix.Length..];

                // remove shopping list item from Telegram
                await RemoveShoppingListItemFromTelegramAsync(callbackQuery, productID, cancellationToken);
                return;
            }

            // answer unknown callback action
            await botClient!.AnswerCallbackQuery(callbackQuery.Id,
                "Unknown action.", cancellationToken: cancellationToken);
        }

        // send shopping list remove item menu
        private async Task SendShoppingListRemoveItemMenuAsync(long chatID, CancellationToken cancellationToken)
        {
            using IServiceScope scope = serviceScopeFactory.CreateScope();

            // get required repositories from service scope
            IUserRepository userRepository =
                scope.ServiceProvider.GetRequiredService<IUserRepository>();
            IProductRepository productRepository =
                scope.ServiceProvider.GetRequiredService<IProductRepository>();
            IMarketRepository marketRepository =
                scope.ServiceProvider.GetRequiredService<IMarketRepository>();

            // get connected user by Telegram chat ID
            UserModel? user = await userRepository.GetByTelegramChatIDAsync(chatID);

            if (user == null)
            {
                await SendNotConnectedMessageAsync(chatID, cancellationToken);
                return;
            }

            user.Normalize();

            // get current shopping list items with product and market data
            List<TelegramShoppingListItemData> items =
                await GetCurrentShoppingListItemsDataAsync(user, productRepository, marketRepository);

            if (items.Count == 0)
            {
                await botClient!.SendMessage(chatID, "🛒 Your shopping list is empty.",
                    replyMarkup: CreateMainKeyboard(), cancellationToken: cancellationToken);
                return;
            }

            StringBuilder message = new();

            message.AppendLine("✅ Choose item to cross off:");
            message.AppendLine();

            // add shopping list items preview
            decimal totalPrice = items.Sum(item => item.TotalPrice);
            foreach (TelegramShoppingListItemData itemData in items)
            {
                ProductModel product = itemData.Product;
                MarketModel? market = itemData.Market;
                ShoppingListItemModel shoppingListItem = itemData.ShoppingListItem;

                int indentSpaces = itemData.Number.ToString().Length + 4;
                string indent = new(' ', indentSpaces);

                message.AppendLine($"{itemData.Number}. {product.Name}");
                message.AppendLine($"{indent}{market?.Name ?? "Unknown market"}  ·  " +
                    $"{FormatCategory(product.Category)}");
                message.AppendLine($"{indent}Qty:  {shoppingListItem.Quantity}");
                message.AppendLine($"{indent}Price:  {FormatPrice(itemData.UnitPrice)}");

                if (shoppingListItem.Quantity > 1)
                    message.AppendLine($"{indent}Total:  {FormatPrice(itemData.TotalPrice)}");

                if (product.HasDiscount && product.IsDiscountActive())
                    message.AppendLine($"{indent}Discount:  -{FormatPercent(product.DiscountPercent)}");

                message.AppendLine();
            }
            message.AppendLine($"Total cost:  {FormatPrice(totalPrice)}");

            InlineKeyboardMarkup inlineKeyboard = CreateShoppingListRemoveInlineKeyboard(items);

            // send remove item menu with inline keyboard
            await botClient!.SendMessage(chatID, message.ToString().Trim(),
                replyMarkup: inlineKeyboard, cancellationToken: cancellationToken);
        }

        // create inline keyboard for removing shopping list items
        private static InlineKeyboardMarkup CreateShoppingListRemoveInlineKeyboard(
            List<TelegramShoppingListItemData> items)
        {
            List<InlineKeyboardButton[]> keyboardRows = [];

            // create remove button for each shopping list item
            foreach (TelegramShoppingListItemData itemData in items)
            {
                string productID = itemData.ShoppingListItem.ProductID;

                if (string.IsNullOrWhiteSpace(productID))
                    continue;

                string buttonText =
                    $"✅ {itemData.Number}. {CreateShortTelegramButtonText(itemData.Product.Name)}";

                string callbackData = $"{RemoveShoppingListItemCallbackPrefix}{productID}";

                // add remove button row to keyboard
                keyboardRows.Add([ InlineKeyboardButton.WithCallbackData(buttonText, callbackData) ]);
            }

            return new InlineKeyboardMarkup(keyboardRows);
        }

        // create short text for Telegram inline button
        private static string CreateShortTelegramButtonText(string text, int maxLength = 32)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "Product";

            string trimmedText = text.Trim();

            if (trimmedText.Length <= maxLength)
                return trimmedText;

            // return shortened text with ellipsis
            return string.Concat(trimmedText.AsSpan(0, maxLength - 3), "...");
        }

        // remove shopping list item from Telegram callback
        private async Task RemoveShoppingListItemFromTelegramAsync(CallbackQuery callbackQuery,
            string productID, CancellationToken cancellationToken)
        {
            if (callbackQuery?.Message == null)
                return;

            // get Telegram chat ID
            long chatID = callbackQuery.Message.Chat.Id;

            if (string.IsNullOrWhiteSpace(productID))
            {
                await botClient!.AnswerCallbackQuery(callbackQuery.Id,
                    "Product was not found.", cancellationToken: cancellationToken);
                return;
            }

            using IServiceScope scope = serviceScopeFactory.CreateScope();

            // get required repositories from service scope
            IUserRepository userRepository =
                scope.ServiceProvider.GetRequiredService<IUserRepository>();
            IProductRepository productRepository =
                scope.ServiceProvider.GetRequiredService<IProductRepository>();

            // get connected user by Telegram chat ID
            UserModel? user = await userRepository.GetByTelegramChatIDAsync(chatID);

            // stop if Telegram chat is not connected
            if (user == null)
            {
                await botClient!.AnswerCallbackQuery(callbackQuery.Id,
                    "Smart Cart account is not connected.", cancellationToken: cancellationToken);

                await SendNotConnectedMessageAsync(chatID, cancellationToken);
                return;
            }

            user.Normalize();

            // find shopping list item to remove
            ShoppingListItemModel? shoppingListItemToRemove =
                user.ShoppingListItems?.FirstOrDefault(item => item.ProductID == productID);

            // show message if item was already removed
            if (shoppingListItemToRemove == null)
            {
                await botClient!.AnswerCallbackQuery(callbackQuery.Id,
                    "This item is already removed.",
                    cancellationToken: cancellationToken);

                await SendShoppingListRemoveItemMenuAsync(chatID, cancellationToken);
                return;
            }

            // get product data for response message
            ProductModel? product = await productRepository.GetByIdAsync(productID);
            string productName = product?.Name ?? "Product";

            // remove shopping list item from user
            UserModel? updatedUser = await userRepository.RemoveShoppingListItemAsync(user.ID, productID);

            // show warning if item could not be removed
            if (updatedUser == null)
            {
                await botClient!.AnswerCallbackQuery(callbackQuery.Id, "Item could not be removed.",
                    cancellationToken: cancellationToken);

                await botClient!.SendMessage(chatID, "Item could not be removed from your shopping list.",
                    replyMarkup: CreateMainKeyboard(), cancellationToken: cancellationToken);

                return;
            }

            updatedUser.Normalize();

            // answer callback query with removed product name
            await botClient!.AnswerCallbackQuery(callbackQuery.Id,
                $"Removed: {productName}", cancellationToken: cancellationToken);

            // show empty shopping list message if removed item was the last one
            if (updatedUser.ShoppingListItems == null || updatedUser.ShoppingListItems.Count == 0)
            {
                await botClient!.SendMessage(chatID,
                    $"✅ Removed: {productName}\n\n🛒 Your shopping list is now empty.",
                    replyMarkup: CreateMainKeyboard(), cancellationToken: cancellationToken);
                return;
            }

            // send successful remove message
            await botClient!.SendMessage(chatID, $"✅ Removed: {productName}",
                cancellationToken: cancellationToken);

            await SendShoppingListRemoveItemMenuAsync(chatID, cancellationToken);
        }

        // get current shopping list items with product and market data
        private static async Task<List<TelegramShoppingListItemData>> GetCurrentShoppingListItemsDataAsync(
            UserModel user, IProductRepository productRepository, IMarketRepository marketRepository)
        {
            List<TelegramShoppingListItemData> result = [];

            if (user.ShoppingListItems == null || user.ShoppingListItems.Count == 0)
                return result;

            int itemNumber = 1;
            // process user's shopping list items
            foreach (ShoppingListItemModel shoppingListItem in user.ShoppingListItems)
            {
                if (shoppingListItem == null || string.IsNullOrWhiteSpace(shoppingListItem.ProductID))
                    continue;

                // get product data by shopping list item product ID
                ProductModel? product = await productRepository.GetByIdAsync(shoppingListItem.ProductID);

                if (product == null)
                    continue;

                // get product market data
                MarketModel? market = string.IsNullOrWhiteSpace(product.MarketID)
                    ? null : await marketRepository.GetByIdAsync(product.MarketID);

                decimal unitPrice = product.GetActualPrice();
                decimal totalPrice = unitPrice * shoppingListItem.Quantity;

                // add prepared Telegram shopping list item data
                result.Add(new TelegramShoppingListItemData
                {
                    Number = itemNumber,
                    ShoppingListItem = shoppingListItem,
                    Product = product,
                    Market = market,
                    UnitPrice = unitPrice,
                    TotalPrice = totalPrice
                });

                itemNumber++;
            }

            return result;
        }

        // send short current shopping list
        private async Task SendCurrentShoppingListShortAsync(long chatID,
            CancellationToken cancellationToken)
        {
            using IServiceScope scope = serviceScopeFactory.CreateScope();

            // get required repositories from service scope
            IUserRepository userRepository =
                scope.ServiceProvider.GetRequiredService<IUserRepository>();
            IProductRepository productRepository =
                scope.ServiceProvider.GetRequiredService<IProductRepository>();
            IMarketRepository marketRepository =
                scope.ServiceProvider.GetRequiredService<IMarketRepository>();

            // get connected user by Telegram chat ID
            UserModel? user = await userRepository.GetByTelegramChatIDAsync(chatID);

            if (user == null)
            {
                await SendNotConnectedMessageAsync(chatID, cancellationToken);
                return;
            }

            user.Normalize();

            // get current shopping list items with product and market data
            List<TelegramShoppingListItemData> items =
                await GetCurrentShoppingListItemsDataAsync(user, productRepository, marketRepository);

            if (items.Count == 0)
            {
                await botClient!.SendMessage(chatID, "🛒 Your shopping list is empty.",
                    replyMarkup: CreateMainKeyboard(), cancellationToken: cancellationToken);
                return;
            }

            StringBuilder message = new();

            message.AppendLine("🛒 Smart Cart Shopping List");
            message.AppendLine();

            decimal totalPrice = items.Sum(item => item.TotalPrice);

            // add shopping list items
            foreach (TelegramShoppingListItemData itemData in items)
            {
                ProductModel product = itemData.Product;
                MarketModel? market = itemData.Market;
                ShoppingListItemModel shoppingListItem = itemData.ShoppingListItem;

                int indentSpaces = itemData.Number.ToString().Length + 4;
                string indent = new(' ', indentSpaces);

                message.AppendLine($"{itemData.Number}. {product.Name}");
                message.AppendLine($"{indent}{market?.Name ?? "Unknown market"}  ·  " +
                    $"{FormatCategory(product.Category)}");
                message.AppendLine($"{indent}Qty:  {shoppingListItem.Quantity}");
                message.AppendLine($"{indent}Price:  {FormatPrice(itemData.UnitPrice)}");

                if (shoppingListItem.Quantity > 1)
                    message.AppendLine($"{indent}Total:  {FormatPrice(itemData.TotalPrice)}");

                if (product.HasDiscount && product.IsDiscountActive())
                    message.AppendLine($"{indent}Discount:  -{FormatPercent(product.DiscountPercent)}");

                message.AppendLine();
            }

            message.AppendLine($"Total cost:  {FormatPrice(totalPrice)}");

            await SendLongMessageAsync(chatID, message.ToString(), cancellationToken);
        }

        // send full current shopping list with nutrition data
        private async Task SendCurrentShoppingListFullAsync(long chatID,
            CancellationToken cancellationToken)
        {
            using IServiceScope scope = serviceScopeFactory.CreateScope();

            // get required repositories from service scope
            IUserRepository userRepository =
                scope.ServiceProvider.GetRequiredService<IUserRepository>();
            IProductRepository productRepository =
                scope.ServiceProvider.GetRequiredService<IProductRepository>();
            IMarketRepository marketRepository =
                scope.ServiceProvider.GetRequiredService<IMarketRepository>();

            // get connected user by Telegram chat ID
            UserModel? user = await userRepository.GetByTelegramChatIDAsync(chatID);

            if (user == null)
            {
                await SendNotConnectedMessageAsync(chatID, cancellationToken);
                return;
            }

            user.Normalize();

            // get current shopping list items with product and market data
            List<TelegramShoppingListItemData> items =
                await GetCurrentShoppingListItemsDataAsync(user, productRepository, marketRepository);

            if (items.Count == 0)
            {
                await botClient!.SendMessage(chatID, "🛒 Your shopping list is empty.",
                    replyMarkup: CreateMainKeyboard(), cancellationToken: cancellationToken);
                return;
            }

            StringBuilder message = new();

            message.AppendLine("🧾 Smart Cart Shopping List — Full");
            message.AppendLine();

            // add full shopping list items
            foreach (TelegramShoppingListItemData itemData in items)
            {
                AppendCurrentShoppingListFullItem(message, itemData);
                message.AppendLine();
            }

            decimal totalPrice = items.Sum(item => item.TotalPrice);

            message.AppendLine($"Total cost:  {FormatPrice(totalPrice)}");
            message.AppendLine($"Total nutrition:  {CreateCurrentTotalNutritionSummaryText(items)}");

            await SendLongMessageAsync(chatID, message.ToString(), cancellationToken);
        }

        // append full current shopping list item
        private static void AppendCurrentShoppingListFullItem(StringBuilder message,
            TelegramShoppingListItemData itemData)
        {
            // get item data
            ProductModel product = itemData.Product;
            MarketModel? market = itemData.Market;
            ShoppingListItemModel shoppingListItem = itemData.ShoppingListItem;

            int indentSpaces = itemData.Number.ToString().Length + 4;
            string indent = new(' ', indentSpaces);

            message.AppendLine($"{itemData.Number}. {product.Name}");
            message.AppendLine($"{indent}{market?.Name ?? "Unknown market"}  ·  {FormatCategory(product.Category)}");
            message.AppendLine($"{indent}Package:  {FormatPackageSize(product.PackageSize, product.Unit)}");

            int? packageCalories = CalculateCurrentPackageCalories(product);
            if (packageCalories.HasValue)
                message.AppendLine($"{indent}Package calories:  {packageCalories.Value} kcal");

            message.AppendLine($"{indent}{CreateCurrentNutritionPer100gText(product)}");

            message.AppendLine($"{indent}Qty:  {shoppingListItem.Quantity}");

            if (product.HasDiscount && product.IsDiscountActive())
            {
                message.AppendLine($"{indent}Old price:  {FormatPrice(product.Price)}");
                message.AppendLine($"{indent}Discount:  -{FormatPercent(product.DiscountPercent)}");
                message.AppendLine($"{indent}Price:  {FormatPrice(itemData.UnitPrice)}");
            }
            else message.AppendLine($"{indent}Price:  {FormatPrice(itemData.UnitPrice)}");

            if (shoppingListItem.Quantity > 1)
                message.AppendLine($"{indent}Total:  {FormatPrice(itemData.TotalPrice)}");
        }

        // send short current shopping list with product images
        private async Task SendCurrentShoppingListShortWithImagesAsync(long chatID,
            CancellationToken cancellationToken)
        {
            using IServiceScope scope = serviceScopeFactory.CreateScope();

            // get required repositories from service scope
            IUserRepository userRepository =
                scope.ServiceProvider.GetRequiredService<IUserRepository>();
            IProductRepository productRepository =
                scope.ServiceProvider.GetRequiredService<IProductRepository>();
            IMarketRepository marketRepository =
                scope.ServiceProvider.GetRequiredService<IMarketRepository>();

            // get connected user by Telegram chat ID
            UserModel? user = await userRepository.GetByTelegramChatIDAsync(chatID);

            if (user == null)
            {
                await SendNotConnectedMessageAsync(chatID, cancellationToken);
                return;
            }

            user.Normalize();

            // get current shopping list items with product and market data
            List<TelegramShoppingListItemData> items =
                await GetCurrentShoppingListItemsDataAsync(user, productRepository, marketRepository);

            if (items.Count == 0)
            {
                await botClient!.SendMessage(chatID, "🛒 Your shopping list is empty.",
                    replyMarkup: CreateMainKeyboard(), cancellationToken: cancellationToken);
                return;
            }

            // send list header before images
            await botClient!.SendMessage(chatID,
                $"🖼 Smart Cart Shopping List with images\nItems: {items.Count}",
                cancellationToken: cancellationToken);

            // send every product as separate image message
            foreach (TelegramShoppingListItemData itemData in items)
            {
                await SendCurrentShoppingListItemWithImageAsync(chatID, itemData, cancellationToken);

                // small delay to avoid sending many media messages too aggressively
                await Task.Delay(150, cancellationToken);
            }

            decimal totalPrice = items.Sum(item => item.TotalPrice);

            // send total cost and main keyboard
            await botClient!.SendMessage(chatID,
                $"Total cost:  {FormatPrice(totalPrice)}",
                replyMarkup: CreateMainKeyboard(),
                cancellationToken: cancellationToken);
        }

        // send one current shopping list item with image
        private async Task SendCurrentShoppingListItemWithImageAsync(long chatID,
            TelegramShoppingListItemData itemData, CancellationToken cancellationToken)
        {
            // create product image caption
            string caption = CreateCurrentShoppingListShortImageCaption(itemData);

            byte[]? imageBytes = GetProductImageBytes(itemData.Product.Image);

            // send text message if image is missing
            if (imageBytes == null || imageBytes.Length == 0)
            {
                await botClient!.SendMessage(chatID,
                    "🖼 No product image available\n\n" + caption,
                    cancellationToken: cancellationToken);
                return;
            }

            await using MemoryStream imageStream = new(imageBytes);

            // send product image with caption
            await botClient!.SendPhoto(
                chatId: chatID, photo: InputFile.FromStream(imageStream),
                caption: caption, cancellationToken: cancellationToken);
        }

        // create short caption for current shopping list item with image
        private static string CreateCurrentShoppingListShortImageCaption(
            TelegramShoppingListItemData itemData)
        {
            // get item data
            ProductModel product = itemData.Product;
            MarketModel? market = itemData.Market;
            ShoppingListItemModel shoppingListItem = itemData.ShoppingListItem;

            StringBuilder caption = new();

            caption.AppendLine($"{itemData.Number}. {product.Name}");
            caption.AppendLine($"{market?.Name ?? "Unknown market"}  ·  {FormatCategory(product.Category)}");
            caption.AppendLine($"Qty:  {shoppingListItem.Quantity}");
            caption.AppendLine($"Price:  {FormatPrice(itemData.UnitPrice)}");

            if (shoppingListItem.Quantity > 1)
                caption.AppendLine($"Total:  {FormatPrice(itemData.TotalPrice)}");

            if (product.HasDiscount && product.IsDiscountActive())
            {
                caption.AppendLine($"Old price:  {FormatPrice(product.Price)}");
                caption.AppendLine($"Discount:  -{FormatPercent(product.DiscountPercent)}");
            }

            // return final caption
            return caption.ToString().Trim();
        }

        // read product image bytes from wwwroot
        private byte[]? GetProductImageBytes(string relativeImagePath) =>
            GetImageBytesFromWwwRoot(relativeImagePath);

        // read image bytes from wwwroot by relative path
        private byte[]? GetImageBytesFromWwwRoot(string relativeImagePath)
        {
            if (string.IsNullOrWhiteSpace(relativeImagePath))
                return null;

            string webRootPath = webHostEnvironment.WebRootPath;

            if (string.IsNullOrWhiteSpace(webRootPath))
                webRootPath = Path.Combine(webHostEnvironment.ContentRootPath, "wwwroot");

            string normalizedRelativePath = relativeImagePath
                .Replace('/', Path.DirectorySeparatorChar)
                .Replace('\\', Path.DirectorySeparatorChar)
                .TrimStart(Path.DirectorySeparatorChar);

            string fullRootPath = Path.GetFullPath(webRootPath);

            string fullImagePath = Path.GetFullPath(
                Path.Combine(fullRootPath, normalizedRelativePath));

            if (!fullImagePath.StartsWith(fullRootPath, StringComparison.OrdinalIgnoreCase))
                return null;

            if (!File.Exists(fullImagePath))
                return null;

            return File.ReadAllBytes(fullImagePath);
        }

        // send short shopping list history
        private async Task SendShoppingListHistoryShortAsync(long chatID,
            CancellationToken cancellationToken)
        {
            using IServiceScope scope = serviceScopeFactory.CreateScope();

            // get user repository from service scope
            IUserRepository userRepository =
                scope.ServiceProvider.GetRequiredService<IUserRepository>();

            // get connected user by Telegram chat ID
            UserModel? user = await userRepository.GetByTelegramChatIDAsync(chatID);
            if (user == null)
            {
                await SendNotConnectedMessageAsync(chatID, cancellationToken);
                return;
            }

            user.Normalize();

            if (user.ShoppingListHistoryItems.Count == 0)
            {
                await botClient!.SendMessage(chatID, "📜 Your shopping list history is empty.",
                    replyMarkup: CreateMainKeyboard(), cancellationToken: cancellationToken);
                return;
            }

            // group history items by export/save date
            List<IGrouping<DateTime, ShoppingListHistoryItemModel>> historyGroups =
                GetShoppingListHistoryGroups(user);

            StringBuilder message = new();

            message.AppendLine("📜 Shopping List History — Short");
            message.AppendLine();


            // add every history group
            int groupNumber = historyGroups.Count;
            foreach (IGrouping<DateTime, ShoppingListHistoryItemModel> historyGroup in historyGroups)
            {
                foreach (ShoppingListHistoryItemModel item in historyGroup)
                    item.Normalize();

                decimal totalPrice = historyGroup.Sum(item => item.TotalPriceSnapshot);

                int indentSpaces = groupNumber.ToString().Length + 4;
                string indent = new(' ', indentSpaces);

                message.AppendLine($"{groupNumber}. Exported at:  " +
                    $"{historyGroup.Key.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture)}");
                message.AppendLine($"{indent}Items:  {historyGroup.Count()}");
                message.AppendLine($"{indent}Total cost:  {FormatPrice(totalPrice)}");
                message.AppendLine($"{indent}Total nutrition:  " +
                    $"{CreateHistoryTotalNutritionSummaryText(historyGroup)}");

                int itemNumber = 1;
                int maxItemNumberDigits = historyGroup.Count().ToString().Length;
                // add compact history item rows
                foreach (ShoppingListHistoryItemModel item in historyGroup)
                {
                    int currentItemNumberDigits = itemNumber.ToString().Length;
                    int spacesAfterItemNumber = maxItemNumberDigits == 1
                        ? 2 : (maxItemNumberDigits - currentItemNumberDigits) * 2 + 2;
                    string itemNumberIndent = new(' ', spacesAfterItemNumber);

                    message.AppendLine(
                        $"{indent}{itemNumber}{itemNumberIndent}–  {item.ProductNameSnapshot}  ×  " +
                        $"{item.Quantity} — {FormatPrice(item.TotalPriceSnapshot)}");

                    itemNumber++;
                }

                message.AppendLine();

                groupNumber--;
            }

            // send long Telegram message safely
            await SendLongMessageAsync(chatID, message.ToString(), cancellationToken);
        }

        // send full shopping list history
        private async Task SendShoppingListHistoryFullAsync(long chatID,
            CancellationToken cancellationToken)
        {
            using IServiceScope scope = serviceScopeFactory.CreateScope();

            // get user repository from service scope
            IUserRepository userRepository =
                scope.ServiceProvider.GetRequiredService<IUserRepository>();

            // get connected user by Telegram chat ID
            UserModel? user = await userRepository.GetByTelegramChatIDAsync(chatID);
            if (user == null)
            {
                await SendNotConnectedMessageAsync(chatID, cancellationToken);
                return;
            }

            user.Normalize();

            if (user.ShoppingListHistoryItems.Count == 0)
            {
                await botClient!.SendMessage(chatID, "📚 Your shopping list history is empty.",
                    replyMarkup: CreateMainKeyboard(), cancellationToken: cancellationToken);
                return;
            }

            // group history items by export/save date
            List<IGrouping<DateTime, ShoppingListHistoryItemModel>> historyGroups =
                GetShoppingListHistoryGroups(user);

            int groupNumber = historyGroups.Count;
            // send each history group as separate message
            foreach (IGrouping<DateTime, ShoppingListHistoryItemModel> historyGroup in historyGroups)
            {
                foreach (ShoppingListHistoryItemModel item in historyGroup)
                    item.Normalize();

                StringBuilder message = new();

                decimal totalPrice = historyGroup.Sum(item => item.TotalPriceSnapshot);

                message.AppendLine($"📚 Shopping List History #{groupNumber}");
                message.AppendLine($"Exported at:  " +
                    $"{historyGroup.Key.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture)}");
                message.AppendLine($"Items:  {historyGroup.Count()}");
                message.AppendLine($"Total cost:  {FormatPrice(totalPrice)}");
                message.AppendLine($"Total nutrition:  {CreateHistoryTotalNutritionSummaryText(historyGroup)}");
                message.AppendLine();

                int itemNumber = 1;
                // add full history item blocks
                foreach (ShoppingListHistoryItemModel item in historyGroup)
                {
                    AppendShoppingListHistoryFullItem(message, item, itemNumber);
                    message.AppendLine();

                    itemNumber++;
                }

                await SendLongMessageAsync(chatID, message.ToString(), cancellationToken);

                groupNumber--;
            }
        }

        // append full shopping list history item
        private static void AppendShoppingListHistoryFullItem(StringBuilder message,
            ShoppingListHistoryItemModel item, int itemIndex)
        {
            int indentSpaces = itemIndex.ToString().Length + 4;
            string indent = new(' ', indentSpaces);

            // add product main info
            message.AppendLine($"{itemIndex}. {item.ProductNameSnapshot}");
            message.AppendLine($"{indent}{item.MarketNameSnapshot}  ·  {FormatCategory(item.CategorySnapshot)}");
            message.AppendLine($"{indent}Package:  " +
                $"{FormatPackageSize(item.PackageSizeSnapshot, item.UnitSnapshot)}");

            int? packageCalories = CalculateHistoryPackageCalories(item);
            if (packageCalories.HasValue)
                message.AppendLine($"{indent}Package calories:  {packageCalories.Value} kcal");

            message.AppendLine($"{indent}{CreateHistoryNutritionPer100gText(item)}");

            message.AppendLine($"{indent}Qty:  {item.Quantity}");

            // add price and discount info
            if (item.HasDiscountSnapshot &&
                item.DiscountPercentSnapshot > 0 &&
                item.RegularUnitPriceSnapshot > item.UnitPriceSnapshot)
            {
                message.AppendLine($"{indent}Old price:  {FormatPrice(item.RegularUnitPriceSnapshot)}");
                message.AppendLine($"{indent}Discount:  -{FormatPercent(item.DiscountPercentSnapshot)}");
                message.AppendLine($"{indent}Price:  {FormatPrice(item.UnitPriceSnapshot)}");
            }
            else message.AppendLine($"{indent}Price:  {FormatPrice(item.UnitPriceSnapshot)}");

            if (item.Quantity > 1)
                message.AppendLine($"{indent}Total:  {FormatPrice(item.TotalPriceSnapshot)}");
        }

        // get shopping list history groups by export date
        private static List<IGrouping<DateTime, ShoppingListHistoryItemModel>> GetShoppingListHistoryGroups(
            UserModel user)
        {
            return [.. user.ShoppingListHistoryItems
                .OrderByDescending(item => item.SavedAt)
                .GroupBy(item => item.SavedAt)];
        }

        // send current shopping list as PDF document
        private async Task SendCurrentShoppingListPdfAsync(long chatID,
            CancellationToken cancellationToken)
        {
            using IServiceScope scope = serviceScopeFactory.CreateScope();

            // get required repositories from service scope
            IUserRepository userRepository =
                scope.ServiceProvider.GetRequiredService<IUserRepository>();
            IProductRepository productRepository =
                scope.ServiceProvider.GetRequiredService<IProductRepository>();
            IMarketRepository marketRepository =
                scope.ServiceProvider.GetRequiredService<IMarketRepository>();
            IShoppingListPdfService shoppingListPdfService =
                scope.ServiceProvider.GetRequiredService<IShoppingListPdfService>();

            // get connected user by Telegram chat ID
            UserModel? user = await userRepository.GetByTelegramChatIDAsync(chatID);
            if (user == null)
            {
                await SendNotConnectedMessageAsync(chatID, cancellationToken);
                return;
            }

            user.Normalize();

            if (user.ShoppingListItems == null || user.ShoppingListItems.Count == 0)
            {
                await botClient!.SendMessage(chatID, "🛒 Your Shopping List is empty.",
                    replyMarkup: CreateMainKeyboard(), cancellationToken: cancellationToken);
                return;
            }

            await botClient!.SendMessage(chatID, "📄 Generating Shopping List PDF...",
                cancellationToken: cancellationToken);

            // create shopping list history snapshots from current shopping list
            List<ShoppingListHistoryItemModel> shoppingListHistoryItems =
                await CreateShoppingListHistoryItemsAsync(user, productRepository, marketRepository);

            if (shoppingListHistoryItems.Count == 0)
            {
                await botClient!.SendMessage(chatID, "Shopping List PDF data could not be created.",
                    replyMarkup: CreateMainKeyboard(), cancellationToken: cancellationToken);
                return;
            }

            byte[] pdfBytes;
            try
            {
                // generate shopping list PDF file
                pdfBytes = shoppingListPdfService.GenerateShoppingListPdf(
                    user, shoppingListHistoryItems);
            }
            catch
            {
                await botClient!.SendMessage(chatID, "Shopping List PDF could not be generated.",
                    replyMarkup: CreateMainKeyboard(), cancellationToken: cancellationToken);
                return;
            }

            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                await botClient!.SendMessage(chatID, "Server returned empty PDF file.",
                    replyMarkup: CreateMainKeyboard(), cancellationToken: cancellationToken);
                return;
            }

            string fileName = $"SmartCart_ShoppingList_{DateTime.Now:yyyyMMdd_HHmm}.pdf";
            await using MemoryStream pdfStream = new(pdfBytes);
            try
            {
                await botClient!.SendDocument(chatId: chatID, document: InputFile.FromStream(pdfStream, fileName),
                    caption: "📄 Your Smart Cart Shopping List PDF.", cancellationToken: cancellationToken);
            }
            catch
            {
                await botClient!.SendMessage(chatID, "Shopping List PDF could not be sent to Telegram.",
                    replyMarkup: CreateMainKeyboard(), cancellationToken: cancellationToken);
                return;
            }

            // add shopping list history items to user
            UserModel? updatedUser = await userRepository.AddShoppingListHistoryItemsAsync(
                user.ID, shoppingListHistoryItems);
            if (updatedUser == null)
            {
                await botClient!.SendMessage(chatID, "PDF was sent, but Shopping List history could not be saved.",
                    replyMarkup: CreateMainKeyboard(), cancellationToken: cancellationToken);
                return;
            }

            await botClient!.SendMessage(chatID, "✅ PDF was sent and Shopping List was saved to history.",
                replyMarkup: CreateMainKeyboard(), cancellationToken: cancellationToken);
        }

        // send current shopping list to user's email
        private async Task SendCurrentShoppingListEmailAsync(long chatID,
            CancellationToken cancellationToken)
        {
            using IServiceScope scope = serviceScopeFactory.CreateScope();

            // get required repositories from service scope
            IUserRepository userRepository =
                scope.ServiceProvider.GetRequiredService<IUserRepository>();
            IProductRepository productRepository =
                scope.ServiceProvider.GetRequiredService<IProductRepository>();
            IMarketRepository marketRepository =
                scope.ServiceProvider.GetRequiredService<IMarketRepository>();
            IEmailService emailService =
                scope.ServiceProvider.GetRequiredService<IEmailService>();

            // get connected user by Telegram chat ID
            UserModel? user = await userRepository.GetByTelegramChatIDAsync(chatID);
            if (user == null)
            {
                await SendNotConnectedMessageAsync(chatID, cancellationToken);
                return;
            }

            user.Normalize();

            if (string.IsNullOrWhiteSpace(user.Email))
            {
                await botClient!.SendMessage(chatID, "Your Smart Cart account does not have an Email address.",
                    replyMarkup: CreateMainKeyboard(), cancellationToken: cancellationToken);
                return;
            }

            if (user.ShoppingListItems == null || user.ShoppingListItems.Count == 0)
            {
                await botClient!.SendMessage(chatID, "🛒 Your Shopping List is empty.",
                    replyMarkup: CreateMainKeyboard(), cancellationToken: cancellationToken);
                return;
            }

            await botClient!.SendMessage(chatID, "📩 Sending Shopping List to your Email...",
                cancellationToken: cancellationToken);

            // create shopping list history snapshots from current shopping list
            List<ShoppingListHistoryItemModel> shoppingListHistoryItems =
                await CreateShoppingListHistoryItemsAsync(user, productRepository, marketRepository);
            if (shoppingListHistoryItems.Count == 0)
            {
                await botClient!.SendMessage(chatID, "Shopping List Email data could not be created.",
                    replyMarkup: CreateMainKeyboard(), cancellationToken: cancellationToken);
                return;
            }

            try
            {
                // send current shopping list to user's email
                await emailService.SendShoppingListEmailAsync(user, shoppingListHistoryItems);
            }
            catch
            {
                await botClient!.SendMessage(chatID, "Shopping List Email could not be sent.",
                    replyMarkup: CreateMainKeyboard(), cancellationToken: cancellationToken);
                return;
            }

            // add shopping list history items to user
            UserModel? updatedUser = await userRepository.AddShoppingListHistoryItemsAsync(
                user.ID, shoppingListHistoryItems);

            if (updatedUser == null)
            {
                await botClient!.SendMessage(chatID,
                    "Email was sent, but Shopping List history could not be saved.",
                    replyMarkup: CreateMainKeyboard(),
                    cancellationToken: cancellationToken);
                return;
            }

            await botClient!.SendMessage(chatID,
                $"✅ Shopping List was sent to {user.Email} and saved to history.",
                replyMarkup: CreateMainKeyboard(),
                cancellationToken: cancellationToken);
        }

        // create shopping list history snapshots from current shopping list
        private static async Task<List<ShoppingListHistoryItemModel>> CreateShoppingListHistoryItemsAsync(
            UserModel user, IProductRepository productRepository, IMarketRepository marketRepository)
        {
            List<ShoppingListHistoryItemModel> shoppingListHistoryItems = [];

            if (user == null || user.ShoppingListItems == null || user.ShoppingListItems.Count == 0)
                return shoppingListHistoryItems;

            DateTime savedAt = DateTime.Now;

            // process all current shopping list items
            foreach (ShoppingListItemModel shoppingListItem in user.ShoppingListItems)
            {
                if (shoppingListItem == null || string.IsNullOrWhiteSpace(shoppingListItem.ProductID))
                    continue;

                // get product by ID
                ProductModel? product = await productRepository.GetByIdAsync(shoppingListItem.ProductID);

                if (product == null)
                    continue;

                // get product market by ID
                MarketModel? market = string.IsNullOrWhiteSpace(product.MarketID)
                    ? null : await marketRepository.GetByIdAsync(product.MarketID);

                // create shopping list history item snapshot
                ShoppingListHistoryItemModel shoppingListHistoryItem = new(
                    user.ID, product, market, shoppingListItem, savedAt);

                // add history item to result list
                shoppingListHistoryItems.Add(shoppingListHistoryItem);
            }

            return shoppingListHistoryItems;
        }

        // create current product nutrition per 100g text
        private static string CreateCurrentNutritionPer100gText(ProductModel product)
        {
            string calories = product.CaloriesPer100g.HasValue
                ? $"{product.CaloriesPer100g.Value} kcal" : "— kcal";
            string proteins = product.ProteinsPer100g.HasValue
                ? FormatMacro(product.ProteinsPer100g.Value) : "—";
            string fats = product.FatsPer100g.HasValue
                ? FormatMacro(product.FatsPer100g.Value) : "—";
            string carbs = product.CarbohydratesPer100g.HasValue
                ? FormatMacro(product.CarbohydratesPer100g.Value) : "—";

            return $"100g:  {calories}  ·  P {proteins}  ·  F {fats}  ·  C {carbs}";
        }

        // create history item nutrition per 100g text
        private static string CreateHistoryNutritionPer100gText(ShoppingListHistoryItemModel item)
        {
            string calories = item.CaloriesPer100gSnapshot.HasValue
                ? $"{item.CaloriesPer100gSnapshot.Value} kcal" : "— kcal";
            string proteins = item.ProteinsPer100gSnapshot.HasValue
                ? FormatMacro(item.ProteinsPer100gSnapshot.Value) : "—";
            string fats = item.FatsPer100gSnapshot.HasValue
                ? FormatMacro(item.FatsPer100gSnapshot.Value) : "—";

            string carbs = item.CarbohydratesPer100gSnapshot.HasValue
                ? FormatMacro(item.CarbohydratesPer100gSnapshot.Value) : "—";

            return $"100g:  {calories}  ·  P {proteins}  ·  F {fats}  ·  C {carbs}";
        }

        // create current shopping list total nutrition summary
        private static string CreateCurrentTotalNutritionSummaryText(
            List<TelegramShoppingListItemData> items)
        {
            decimal totalCalories = items.Sum(item =>
                CalculateCurrentTotalNutritionValue(item.Product.CaloriesPer100g,
                    item.Product, item.ShoppingListItem.Quantity));

            decimal totalProteins = items.Sum(item =>
                CalculateCurrentTotalNutritionValue(item.Product.ProteinsPer100g,
                    item.Product, item.ShoppingListItem.Quantity));

            decimal totalFats = items.Sum(item =>
                CalculateCurrentTotalNutritionValue(item.Product.FatsPer100g,
                    item.Product, item.ShoppingListItem.Quantity));

            decimal totalCarbs = items.Sum(item =>
                CalculateCurrentTotalNutritionValue(item.Product.CarbohydratesPer100g,
                    item.Product, item.ShoppingListItem.Quantity));

            return $"{Math.Round(totalCalories, 0)} kcal  ·  " +
                   $"P {FormatMacro(totalProteins)}  ·  " +
                   $"F {FormatMacro(totalFats)}  ·  " +
                   $"C {FormatMacro(totalCarbs)}";
        }

        // create history group total nutrition summary
        private static string CreateHistoryTotalNutritionSummaryText(
            IEnumerable<ShoppingListHistoryItemModel> historyItems)
        {
            decimal totalCalories = historyItems.Sum(item =>
                CalculateHistoryTotalNutritionValue(item.CaloriesPer100gSnapshot, item));
            decimal totalProteins = historyItems.Sum(item =>
                CalculateHistoryTotalNutritionValue(item.ProteinsPer100gSnapshot, item));
            decimal totalFats = historyItems.Sum(item =>
                CalculateHistoryTotalNutritionValue(item.FatsPer100gSnapshot, item));
            decimal totalCarbs = historyItems.Sum(item =>
                CalculateHistoryTotalNutritionValue(item.CarbohydratesPer100gSnapshot, item));

            return $"{Math.Round(totalCalories, 0)} kcal  ·  " +
                   $"P {FormatMacro(totalProteins)}  ·  " +
                   $"F {FormatMacro(totalFats)}  ·  " +
                   $"C {FormatMacro(totalCarbs)}";
        }

        // calculate current product package calories
        private static int? CalculateCurrentPackageCalories(ProductModel product)
        {
            if (!product.CaloriesPer100g.HasValue)
                return null;

            decimal packageSizeIn100g = GetPackageSizeIn100g(product.PackageSize, product.Unit);
            decimal packageCalories = product.CaloriesPer100g.Value * packageSizeIn100g;

            return Convert.ToInt32(Math.Round(packageCalories, 0));
        }

        // calculate history item package calories
        private static int? CalculateHistoryPackageCalories(ShoppingListHistoryItemModel item)
        {
            if (!item.CaloriesPer100gSnapshot.HasValue)
                return null;

            decimal packageSizeIn100g = GetPackageSizeIn100g(item.PackageSizeSnapshot, item.UnitSnapshot);
            decimal packageCalories = item.CaloriesPer100gSnapshot.Value * packageSizeIn100g;

            return Convert.ToInt32(Math.Round(packageCalories, 0));
        }

        // calculate current total nutrition value for int value per 100g
        private static decimal CalculateCurrentTotalNutritionValue(int? valuePer100g,
            ProductModel product, int quantity)
        {
            if (!valuePer100g.HasValue)
                return 0;

            decimal packageSizeIn100g = GetPackageSizeIn100g(product.PackageSize, product.Unit);

            return valuePer100g.Value * packageSizeIn100g * quantity;
        }

        // calculate current total nutrition value for decimal value per 100g
        private static decimal CalculateCurrentTotalNutritionValue(decimal? valuePer100g,
            ProductModel product, int quantity)
        {
            if (!valuePer100g.HasValue)
                return 0;

            decimal packageSizeIn100g = GetPackageSizeIn100g(product.PackageSize, product.Unit);

            return valuePer100g.Value * packageSizeIn100g * quantity;
        }

        // calculate history total nutrition value for int value per 100g
        private static decimal CalculateHistoryTotalNutritionValue(int? valuePer100g,
            ShoppingListHistoryItemModel item)
        {
            if (!valuePer100g.HasValue)
                return 0;

            decimal packageSizeIn100g = GetPackageSizeIn100g(item.PackageSizeSnapshot, item.UnitSnapshot);

            return valuePer100g.Value * packageSizeIn100g * item.Quantity;
        }

        // calculate history total nutrition value for decimal value per 100g
        private static decimal CalculateHistoryTotalNutritionValue(decimal? valuePer100g,
            ShoppingListHistoryItemModel item)
        {
            if (!valuePer100g.HasValue)
                return 0;

            decimal packageSizeIn100g = GetPackageSizeIn100g(item.PackageSizeSnapshot, item.UnitSnapshot);

            return valuePer100g.Value * packageSizeIn100g * item.Quantity;
        }

        // calculate package size in 100g/100ml units
        private static decimal GetPackageSizeIn100g(decimal packageSize, ProductUnit unit)
        {
            decimal safePackageSize = packageSize <= 0 ? 1 : packageSize;

            return unit switch
            {
                ProductUnit.Kilogram => safePackageSize * 10,
                ProductUnit.Liter => safePackageSize * 10,
                ProductUnit.Gram => safePackageSize / 100,
                ProductUnit.Milliliter => safePackageSize / 100,
                _ => safePackageSize / 100
            };
        }

        // format package size with product unit
        private static string FormatPackageSize(decimal packageSize, ProductUnit unit)
        {
            string sizeValue = packageSize.ToString("0.##", CultureInfo.InvariantCulture);

            return unit switch
            {
                ProductUnit.Gram => $"{sizeValue} g",
                ProductUnit.Kilogram => $"{sizeValue} kg",
                ProductUnit.Milliliter => $"{sizeValue} ml",
                ProductUnit.Liter => $"{sizeValue} l",
                ProductUnit.Pack => $"{sizeValue} pack",
                ProductUnit.Bottle => $"{sizeValue} bottle",
                ProductUnit.Box => $"{sizeValue} box",
                _ => $"{sizeValue} pcs"
            };
        }

        // format macro value
        private static string FormatMacro(decimal value) =>
            $"{value.ToString("0.#", CultureInfo.InvariantCulture)}g";

        // disconnect Telegram chat from Smart Cart user
        private async Task DisconnectTelegramChatAsync(long chatID,
            CancellationToken cancellationToken)
        {
            using IServiceScope scope = serviceScopeFactory.CreateScope();

            // get user repository from service scope
            IUserRepository userRepository =
                scope.ServiceProvider.GetRequiredService<IUserRepository>();

            // unlink Telegram chat from user account
            UserModel? user = await userRepository.UnlinkTelegramChatAsync(chatID);
            if (user == null)
            {
                await botClient!.SendMessage(chatID, "Telegram is not connected to any Smart Cart account.",
                    cancellationToken: cancellationToken);
                return;
            }

            // show successful disconnect message
            await botClient!.SendMessage(chatID, "⛓️‍💥 Telegram was disconnected from your Smart Cart account.",
                cancellationToken: cancellationToken);
        }

        // send message when Telegram chat is not connected
        private async Task SendNotConnectedMessageAsync(long chatID, CancellationToken cancellationToken)
        {
            await botClient!.SendMessage(chatID,
                "Telegram is not connected to your Smart Cart account yet.\n\n" +
                "Generate a link code in Smart Cart app and send:\n/connect 123456",
                cancellationToken: cancellationToken);
        }

        // send long Telegram message without splitting product/history blocks
        private async Task SendLongMessageAsync(long chatID, string message,
            CancellationToken cancellationToken)
        {
            // safe Telegram message length limit
            const int maxTelegramMessageLength = 3800;

            if (string.IsNullOrWhiteSpace(message))
                return;

            // split message into safe Telegram chunks
            List<string> messageChunks = CreateTelegramMessageChunks(
                message, maxTelegramMessageLength);

            // send all message chunks
            for (int i = 0; i < messageChunks.Count; i++)
            {
                bool isLastChunk = i == messageChunks.Count - 1;

                await botClient!.SendMessage(
                    chatID,
                    messageChunks[i],
                    replyMarkup: isLastChunk ? CreateMainKeyboard() : null,
                    cancellationToken: cancellationToken);
            }
        }

        // create Telegram message chunks by blocks, not by single lines
        private static List<string> CreateTelegramMessageChunks(string message, int maxMessageLength)
        {
            List<string> chunks = [];
            StringBuilder currentChunk = new();

            // normalize line endings and trim message
            string normalizedMessage = message
                .Replace("\r\n", "\n").Replace('\r', '\n').Trim();

            List<string> blocks = SplitTelegramMessageIntoBlocks(normalizedMessage);

            // add blocks to chunks without breaking them
            foreach (string block in blocks)
            {
                string trimmedBlock = block.Trim();

                if (string.IsNullOrWhiteSpace(trimmedBlock))
                    continue;

                // split block by lines if one block is bigger than Telegram limit
                if (trimmedBlock.Length > maxMessageLength)
                {
                    DeleteTelegramChunk(chunks, currentChunk);
                    AddLargeTelegramBlockChunks(chunks, trimmedBlock, maxMessageLength);

                    continue;
                }

                // calculate expected chunk length after adding current block
                int separatorLength = currentChunk.Length == 0 ? 0 : 2;
                int expectedLength = currentChunk.Length + separatorLength + trimmedBlock.Length;

                if (expectedLength > maxMessageLength)
                    DeleteTelegramChunk(chunks, currentChunk);

                // add empty line between blocks
                if (currentChunk.Length > 0)
                {
                    currentChunk.AppendLine();
                    currentChunk.AppendLine();
                }

                currentChunk.Append(trimmedBlock);
            }

            // delete current Telegram chunk
            DeleteTelegramChunk(chunks, currentChunk);

            return chunks;
        }

        // split Telegram message into logical blocks separated by empty lines
        private static List<string> SplitTelegramMessageIntoBlocks(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return [];

            return [.. message
                .Split(["\n\n"], StringSplitOptions.RemoveEmptyEntries)
                .Select(block => block.Trim())
                .Where(block => !string.IsNullOrWhiteSpace(block))];
        }

        // add very large block chunks if one block is bigger than Telegram limit
        private static void AddLargeTelegramBlockChunks(List<string> chunks, string block,
            int maxMessageLength)
        {
            StringBuilder currentChunk = new();

            string[] lines = block.Split('\n');

            foreach (string line in lines)
            {
                string trimmedLine = line.TrimEnd();

                if (trimmedLine.Length > maxMessageLength)
                {
                    DeleteTelegramChunk(chunks, currentChunk);

                    AddVeryLongTelegramLineChunks(chunks, trimmedLine, maxMessageLength);

                    continue;
                }

                int separatorLength = currentChunk.Length == 0 ? 0 : 1;
                int expectedLength = currentChunk.Length + separatorLength + trimmedLine.Length;

                if (expectedLength > maxMessageLength)
                    DeleteTelegramChunk(chunks, currentChunk);

                if (currentChunk.Length > 0)
                    currentChunk.AppendLine();

                currentChunk.Append(trimmedLine);
            }

            DeleteTelegramChunk(chunks, currentChunk);
        }

        // add chunks for a single very long line
        private static void AddVeryLongTelegramLineChunks(List<string> chunks, string line,
            int maxMessageLength)
        {
            for (int i = 0; i < line.Length; i += maxMessageLength)
            {
                int length = Math.Min(maxMessageLength, line.Length - i);

                chunks.Add(line.Substring(i, length));
            }
        }

        // delete current Telegram chunk
        private static void DeleteTelegramChunk(List<string> chunks, StringBuilder currentChunk)
        {
            if (currentChunk.Length == 0)
                return;

            chunks.Add(currentChunk.ToString().Trim());

            currentChunk.Clear();
        }

        // create main Telegram reply keyboard
        private static ReplyKeyboardMarkup CreateMainKeyboard()
        {
            return new ReplyKeyboardMarkup([
                [
                    new KeyboardButton("🛒 Shopping List (short)"),
                    new KeyboardButton("🧾 Shopping List (full)")
                ],
                [
                    new KeyboardButton("🖼 Shopping List (short) + Images")
                ],
                [
                    new KeyboardButton("✅ Cross off Shopping List item")
                ],
                [
                    new KeyboardButton("📜 History (short)"),
                    new KeyboardButton("📚 History (full)")
                ],
                [
                    new KeyboardButton("📄 Send PDF"),
                    new KeyboardButton("📩 Send Email")
                ],
                [
                    new KeyboardButton("⛓️‍💥 Disconnect")
                ]])
                { ResizeKeyboard = true };
        }

        // format category enum for display
        private static string FormatCategory(Categories category)
        {
            return category switch
            {
                Categories.DryGoods => "Dry Goods",
                Categories.MeatSea => "Meat Sea",
                _ => category.ToString()
            };
        }

        // format product price
        private static string FormatPrice(decimal price) =>
            $"{price.ToString("0.00", CultureInfo.InvariantCulture)} ₴";

        // format discount percent
        private static string FormatPercent(decimal percent) =>
            percent.ToString("0.#", CultureInfo.InvariantCulture) + "%";
    }
}
