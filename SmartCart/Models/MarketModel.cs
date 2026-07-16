using System;
using System.Collections.Generic;

namespace SmartCart.Models
{
    public class MarketModel
    {
        public string ID { get; set; } // market ID

        public string Name { get; set; } // market name
        public string Description { get; set; } // market description

        public double Rating { get; set; } // average market rating
        public int RatingsCount { get; set; } // number of ratings

        public string Image { get; set; } // market image file name
        public AddressModel Address { get; set; } // market address

        public string Phone { get; set; } // market phone number
        public string Email { get; set; } // market email
        public string WebsiteUrl { get; set; } // market website URL

        public MarketStatus Status { get; set; } // market status

        public string OwnerUserID { get; set; } // market owner user ID
        public List<string> PartnerUserIDs { get; set; } // partner user IDs

        public DateTime CreatedAt { get; set; } // market creation date
        public DateTime UpdatedAt { get; set; } // market last update date

        public bool IsDeleted { get; set; } // soft delete flag

        // default constructor
        public MarketModel()
        {
            ID = string.Empty;

            Name = string.Empty;
            Description = string.Empty;

            Rating = 0;
            RatingsCount = 0;

            Image = string.Empty;
            Address = new AddressModel();

            Phone = string.Empty;
            Email = string.Empty;
            WebsiteUrl = string.Empty;

            Status = MarketStatus.Active;

            OwnerUserID = string.Empty;
            PartnerUserIDs = new List<string>();

            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;

            IsDeleted = false;
        }

        // constructor with basic market data and generated ID
        public MarketModel(string name, double rating, string image, AddressModel address)
            : this(GenerateID(), name, string.Empty, rating, 0, image, address,
                  string.Empty, string.Empty, string.Empty, MarketStatus.Active, string.Empty, 
                  new List<string>(), DateTime.Now, DateTime.Now, false) { }

        // constructor with basic market data and custom ID
        public MarketModel(string id, string name, double rating, string image, AddressModel address)
            : this(id, name, string.Empty, rating, 0, image, address,
                  string.Empty, string.Empty, string.Empty, MarketStatus.Active, string.Empty, 
                  new List<string>(), DateTime.Now, DateTime.Now, false) { }

        // constructor with full market data
        public MarketModel(string id, string name, string description, double rating, int ratingsCount, string image, 
            AddressModel address, string phone, string email, string websiteUrl, MarketStatus status, 
            string ownerUserID, List<string> partnerUserIDs, DateTime createdAt, DateTime updatedAt, bool isDeleted)
        {
            ID = string.IsNullOrWhiteSpace(id) ? GenerateID() : id;

            Name = name ?? string.Empty;
            Description = description ?? string.Empty;

            Rating = rating;
            RatingsCount = ratingsCount;

            Image = image ?? string.Empty;
            Address = address ?? new AddressModel();

            Phone = phone ?? string.Empty;
            Email = email ?? string.Empty;
            WebsiteUrl = websiteUrl ?? string.Empty;

            Status = status;

            OwnerUserID = ownerUserID ?? string.Empty;
            PartnerUserIDs = partnerUserIDs ?? new List<string>();

            CreatedAt = createdAt == default ? DateTime.Now : createdAt;
            UpdatedAt = updatedAt == default ? DateTime.Now : updatedAt;

            IsDeleted = isDeleted;
        }

        // normalize market data after loading from database
        public void Normalize()
        {
            ID ??= string.Empty;

            Name ??= string.Empty;
            Description ??= string.Empty;

            Image ??= string.Empty;
            Address ??= new AddressModel();

            Phone ??= string.Empty;
            Email ??= string.Empty;
            WebsiteUrl ??= string.Empty;

            OwnerUserID ??= string.Empty;
            PartnerUserIDs ??= new List<string>();

            if (CreatedAt == default)
                CreatedAt = DateTime.Now;

            if (UpdatedAt == default)
                UpdatedAt = DateTime.Now;
        }

        // check if market should be visible for customers
        public bool IsVisibleForCustomers() => !IsDeleted && Status == MarketStatus.Active;

        // check if rating is valid
        public bool IsValidRating(double rating)
        {
            if (rating >= 0 && rating <= 5)
                return true;

            return false;
        }

        // generate unique market ID
        private static string GenerateID() => Guid.NewGuid().ToString("N").Substring(0, 16).ToUpperInvariant();
    }
}
