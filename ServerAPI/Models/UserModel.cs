using MongoDB.Bson.Serialization.Attributes;

namespace ServerAPI.Models
{
    public class UserModel
    {
        [BsonId]
        [BsonElement("_id")]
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

            ShoppingListItems = [];
            ShoppingListHistoryItems = [];

            FavoriteProductIDs = [];
            FavoriteMarketIDs = [];

            ManagedMarketIDs = [];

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
            List<ShoppingListItemModel>? shoppingListItems = null)
            : this(GenerateID(), role, firstName, lastName, email, password, birthdate, address, phone,
                  profilePicture, shoppingListItems ?? [], [], [], [], [], false, false, 
                  DateTime.Now, DateTime.Now, null, false) { }

        // constructor with custom ID
        public UserModel(string id, Roles role, string firstName, string lastName, string email, string password,
            DateTime birthdate, AddressModel address, string phone, string profilePicture,
            List<ShoppingListItemModel>? shoppingListItems = null)
            : this(id, role, firstName, lastName, email, password, birthdate, address, phone, profilePicture,
                  shoppingListItems ?? [], [], [], [], [], false, false, DateTime.Now, DateTime.Now, null, false) { }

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

            ShoppingListItems = shoppingListItems ?? [];
            ShoppingListHistoryItems = shoppingListHistoryItems ?? [];

            FavoriteProductIDs = favoriteProductIDs ?? [];
            FavoriteMarketIDs = favoriteMarketIDs ?? [];

            ManagedMarketIDs = managedMarketIDs ?? [];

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

            ShoppingListItems ??= [];
            ShoppingListHistoryItems ??= [];

            FavoriteProductIDs ??= [];
            FavoriteMarketIDs ??= [];

            ManagedMarketIDs ??= [];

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
        private static string GenerateID() => Guid.NewGuid().ToString("N")[..16].ToUpperInvariant();

        // mark user as updated
        public void MarkAsUpdated() => UpdatedAt = DateTime.Now;

        // add item to shopping list history
        public void AddShoppingListHistoryItem(ShoppingListHistoryItemModel shoppingListHistoryItem)
        {
            // create shopping list history list if it is missing
            ShoppingListHistoryItems ??= [];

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
            ShoppingListItems ??= [];
            ShoppingListItems.Clear();

            MarkAsUpdated();
        }
    }
}
