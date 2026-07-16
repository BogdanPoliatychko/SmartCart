using Microsoft.Extensions.Options;
using ServerAPI.Models;
using ServerAPI.Models.Email;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace ServerAPI.Services.Email
{
    public class SmtpEmailService : IEmailService
    {
        private readonly EmailSettings emailSettings; // email service settings
        private readonly ILogger<SmtpEmailService> logger; // email service logger

        // initialize SMTP email service
        public SmtpEmailService(IOptions<EmailSettings> emailOptions, ILogger<SmtpEmailService> logger)
        {
            emailSettings = emailOptions.Value;
            this.logger = logger;

            // get email app password from environment variable created in Windows
            string environmentAppPassword =
                Environment.GetEnvironmentVariable("SMARTCART_EMAIL_APP_PASSWORD") ?? string.Empty;

            // override configured app password if environment variable exists
            if (!string.IsNullOrWhiteSpace(environmentAppPassword))
                emailSettings.AppPassword = environmentAppPassword;
        }

        // send email message through SMTP
        public async Task SendEmailAsync(string recipientEmail, string subject,
            string body, bool isHtml = true)
        {
            if (string.IsNullOrWhiteSpace(recipientEmail))
                throw new ArgumentException("Recipient email is empty.", nameof(recipientEmail));

            if (string.IsNullOrWhiteSpace(emailSettings.SenderEmail))
                throw new InvalidOperationException("Sender email is not configured.");

            if (string.IsNullOrWhiteSpace(emailSettings.AppPassword))
                throw new InvalidOperationException("Email app password is not configured.");

            // remove spaces from app password
            string appPassword = emailSettings.AppPassword.Replace(" ", string.Empty).Trim();

            using MailMessage mailMessage = new();

            // configure email message settings
            mailMessage.From = new MailAddress(
                emailSettings.SenderEmail, emailSettings.SenderName, Encoding.UTF8);
            mailMessage.To.Add(new MailAddress(recipientEmail));
            mailMessage.Subject = subject;
            mailMessage.SubjectEncoding = Encoding.UTF8;
            mailMessage.Body = body;
            mailMessage.BodyEncoding = Encoding.UTF8;
            mailMessage.IsBodyHtml = isHtml;

            // create SMTP client
            using SmtpClient smtpClient = new(emailSettings.SmtpHost, emailSettings.SmtpPort);

            // configure SMTP client settings
            smtpClient.EnableSsl = emailSettings.EnableSsl;
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
            smtpClient.UseDefaultCredentials = false;
            smtpClient.Credentials = new NetworkCredential(
                emailSettings.SenderEmail, appPassword);

            // send email message
            await smtpClient.SendMailAsync(mailMessage);

            logger.LogInformation("Email was sent successfully to {MaskedEmail}. Subject: {Subject}",
                MaskEmail(recipientEmail), subject);
        }

        // mask email address for logs
        private static string MaskEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return string.Empty;

            int atIndex = email.IndexOf('@');

            // return partially masked email if format is invalid
            if (atIndex <= 1)
                return "***";

            // return masked email
            return email[0] + "***" + email[atIndex..];
        }

        // send welcome email after successful registration
        public async Task SendWelcomeEmailAsync(UserModel user)
        {
            if (user == null)
                return;

            if (string.IsNullOrWhiteSpace(user.Email))
                return;

            // do not send real emails to reserved test/example domains
            if (IsTestEmailAddress(user.Email))
                return;

            // get safe user first name for HTML email
            string firstName = string.IsNullOrWhiteSpace(user.FirstName)
                ? "user" : WebUtility.HtmlEncode(user.FirstName);

            string subject = "Welcome to Smart Cart";

            // create welcome email HTML body
            string body =
            $@"
            <html>
                <body style='font-family:Segoe UI, Arial, sans-serif; color:#2f2f2f;'>
                    <h2 style='color:#2e8b57;'>Welcome to Smart Cart, {firstName}!</h2>

                    <p>
                        Your Smart Cart account has been created successfully.
                    </p>

                    <p>
                        Smart Cart helps you build grocery shopping lists, compare products from different markets,
                        track prices, and organize your shopping more conveniently.
                    </p>

                    <p>
                        You can now sign in to the application and start creating your first shopping list.
                    </p>

                    <br/>

                    <p style='font-size:13px; color:#777;'>
                        This is an automatic message from Smart Cart. Please do not reply to this email.
                    </p>
                </body>
            </html>";

            // send welcome email to user
            await SendEmailAsync(user.Email, subject, body, true);
        }

        private static bool IsTestEmailAddress(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return true;

            return email.EndsWith("@example.com", StringComparison.OrdinalIgnoreCase) ||
                   email.EndsWith("@example.org", StringComparison.OrdinalIgnoreCase) ||
                   email.EndsWith("@example.net", StringComparison.OrdinalIgnoreCase);
        }

        // send shopping list export email
        public async Task SendShoppingListEmailAsync(UserModel user,
            List<ShoppingListHistoryItemModel> shoppingListHistoryItems)
        {
            ArgumentNullException.ThrowIfNull(user);

            if (string.IsNullOrWhiteSpace(user.Email))
                throw new ArgumentException("User email is empty.", nameof(user));

            if (shoppingListHistoryItems == null || shoppingListHistoryItems.Count == 0)
                throw new ArgumentException("Shopping list is empty.", nameof(shoppingListHistoryItems));

            foreach (ShoppingListHistoryItemModel item in shoppingListHistoryItems)
                item.Normalize();

            string firstName = string.IsNullOrWhiteSpace(user.FirstName)
                ? "user" : WebUtility.HtmlEncode(user.FirstName);
            string exportedAt = DateTime.Now.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture);
            decimal totalPrice = shoppingListHistoryItems.Sum(item => item.TotalPriceSnapshot);
            string subject = $"Smart Cart shopping list - {DateTime.Now:yyyy-MM-dd HH:mm}";

            // create HTML rows for shopping list email
            string rows = CreateShoppingListEmailRows(shoppingListHistoryItems);

            // create nutrition summary
            string nutritionSummary = CreateNutritionSummaryHtml(shoppingListHistoryItems);

            // create shopping list email HTML body
            string body =
            $@"
            <html>
                <body style='font-family:Segoe UI, Arial, sans-serif; color:#2f2f2f;'>
                    <h2 style='color:#2e8b57;'>Smart Cart Shopping List</h2>

                    <p>Hello, {firstName}!</p>

                    <p>
                        Your shopping list was exported on <b>{exportedAt}</b>.
                    </p>

                    <table style='border-collapse:collapse; width:100%; margin-top:16px;'>
                        <thead>
                            <tr style='background-color:#2e8b57; color:white;'>
                                <th style='padding:10px; border:1px solid #8e8e8e; text-align:center; width:25px;'>#</th>
                                <th style='padding:10px; border:1px solid #8e8e8e; text-align:left;'>Product</th>
                                <th style='padding:10px; border:1px solid #8e8e8e; text-align:center; width:50px;'>Qty</th>
                                <th style='padding:10px; border:1px solid #8e8e8e; text-align:right; width:150px;'>Unit price</th>
                                <th style='padding:10px; border:1px solid #8e8e8e; text-align:right; width:150px;'>Total</th>
                            </tr>
                        </thead>

                        <tbody>
                            {rows}
                        </tbody>

                        <tfoot>
                            <tr>
                                <td colspan='4' style='padding:12px; border:1px solid #8e8e8e;'>
                                    <b style='margin-right:12px;'>
                                        Total nutrition:
                                    </b>
                                    {nutritionSummary}
                                </td>
                                <td style='padding:12px; border:1px solid #8e8e8e; color:#2e8b57; text-align:right; font-size:16px; font-weight:bold;'>
                                    {FormatPrice(totalPrice)}
                                </td>
                            </tr>
                        </tfoot>
                    </table>

                    <p style='margin-top:18px;'>
                        This export was also saved to your Smart Cart shopping list history.
                    </p>

                    <br/>

                    <p style='font-size:13px; color:#777;'>
                        This is an automatic message from Smart Cart. Please do not reply to this email.
                    </p>
                </body>
            </html>";

            await SendEmailAsync(user.Email, subject, body, true);
        }

        // create HTML rows for shopping list email
        private static string CreateShoppingListEmailRows(
            List<ShoppingListHistoryItemModel> shoppingListHistoryItems)
        {
            StringBuilder rows = new();

            int itemNumber = 1;
            // process all shopping list history items
            foreach (ShoppingListHistoryItemModel item in shoppingListHistoryItems)
            {
                string productName = WebUtility.HtmlEncode(item.ProductNameSnapshot);
                string marketName = WebUtility.HtmlEncode(item.MarketNameSnapshot);
                string categoryName = WebUtility.HtmlEncode(FormatCategory(item.CategorySnapshot));

                string packageInfo = WebUtility.HtmlEncode(CreatePackageInfoText(item));
                string nutritionInfo = WebUtility.HtmlEncode(CreateNutritionPer100gText(item));

                string priceHtml = CreateUnitPriceHtml(item);

                // create HTML row for shopping list email
                rows.Append(
                $@"
                <tr>
                    <td style='padding:12px; border:1px solid #8e8e8e; text-align:center; vertical-align:middle; font-size:16px;'>
                        {itemNumber}
                    </td>

                    <td style='padding:12px; border:1px solid #8e8e8e; vertical-align:top;'>
                        <div style='font-size:16px; font-weight:600; color:#111;'>
                            {productName}
                        </div>

                        <div style='margin-top:4px; color:#555;'>
                            {marketName} · {categoryName}
                        </div>

                        <div style='margin-top:4px; color:#555;'>
                            {packageInfo}
                        </div>

                        <div style='margin-top:4px; color:#555;'>
                            {nutritionInfo}
                        </div>
                    </td>

                    <td style='padding:12px; border:1px solid #8e8e8e; text-align:center; vertical-align:middle; font-size:16px;'>
                        {item.Quantity}
                    </td>

                    <td style='padding:12px; border:1px solid #8e8e8e; text-align:right; vertical-align:middle;'>
                        {priceHtml}
                    </td>

                    <td style='padding:12px; border:1px solid #8e8e8e; text-align:right; vertical-align:middle; font-size:16px; font-weight:600;'>
                        {FormatPrice(item.TotalPriceSnapshot)}
                    </td>
                </tr>");

                itemNumber++;
            }

            return rows.ToString();
        }

        // create unit price HTML with optional discount badge
        private static string CreateUnitPriceHtml(ShoppingListHistoryItemModel item)
        {
            bool hasDiscount = item.HasDiscountSnapshot &&
                item.DiscountPercentSnapshot > 0 &&
                item.RegularUnitPriceSnapshot > item.UnitPriceSnapshot;

            if (!hasDiscount)
                return $"<span style='font-size:16px;'>{FormatPrice(item.UnitPriceSnapshot)}</span>";

            return
            $@"
            <div style='margin-bottom:3px;'>
                <span style='background-color:#e04b59; color:white; padding:2px 6px; font-size:13px; font-weight:600;'>
                    -{FormatPercent(item.DiscountPercentSnapshot)}
                </span>
            </div>

            <div style='color:#777; text-decoration:line-through; font-size:13px;'>
                {FormatPrice(item.RegularUnitPriceSnapshot)}
            </div>

            <div style='color:#dc3545; font-size:16px; font-weight:700;'>
                {FormatPrice(item.UnitPriceSnapshot)}
            </div>";
        }

        // create package and package calories text
        private static string CreatePackageInfoText(ShoppingListHistoryItemModel item)
        {
            string packageSize = FormatPackageSize(item.PackageSizeSnapshot, item.UnitSnapshot);

            int? packageCalories = CalculatePackageCalories(item);

            if (!packageCalories.HasValue)
                return packageSize;

            return $"{packageSize} · {packageCalories.Value} kcal";
        }

        // create nutrition per 100g text
        private static string CreateNutritionPer100gText(ShoppingListHistoryItemModel item)
        {
            string calories = item.CaloriesPer100gSnapshot.HasValue
                ? $"{item.CaloriesPer100gSnapshot.Value} kcal" : "— kcal";
            string proteins = item.ProteinsPer100gSnapshot.HasValue
                ? FormatMacro(item.ProteinsPer100gSnapshot.Value) : "—";
            string fats = item.FatsPer100gSnapshot.HasValue
                ? FormatMacro(item.FatsPer100gSnapshot.Value) : "—";
            string carbs = item.CarbohydratesPer100gSnapshot.HasValue
                ? FormatMacro(item.CarbohydratesPer100gSnapshot.Value) : "—";

            return $"100g: {calories} · P {proteins} · F {fats} · C {carbs}";
        }

        // create nutrition summary
        private static string CreateNutritionSummaryHtml(
            List<ShoppingListHistoryItemModel> shoppingListHistoryItems)
        {
            bool hasNutritionData = shoppingListHistoryItems.Any(item =>
                item.CaloriesPer100gSnapshot.HasValue ||
                item.ProteinsPer100gSnapshot.HasValue ||
                item.FatsPer100gSnapshot.HasValue ||
                item.CarbohydratesPer100gSnapshot.HasValue);

            if (!hasNutritionData)
                return string.Empty;

            decimal totalCalories = shoppingListHistoryItems.Sum(item =>
                CalculateTotalNutritionValue(item.CaloriesPer100gSnapshot, item));
            decimal totalProteins = shoppingListHistoryItems.Sum(item =>
                CalculateTotalNutritionValue(item.ProteinsPer100gSnapshot, item));
            decimal totalFats = shoppingListHistoryItems.Sum(item =>
                CalculateTotalNutritionValue(item.FatsPer100gSnapshot, item));
            decimal totalCarbs = shoppingListHistoryItems.Sum(item =>
                CalculateTotalNutritionValue(item.CarbohydratesPer100gSnapshot, item));

            return $"{Math.Round(totalCalories, 0)} kcal &nbsp;·&nbsp;  P {FormatMacro(totalProteins)} " +
                $"&nbsp;·&nbsp; F {FormatMacro(totalFats)} &nbsp;·&nbsp; C {FormatMacro(totalCarbs)}";
        }

        // calculate calories for one product package
        private static int? CalculatePackageCalories(ShoppingListHistoryItemModel item)
        {
            if (!item.CaloriesPer100gSnapshot.HasValue)
                return null;

            decimal packageSizeIn100g = GetPackageSizeIn100g(item);
            decimal packageCalories = item.CaloriesPer100gSnapshot.Value * packageSizeIn100g;

            return Convert.ToInt32(Math.Round(packageCalories, 0));
        }

        // calculate total nutrition value for all product quantities
        private static decimal CalculateTotalNutritionValue(decimal? valuePer100g,
            ShoppingListHistoryItemModel item)
        {
            if (!valuePer100g.HasValue)
                return 0;

            decimal packageSizeIn100g = GetPackageSizeIn100g(item);
            return valuePer100g.Value * packageSizeIn100g * item.Quantity;
        }

        // calculate package size in 100g/100ml units
        private static decimal GetPackageSizeIn100g(ShoppingListHistoryItemModel item)
        {
            decimal packageSize = item.PackageSizeSnapshot <= 0 ? 1 : item.PackageSizeSnapshot;

            return item.UnitSnapshot switch
            {
                ProductUnit.Kilogram => packageSize * 10,
                ProductUnit.Liter => packageSize * 10,
                ProductUnit.Gram => packageSize / 100,
                ProductUnit.Milliliter => packageSize / 100,
                _ => packageSize / 100
            };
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

        // format package size with product unit
        private static string FormatPackageSize(decimal packageSize, ProductUnit unit)
        {
            string value = packageSize.ToString("0.##", CultureInfo.InvariantCulture);

            return unit switch
            {
                ProductUnit.Gram => $"{value} g",
                ProductUnit.Kilogram => $"{value} kg",
                ProductUnit.Milliliter => $"{value} ml",
                ProductUnit.Liter => $"{value} l",
                ProductUnit.Pack => $"{value} pack",
                ProductUnit.Bottle => $"{value} bottle",
                ProductUnit.Box => $"{value} box",
                _ => $"{value} pcs"
            };
        }

        // format macro value
        private static string FormatMacro(decimal value) =>
            $"{value.ToString("0.#", CultureInfo.InvariantCulture)}g";

        // format product price for email
        private static string FormatPrice(decimal price) =>
            $"{price.ToString("0.00", CultureInfo.InvariantCulture)} ₴";

        // format discount percent
        private static string FormatPercent(decimal percent) =>
            percent.ToString("0.#", CultureInfo.InvariantCulture) + "%";
    }
}
