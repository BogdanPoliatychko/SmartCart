using System;
using System.Net.Mail;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace SmartCart.Models
{
    public class UserModel
    {
        public string ID { get; set; } // user ID

        public Roles Role { get; set; } // user role

        public string FirstName { get; set; } // user first name
        public string LastName { get; set; } // user last name

        public string Email { get; set; } // user email
        public string Password { get; set; } // user password

        public DateTime Birthdate { get; set; } // user birthdate

        public AddressModel Address { get; set; } // user address

        public string Phone { get; set; } // user phone number
        public string ProfilePicture { get; set; } // user profile picture file name

        public List<ShoppingListItemModel> ShoppingListItems { get; set; } // user shopping list items
        // user shopping list history items
        public List<ShoppingListHistoryItemModel> ShoppingListHistoryItems { get; set; }

        public List<string> FavoriteProductIDs { get; set; } // favorite product IDs
        public List<string> FavoriteMarketIDs { get; set; } // favorite market IDs

        public List<string> ManagedMarketIDs { get; set; } // market IDs managed by user

        public bool IsBlocked { get; set; } // user blocked flag
        public bool IsEmailConfirmed { get; set; } // email confirmation flag

        public long? TelegramChatID { get; set; } // linked Telegram chat ID
        public string TelegramLinkCode { get; set; } // temporary Telegram link code
        public DateTime? TelegramLinkCodeExpiresAt { get; set; } // Telegram link code expiration date

        public DateTime CreatedAt { get; set; } // user creation date
        public DateTime UpdatedAt { get; set; } // user last update date
        public DateTime? LastLoginAt { get; set; } // user last login date

        public bool IsDeleted { get; set; } // soft delete flag

        // default constructor
        public UserModel()
        {
            ID = string.Empty;

            Role = Roles.User;

            FirstName = string.Empty;
            LastName = string.Empty;

            Email = string.Empty;
            Password = string.Empty;

            Birthdate = DateTime.MinValue;

            Address = new AddressModel();

            Phone = string.Empty;
            ProfilePicture = string.Empty;

            ShoppingListItems = new List<ShoppingListItemModel>();
            ShoppingListHistoryItems = new List<ShoppingListHistoryItemModel>();

            FavoriteProductIDs = new List<string>();
            FavoriteMarketIDs = new List<string>();

            ManagedMarketIDs = new List<string>();

            IsBlocked = false;
            IsEmailConfirmed = false;

            TelegramChatID = null;
            TelegramLinkCode = string.Empty;
            TelegramLinkCodeExpiresAt = null;

            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
            LastLoginAt = null;

            IsDeleted = false;
        }

        // constructor with generated ID
        public UserModel(Roles role, string firstName, string lastName, string email, string password,
            DateTime birthdate, AddressModel address, string phone, string profilePicture,
            List<ShoppingListItemModel> shoppingListItems = null)
            : this( GenerateID(), role, firstName, lastName, email, password, birthdate, address, phone, 
                  profilePicture, shoppingListItems, new List<ShoppingListHistoryItemModel>(), new List<string>(), 
                  new List<string>(), new List<string>(), false, false, DateTime.Now, DateTime.Now, null, false) { }

        // constructor with custom ID
        public UserModel(string id, Roles role, string firstName, string lastName, string email, string password,
            DateTime birthdate, AddressModel address, string phone, string profilePicture,
            List<ShoppingListItemModel> shoppingListItems = null)
            : this(id, role, firstName, lastName, email, password, birthdate, address, phone, profilePicture,
                  shoppingListItems, new List<ShoppingListHistoryItemModel>(), new List<string>(), new List<string>(),
                  new List<string>(), false, false, DateTime.Now, DateTime.Now, null, false) { }

        // constructor with full user data
        public UserModel(string id, Roles role, string firstName, string lastName, string email, string password,
            DateTime birthdate, AddressModel address, string phone, string profilePicture,
            List<ShoppingListItemModel> shoppingListItems, List<ShoppingListHistoryItemModel> shoppingListHistoryItems,
            List<string> favoriteProductIDs, List<string> favoriteMarketIDs, List<string> managedMarketIDs,
            bool isBlocked, bool isEmailConfirmed, DateTime createdAt, DateTime updatedAt, DateTime? lastLoginAt,
            bool isDeleted)
        {
            ID = string.IsNullOrWhiteSpace(id) ? GenerateID() : id;

            Role = role;

            FirstName = firstName ?? string.Empty;
            LastName = lastName ?? string.Empty;

            Email = email ?? string.Empty;
            Password = password ?? string.Empty;

            Birthdate = birthdate;

            Address = address ?? new AddressModel();

            Phone = phone ?? string.Empty;
            ProfilePicture = profilePicture ?? string.Empty;

            ShoppingListItems = shoppingListItems ?? new List<ShoppingListItemModel>();
            ShoppingListHistoryItems = shoppingListHistoryItems ?? new List<ShoppingListHistoryItemModel>();

            FavoriteProductIDs = favoriteProductIDs ?? new List<string>();
            FavoriteMarketIDs = favoriteMarketIDs ?? new List<string>();

            ManagedMarketIDs = managedMarketIDs ?? new List<string>();

            IsBlocked = isBlocked;
            IsEmailConfirmed = isEmailConfirmed;

            TelegramChatID = null;
            TelegramLinkCode = string.Empty;
            TelegramLinkCodeExpiresAt = null;

            CreatedAt = createdAt == default ? DateTime.Now : createdAt;
            UpdatedAt = updatedAt == default ? DateTime.Now : updatedAt;
            LastLoginAt = lastLoginAt;

            IsDeleted = isDeleted;

            Normalize();
        }

        // normalize user data after loading from database
        public void Normalize()
        {
            ID ??= string.Empty;

            FirstName ??= string.Empty;
            LastName ??= string.Empty;

            Email ??= string.Empty;
            Password ??= string.Empty;

            Address ??= new AddressModel();

            Phone ??= string.Empty;
            ProfilePicture ??= string.Empty;

            ShoppingListItems ??= new List<ShoppingListItemModel>();
            ShoppingListHistoryItems ??= new List<ShoppingListHistoryItemModel>();

            FavoriteProductIDs ??= new List<string>();
            FavoriteMarketIDs ??= new List<string>();

            ManagedMarketIDs ??= new List<string>();

            foreach (ShoppingListItemModel shoppingListItem in ShoppingListItems)
                shoppingListItem.Normalize();

            foreach (ShoppingListHistoryItemModel shoppingListHistoryItem in ShoppingListHistoryItems)
                shoppingListHistoryItem.Normalize();

            TelegramLinkCode ??= string.Empty;
            if (TelegramLinkCodeExpiresAt.HasValue && TelegramLinkCodeExpiresAt.Value < DateTime.Now)
            {
                TelegramLinkCode = string.Empty;
                TelegramLinkCodeExpiresAt = null;
            }

            if (CreatedAt == default)
                CreatedAt = DateTime.Now;

            if (UpdatedAt == default)
                UpdatedAt = DateTime.Now;
        }

        // generate unique user ID
        private static string GenerateID() => Guid.NewGuid().ToString("N").Substring(0, 16).ToUpperInvariant();

        // mark user as updated
        public void MarkAsUpdated() => UpdatedAt = DateTime.Now;

        // add item to shopping list history
        public void AddShoppingListHistoryItem(ShoppingListHistoryItemModel shoppingListHistoryItem)
        {
            // create shopping list history list if it is missing
            ShoppingListHistoryItems ??= new List<ShoppingListHistoryItemModel>();

            if (shoppingListHistoryItem == null)
                return;

            shoppingListHistoryItem.Normalize();

            // add item to shopping list history
            ShoppingListHistoryItems.Add(shoppingListHistoryItem);

            MarkAsUpdated();
        }

        // clear user shopping list
        public void ClearShoppingList()
        {
            ShoppingListItems ??= new List<ShoppingListItemModel>();
            ShoppingListItems.Clear();

            MarkAsUpdated();
        }

        // check if email is valid
        public bool IsValidEmail(string email, out string warningMessage)
        {
            warningMessage = "Email ";

            if (string.IsNullOrWhiteSpace(email))
            {
                warningMessage += "can not be empty";
                return false;
            }
            if (email.EndsWith("."))
            {
                warningMessage += "must have correct syntax";
                return false;
            }

            try
            {
                var mailAddress = new MailAddress(email);
                if (mailAddress.Address == email)
                {
                    warningMessage = string.Empty;
                    return true;
                }
                else
                {
                    warningMessage += "must have correct syntax";
                    return false;
                }
            }
            catch
            {
                warningMessage += "must have correct syntax";
                return false;
            }
        }

        // check if password is valid
        public bool IsValidPassword(string password, out string warningMessage)
        {
            var input = password;
            warningMessage = "Password ";

            var hasNumber = new Regex(@"[0-9]+");
            var hasUpperChar = new Regex(@"[A-Z]+");
            var hasMinimum8Chars = new Regex(@".{8,}");
            var hasMaximum16Chars = new Regex(@"^.{8,16}$");
            var hasLowerChar = new Regex(@"[a-z]+");
            var hasSymbols = new Regex(@"[!@#$%^&*()_+=\[{\]};:<>|./?,-]");

            if (string.IsNullOrWhiteSpace(input))
            {
                warningMessage += "can not be empty";
                return false;
            }
            if (!hasLowerChar.IsMatch(input))
            {
                warningMessage += "must contain at least one lower case letter";
                return false;
            }
            if (!hasUpperChar.IsMatch(input))
            {
                warningMessage += "must contain at least one upper case letter";
                return false;
            }
            if (!hasMinimum8Chars.IsMatch(input))
            {
                warningMessage += "must contain at least 8 characters";
                return false;
            }
            if (!hasMaximum16Chars.IsMatch(input))
            {
                warningMessage += "must contain no more than 16 characters";
                return false;
            }
            if (!hasNumber.IsMatch(input))
            {
                warningMessage += "must contain at least one numeric value";
                return false;
            }
            if (!hasSymbols.IsMatch(input))
            {
                warningMessage += "must contain at least one special case characters";
                return false;
            }

            warningMessage = string.Empty;
            return true;
        }

        // check if birthdate is valid
        public bool IsValidBirthdate(DateTime birthdate, int minAge)
        {
            if (birthdate == DateTime.MinValue) // unassigned
                return false;

            if (DatesDifferenceInYears(birthdate, DateTime.Now) < minAge)
                return false;

            return true;
        }

        // difference between 2 dates in years
        private int DatesDifferenceInYears(DateTime start, DateTime end)
        {
            return end.Year - start.Year - 1 +
                (((end.Month > start.Month) ||
                ((end.Month == start.Month) && (end.Day >= start.Day))) ? 1 : 0);
        }
    }
}
