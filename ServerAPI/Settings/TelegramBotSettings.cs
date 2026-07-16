namespace ServerAPI.Settings
{
    public class TelegramBotSettings
    {
        public bool IsEnabled { get; set; } // telegram bot enabled flag
        public string BotToken { get; set; } // telegram bot token

        // default constructor
        public TelegramBotSettings()
        {
            IsEnabled = false;
            BotToken = string.Empty;
        }
    }
}
