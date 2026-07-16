namespace SmartCart.Models
{
    // user roles in the system
    public enum Roles
    {
        User = 0,
        Partner = 1,
        Admin = 2
    }

    // product categories
    public enum Categories
    {
        Produce = 0,
        DryGoods = 1,
        MeatSea = 2,
        Bakery = 3,
        Dairy = 4,
        Frozen = 5,
        Drinks = 6,
        Snacks = 7
    }

    // product measurement units
    public enum ProductUnit
    {
        Piece = 0,
        Gram = 1,
        Kilogram = 2,
        Milliliter = 3,
        Liter = 4,
        Pack = 5,
        Bottle = 6,
        Box = 7
    }

    // product availability status
    public enum ProductStatus
    {
        Active = 0,
        Hidden = 1,
        OutOfStock = 2,
        Discontinued = 3
    }

    // market availability status
    public enum MarketStatus
    {
        Active = 0,
        Hidden = 1,
        Closed = 2
    }
}
