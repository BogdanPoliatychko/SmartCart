namespace SmartCart.Models
{
    public class AddressModel
    {
        public string Country { get; set; } // country name
        public string City { get; set; } // city name
        public string Street { get; set; } // street name
        public string Building { get; set; } // building number
        public string PostalCode { get; set; } // postal code
        public string Apartment { get; set; } // apartment number

        public double? Latitude { get; set; } // address latitude
        public double? Longitude { get; set; } // address longitude

        // default constructor
        public AddressModel()
        {
            Country = string.Empty;
            City = string.Empty;
            Street = string.Empty;
            Building = string.Empty;
            PostalCode = string.Empty;
            Apartment = string.Empty;
            Latitude = null;
            Longitude = null;
        }

        // constructor without apartment and coordinates
        public AddressModel(string country, string city, string street, string building, string postalCode)
            : this(country, city, street, building, postalCode, string.Empty, null, null) { }

        // constructor with full address data
        public AddressModel(string country, string city, string street, string building, string postalCode,
            string apartment, double? latitude, double? longitude)
        {
            Country = country ?? string.Empty;
            City = city ?? string.Empty;
            Street = street ?? string.Empty;
            Building = building ?? string.Empty;
            PostalCode = postalCode ?? string.Empty;
            Apartment = apartment ?? string.Empty;
            Latitude = latitude;
            Longitude = longitude;
        }

        // get full address as text
        public string GetFullAddress()
        {
            string apartmentPart = string.IsNullOrWhiteSpace(Apartment)
                ? string.Empty : $", apartment {Apartment}";

            return $"{Country}, {City}, {Street}, {Building}{apartmentPart}, {PostalCode}";
        }

        // check if address has coordinates
        public bool HasCoordinates() => Latitude.HasValue && Longitude.HasValue;
    }
}
