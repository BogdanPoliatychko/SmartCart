namespace ServerAPI.Settings
{
    public class MongoDbSettings
    {
        public string ConnectionString { get; set; } = string.Empty; // MongoDB connection string
        public string DatabaseName { get; set; } = "SmartCartDb"; // MongoDB database name

        public bool SeedFromJson { get; set; } = true; // seed MongoDB from JSON files
        public bool SeedOnlyWhenEmpty { get; set; } = true; // seed only empty collections
    }
}
