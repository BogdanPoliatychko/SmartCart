using Microsoft.AspNetCore.Mvc;
using ServerAPI.Models;
using ServerAPI.Repositories;
using ServerAPI.Services.Email;
using ServerAPI.Services.Pdf;
using ServerAPI.Services.Security;
using System.Text;

namespace ServerAPI.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController(IUserRepository userRepository, IProductRepository productRepository,
    IMarketRepository marketRepository, ILogger<UserController> logger,
    IEmailService emailService, IShoppingListPdfService shoppingListPdfService) : ControllerBase
    {
        private readonly IUserRepository _userRepository = userRepository; // user repository
        private readonly IProductRepository _productRepository = productRepository; // product repository
        private readonly IMarketRepository _marketRepository = marketRepository; // market repository

        private readonly IEmailService _emailService = emailService; // email service contract
        private readonly IShoppingListPdfService _shoppingListPdfService = shoppingListPdfService; // PDF service

        private readonly ILogger<UserController> _logger = logger; // user controller logger

        // get all users
        [HttpGet]
        public async Task<ActionResult<List<UserModel>>> GetAll()
        {
            // start logging
            DateTime startTime = DateTime.Now;
            _logger.LogInformation(
                "GET All Users action\n\t" +
                "START: ({StartDate} | {StartTime})",
                DateOnly.FromDateTime(startTime),
                startTime.TimeOfDay);

            // get all users
            List<UserModel> users = await _userRepository.GetAllAsync();

            // end logging
            DateTime endTime = DateTime.Now;
            TimeSpan timeDiff = endTime - startTime;

            // end logging on error
            if (users == null)
            {
                _logger.LogError(
                    "GET All Users impossible without data source ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound();
            }

            // end logging on success
            _logger.LogInformation(
                "GET All Users returned {RowCount} rows ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                users.Count,
                timeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(endTime),
                endTime.TimeOfDay);

            return Ok(users);
        }

        // get user by ID
        [HttpGet("{userID}")]
        public async Task<ActionResult<UserModel>> GetById(string userID)
        {
            // start logging
            DateTime startTime = DateTime.Now;
            _logger.LogInformation(
                "GET User by ID action\n\t" +
                "START: ({StartDate} | {StartTime})",
                DateOnly.FromDateTime(startTime),
                startTime.TimeOfDay);

            // get user by ID
            UserModel? user = await _userRepository.GetByIdAsync(userID);

            // end logging
            DateTime endTime = DateTime.Now;
            TimeSpan timeDiff = endTime - startTime;

            // end logging if user was not found
            if (user == null)
            {
                _logger.LogWarning(
                    "GET User by ID returned 0 rows ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound();
            }

            // end logging on success
            _logger.LogInformation(
                "GET User by ID returned 1 row ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                timeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(endTime),
                endTime.TimeOfDay);

            return Ok(user);
        }

        // login user by auth token
        [HttpGet("login-by-token")]
        public async Task<ActionResult<UserModel>> LoginByToken(string authToken)
        {
            // start logging
            DateTime startTime = DateTime.Now;
            _logger.LogInformation(
                "GET User Login by Token action\n\t" +
                "START: ({StartDate} | {StartTime})",
                DateOnly.FromDateTime(startTime),
                startTime.TimeOfDay);

            // decode authToken from hash to email + ' ' + password
            string decodedToken;
            try { decodedToken = Encoding.UTF8.GetString(Convert.FromBase64String(authToken)); }
            catch { return BadRequest(); }

            string[] decodedSplittedToken = decodedToken.Split(' ');
            if (decodedSplittedToken.Length < 2)
                return BadRequest();

            string email = decodedSplittedToken.First();
            string password = decodedSplittedToken.Last();

            // find user by email
            UserModel? currentUser = await _userRepository.GetByEmailAsync(email);

            // verify password
            bool isPasswordVerified = false;
            PasswordHasher passwordHasher = new();
            if (currentUser?.Password != null &&
                passwordHasher.Verify(password, currentUser.Password))
                isPasswordVerified = true;

            // end logging
            DateTime endTime = DateTime.Now;
            TimeSpan timeDiff = endTime - startTime;

            // end logging on warning
            if (currentUser == null)
            {
                _logger.LogWarning(
                    "GET User Login by Token returned 0 rows ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return BadRequest();
            }
            if (!isPasswordVerified)
            {
                _logger.LogWarning(
                    "GET User Login by Token returned wrong password ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return Unauthorized();
            }

            // end logging on success
            _logger.LogInformation(
                "GET User Login by Token returned 1 row ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                timeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(endTime),
                endTime.TimeOfDay);

            return Ok(currentUser);
        }

        // create new user
        [HttpPost]
        public async Task<ActionResult<UserModel>> Post(UserModel user)
        {
            // start logging
            DateTime startTime = DateTime.Now;
            _logger.LogInformation(
                "POST User action\n\t" +
                "START: ({StartDate} | {StartTime})",
                DateOnly.FromDateTime(startTime),
                startTime.TimeOfDay);

            // hashing password
            PasswordHasher _passwordHasher = new();
            user.Password = _passwordHasher.Hash(user.Password);

            // add new user
            UserModel createdUser = await _userRepository.CreateAsync(user);

            // end logging
            DateTime endTime = DateTime.Now;
            TimeSpan timeDiff = endTime - startTime;

            // end logging on warning
            if (createdUser == null)
            {
                _logger.LogWarning(
                    "POST User inserted 0 rows ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return BadRequest();
            }

            // send welcome email without breaking registration if email sending fails
            await SendWelcomeEmailWithoutBreakingRegistration(createdUser);

            // end logging on success
            _logger.LogInformation(
                "POST User 1 row inserted ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                timeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(endTime),
                endTime.TimeOfDay);

            return CreatedAtAction(nameof(GetById), new { userID = createdUser.ID }, createdUser);
        }

        // send welcome email without breaking registration if email sending fails
        private async Task SendWelcomeEmailWithoutBreakingRegistration(UserModel createdUser)
        {
            if (createdUser == null)
                return;

            try { await _emailService.SendWelcomeEmailAsync(createdUser); }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Welcome email could not be sent to user {UserEmail}",
                    createdUser.Email);
            }
        }

        // save shopping list history from current user shopping list
        [HttpPost("{userID}/save-shopping-list-history")]
        public async Task<ActionResult<UserModel>> SaveShoppingListHistoryFromShoppingList(string userID)
        {
            // start logging
            DateTime startTime = DateTime.Now;
            _logger.LogInformation(
                "POST Shopping List History action\n\t" +
                "START: ({StartDate} | {StartTime})",
                DateOnly.FromDateTime(startTime),
                startTime.TimeOfDay);

            // get user by ID
            UserModel? currentUser = await _userRepository.GetByIdAsync(userID);

            // end logging on warning
            if (currentUser == null)
            {
                DateTime endTime = DateTime.Now;
                TimeSpan timeDiff = endTime - startTime;

                _logger.LogWarning(
                    "POST Shopping List History user not found ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound("User was not found.");
            }

            // normalize user data
            currentUser.Normalize();

            // end logging on warning
            if (currentUser.ShoppingListItems == null || currentUser.ShoppingListItems.Count == 0)
            {
                DateTime endTime = DateTime.Now;
                TimeSpan timeDiff = endTime - startTime;

                _logger.LogWarning(
                    "POST Shopping List History shopping list is empty ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return BadRequest("Shopping list is empty.");
            }

            // create history items from current shopping list snapshot
            List<ShoppingListHistoryItemModel> shoppingListHistoryItems =
                await CreateShoppingListHistoryItemsAsync(currentUser);

            // end logging on warning
            if (shoppingListHistoryItems.Count == 0)
            {
                DateTime endTime = DateTime.Now;
                TimeSpan timeDiff = endTime - startTime;

                _logger.LogWarning(
                    "POST Shopping List History inserted 0 history rows ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return BadRequest("Shopping list history could not be created.");
            }

            // save updated user
            UserModel? updatedUser = await AddShoppingListHistoryItemsToUserAsync(
                userID, currentUser, shoppingListHistoryItems);

            // end logging on warning
            if (updatedUser == null)
            {
                DateTime endTime = DateTime.Now;
                TimeSpan timeDiff = endTime - startTime;

                _logger.LogWarning(
                    "POST Shopping List History updated 0 users ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound("User was not found while saving shopping list history.");
            }

            // end logging
            DateTime successEndTime = DateTime.Now;
            TimeSpan successTimeDiff = successEndTime - startTime;

            // end logging on success
            _logger.LogInformation(
                "POST Shopping List History {HistoryItemsCount} rows inserted, " +
                "1 user updated ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                shoppingListHistoryItems.Count,
                successTimeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(successEndTime),
                successEndTime.TimeOfDay);

            return Ok(updatedUser);
        }

        // create shopping list history item snapshots from user's current shopping list
        private async Task<List<ShoppingListHistoryItemModel>> CreateShoppingListHistoryItemsAsync(
            UserModel currentUser)
        {
            List<ShoppingListHistoryItemModel> shoppingListHistoryItems = [];

            if (currentUser?.ShoppingListItems == null)
                return shoppingListHistoryItems;

            DateTime savedAt = DateTime.Now;

            // process all shopping list items
            foreach (ShoppingListItemModel shoppingListItem in currentUser.ShoppingListItems)
            {
                if (shoppingListItem == null || string.IsNullOrWhiteSpace(shoppingListItem.ProductID))
                    continue;

                // get product by ID
                ProductModel? product = await _productRepository.GetByIdAsync(shoppingListItem.ProductID);

                if (product == null)
                    continue;

                // get product market by ID
                MarketModel? market = string.IsNullOrWhiteSpace(product.MarketID)
                    ? null : await _marketRepository.GetByIdAsync(product.MarketID);

                // create shopping list history item snapshot
                ShoppingListHistoryItemModel shoppingListHistoryItem = 
                    new(currentUser.ID, product, market, shoppingListItem, savedAt);

                // add history item to result list
                shoppingListHistoryItems.Add(shoppingListHistoryItem);
            }

            return shoppingListHistoryItems;
        }

        // export current shopping list to user email
        [HttpPost("{userID}/shopping-list/export/email")]
        public async Task<ActionResult<UserModel>> ExportShoppingListToEmail(string userID)
        {
            // start logging
            DateTime startTime = DateTime.Now;
            _logger.LogInformation(
                "POST Shopping List Export Email action\n\t" +
                "START: ({StartDate} | {StartTime})",
                DateOnly.FromDateTime(startTime),
                startTime.TimeOfDay);

            // get user by ID
            UserModel? currentUser = await _userRepository.GetByIdAsync(userID);

            // end logging on warning
            if (currentUser == null)
            {
                DateTime endTime = DateTime.Now;
                TimeSpan timeDiff = endTime - startTime;
                _logger.LogWarning(
                    "POST Shopping List Export Email user not found ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound("User was not found.");
            }

            // normalize user data
            currentUser.Normalize();

            // end logging on warning
            if (string.IsNullOrWhiteSpace(currentUser.Email))
            {
                DateTime endTime = DateTime.Now;
                TimeSpan timeDiff = endTime - startTime;
                _logger.LogWarning(
                    "POST Shopping List Export Email user email is empty ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return BadRequest("User email is empty.");
            }

            // end logging on warning
            if (currentUser.ShoppingListItems == null || currentUser.ShoppingListItems.Count == 0)
            {
                DateTime endTime = DateTime.Now;
                TimeSpan timeDiff = endTime - startTime;
                _logger.LogWarning(
                    "POST Shopping List Export Email shopping list is empty ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return BadRequest("Shopping list is empty.");
            }

            // create shopping list history item snapshots for email export
            List<ShoppingListHistoryItemModel> shoppingListHistoryItems =
                await CreateShoppingListHistoryItemsAsync(currentUser);

            // end logging on warning
            if (shoppingListHistoryItems.Count == 0)
            {
                DateTime endTime = DateTime.Now;
                TimeSpan timeDiff = endTime - startTime;
                _logger.LogWarning(
                    "POST Shopping List Export Email created 0 export rows ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return BadRequest("Shopping list export data could not be created.");
            }

            try // send shopping list email to user
            {                
                await _emailService.SendShoppingListEmailAsync(currentUser, shoppingListHistoryItems);
            }
            catch (Exception ex)// end logging on error
            {                
                DateTime endTime = DateTime.Now;
                TimeSpan timeDiff = endTime - startTime;
                _logger.LogError(ex,
                    "POST Shopping List Export Email failed " +
                    "for user {UserID} and email {UserEmail} ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    currentUser.ID,
                    currentUser.Email,
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Shopping list email could not be sent.");
            }

            // add exported shopping list items to user shopping list history
            UserModel? updatedUser = await AddShoppingListHistoryItemsToUserAsync(
                userID, currentUser, shoppingListHistoryItems);

            // end logging on warning
            if (updatedUser == null)
            {
                DateTime endTime = DateTime.Now;
                TimeSpan timeDiff = endTime - startTime;
                _logger.LogWarning(
                    "POST Shopping List Export Email email sent but updated 0 users ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound("User was not found while saving shopping list history.");
            }

            // end logging
            DateTime successEndTime = DateTime.Now;
            TimeSpan successTimeDiff = successEndTime - startTime;

            // end logging on success
            _logger.LogInformation(
                "POST Shopping List Export Email email sent, {HistoryItemsCount} history rows inserted, " +
                "1 user updated ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                shoppingListHistoryItems.Count,
                successTimeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(successEndTime),
                successEndTime.TimeOfDay);

            // return updated user
            return Ok(updatedUser);
        }

        // export current shopping list to PDF file
        [HttpPost("{userID}/shopping-list/export/pdf")]
        public async Task<IActionResult> ExportShoppingListToPdf(string userID)
        {
            // start logging
            DateTime startTime = DateTime.Now;
            _logger.LogInformation(
                "POST Shopping List Export PDF action\n\t" +
                "START: ({StartDate} | {StartTime})",
                DateOnly.FromDateTime(startTime),
                startTime.TimeOfDay);

            // get user by ID
            UserModel? currentUser = await _userRepository.GetByIdAsync(userID);

            // end logging on warning
            if (currentUser == null)
            {
                DateTime endTime = DateTime.Now;
                TimeSpan timeDiff = endTime - startTime;

                _logger.LogWarning(
                    "POST Shopping List Export PDF user not found ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound("User was not found.");
            }

            // normalize user data
            currentUser.Normalize();

            // end logging on warning
            if (currentUser.ShoppingListItems == null || currentUser.ShoppingListItems.Count == 0)
            {
                DateTime endTime = DateTime.Now;
                TimeSpan timeDiff = endTime - startTime;

                _logger.LogWarning(
                    "POST Shopping List Export PDF shopping list is empty ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return BadRequest("Shopping list is empty.");
            }

            // create shopping list history item snapshots for PDF export
            List<ShoppingListHistoryItemModel> shoppingListHistoryItems =
                await CreateShoppingListHistoryItemsAsync(currentUser);

            // end logging on warning
            if (shoppingListHistoryItems.Count == 0)
            {
                DateTime endTime = DateTime.Now;
                TimeSpan timeDiff = endTime - startTime;

                _logger.LogWarning(
                    "POST Shopping List Export PDF created 0 export rows ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return BadRequest("Shopping list export data could not be created.");
            }

            byte[] pdfBytes;

            try
            {
                // generate shopping list PDF file bytes
                pdfBytes = _shoppingListPdfService.GenerateShoppingListPdf(
                    currentUser,
                    shoppingListHistoryItems);
            }
            catch (Exception ex)
            {
                // end logging on error
                DateTime endTime = DateTime.Now;
                TimeSpan timeDiff = endTime - startTime;

                _logger.LogError(ex,
                    "POST Shopping List Export PDF generation failed " +
                    "for user {UserID} ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    currentUser.ID,
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Shopping list PDF could not be generated.");
            }

            // add exported shopping list items to user shopping list history
            UserModel? updatedUser = await AddShoppingListHistoryItemsToUserAsync(
                userID, currentUser, shoppingListHistoryItems);

            // end logging on warning
            if (updatedUser == null)
            {
                DateTime endTime = DateTime.Now;
                TimeSpan timeDiff = endTime - startTime;

                _logger.LogWarning(
                    "POST Shopping List Export PDF PDF generated but updated 0 users ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound("User was not found while saving shopping list history.");
            }

            // create PDF file name
            string fileName = $"SmartCart_ShoppingList_{DateTime.Now:yyyyMMdd_HHmm}.pdf";

            // end logging
            DateTime successEndTime = DateTime.Now;
            TimeSpan successTimeDiff = successEndTime - startTime;

            // end logging on success
            _logger.LogInformation(
                "POST Shopping List Export PDF PDF generated, {HistoryItemsCount} history rows inserted, " +
                "1 user updated ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                shoppingListHistoryItems.Count,
                successTimeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(successEndTime),
                successEndTime.TimeOfDay);

            // return generated PDF file
            return File(pdfBytes, "application/pdf", fileName);
        }

        // create Telegram link code for user
        [HttpPost("{userID}/telegram/link-code")]
        public async Task<ActionResult<string>> CreateTelegramLinkCode(string userID)
        {
            DateTime startTime = DateTime.Now;
            _logger.LogInformation(
                "POST Telegram Link Code action\n\t" +
                "START: ({StartDate} | {StartTime})",
                DateOnly.FromDateTime(startTime),
                startTime.TimeOfDay);

            // get user by ID
            UserModel? currentUser = await _userRepository.GetByIdAsync(userID);

            // end logging on warning
            if (currentUser == null)
            {
                DateTime endTime = DateTime.Now;
                TimeSpan timeDiff = endTime - startTime;
                _logger.LogWarning(
                    "POST Telegram Link Code user not found ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound("User was not found.");
            }

            // generate one-time Telegram link code
            string telegramLinkCode = Random.Shared.Next(100000, 999999).ToString();

            // set Telegram link code expiration date
            DateTime expiresAt = DateTime.Now.AddMinutes(10);

            // save Telegram link code to user
            UserModel? updatedUser = await _userRepository.SetTelegramLinkCodeAsync(
                userID, telegramLinkCode, expiresAt);

            // end logging on warning
            if (updatedUser == null)
            {
                DateTime endTime = DateTime.Now;
                TimeSpan timeDiff = endTime - startTime;

                _logger.LogWarning(
                    "POST Telegram Link Code updated 0 users ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound("User was not found while creating Telegram link code.");
            }

            DateTime successEndTime = DateTime.Now;
            TimeSpan successTimeDiff = successEndTime - startTime;

            // end logging on success
            _logger.LogInformation(
                "POST Telegram Link Code 1 code created, 1 user updated ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                successTimeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(successEndTime),
                successEndTime.TimeOfDay);

            return Ok(telegramLinkCode);
        }

        // add generated shopping list history snapshots to user and save changes
        private async Task<UserModel?> AddShoppingListHistoryItemsToUserAsync(string userID,
            UserModel currentUser, List<ShoppingListHistoryItemModel> shoppingListHistoryItems)
        {
            if (currentUser == null)
                return null;

            if (shoppingListHistoryItems == null || shoppingListHistoryItems.Count == 0)
                return currentUser;

            // append history items without replacing whole user document
            return await _userRepository.AddShoppingListHistoryItemsAsync(
                userID, shoppingListHistoryItems);
        }

        // update existing user by ID
        [HttpPut("{userID}")]
        public async Task<ActionResult<UserModel>> Put(string userID, UserModel user)
        {
            // start logging
            DateTime startTime = DateTime.Now;

            _logger.LogInformation(
                "PUT User by ID action\n\t" +
                "START: ({StartDate} | {StartTime})",
                DateOnly.FromDateTime(startTime),
                startTime.TimeOfDay);

            // get existing user
            UserModel? existingUser = await _userRepository.GetByIdAsync(userID);

            if (existingUser == null)
            {
                DateTime endTime = DateTime.Now;
                TimeSpan timeDiff = endTime - startTime;

                _logger.LogWarning(
                    "PUT User by ID returned 0 rows ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound("User was not found.");
            }

            existingUser.Normalize();
            user.Normalize();

            // keep server-controlled data
            user.ID = existingUser.ID;
            user.CreatedAt = existingUser.CreatedAt;
            user.IsDeleted = existingUser.IsDeleted;

            // regular user update must not overwrite shopping list history
            user.ShoppingListHistoryItems = existingUser.ShoppingListHistoryItems;
            user.MarkAsUpdated();

            // update user
            UserModel? updatedUser = await _userRepository.UpdateAsync(userID, user);

            DateTime successEndTime = DateTime.Now;
            TimeSpan successTimeDiff = successEndTime - startTime;

            if (updatedUser == null)
            {
                _logger.LogWarning(
                    "PUT User by ID updated 0 rows ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    successTimeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(successEndTime),
                    successEndTime.TimeOfDay);

                return NotFound("User was not found while updating.");
            }

            _logger.LogInformation(
                "PUT User by ID 1 row updated ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                successTimeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(successEndTime),
                successEndTime.TimeOfDay);

            return Ok(updatedUser);
        }

        // clear user's shopping list history
        [HttpDelete("{userID}/shopping-list-history")]
        public async Task<ActionResult<UserModel>> ClearShoppingListHistory(string userID)
        {
            // start logging
            DateTime startTime = DateTime.Now;
            _logger.LogInformation(
                "DELETE Shopping List History action\n\t" +
                "START: ({StartDate} | {StartTime})",
                DateOnly.FromDateTime(startTime),
                startTime.TimeOfDay);

            // clear user's shopping list history
            UserModel? updatedUser = await _userRepository.ClearShoppingListHistoryAsync(userID);

            // end logging on warning
            if (updatedUser == null)
            {
                DateTime endTime = DateTime.Now;
                TimeSpan timeDiff = endTime - startTime;

                _logger.LogWarning(
                    "DELETE Shopping List History user not found or updated 0 users ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound("User was not found.");
            }

            // end logging
            DateTime successEndTime = DateTime.Now;
            TimeSpan successTimeDiff = successEndTime - startTime;

            // end logging on success
            _logger.LogInformation(
                "DELETE Shopping List History 1 user updated ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                successTimeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(successEndTime),
                successEndTime.TimeOfDay);

            // return updated user
            return Ok(updatedUser);
        }

        // delete user by ID
        [HttpDelete("{userID}")]
        public async Task<IActionResult> Delete(string userID)
        {
            // start logging
            DateTime startTime = DateTime.Now;
            _logger.LogInformation(
                "DELETE User by ID action\n\t" +
                "START: ({StartDate} | {StartTime})",
                DateOnly.FromDateTime(startTime),
                startTime.TimeOfDay);

            // delete user by ID
            bool isDeleted = await _userRepository.DeleteAsync(userID);

            // end logging
            DateTime endTime = DateTime.Now;
            TimeSpan timeDiff = endTime - startTime;

            // end logging if user was not found
            if (!isDeleted)
            {
                _logger.LogWarning(
                    "DELETE User by ID returned 0 rows ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound();
            }

            // end logging on success
            _logger.LogInformation(
                "DELETE User by ID 1 row deleted ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                timeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(endTime),
                endTime.TimeOfDay);

            return NoContent();
        }
    }
}
