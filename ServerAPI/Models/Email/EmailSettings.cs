namespace ServerAPI.Models.Email
{
    public class EmailSettings
    {
        public string SenderName { get; set; } = string.Empty; // sender display name

        public string SenderEmail { get; set; } = string.Empty; // sender email address

        public string SmtpHost { get; set; } = string.Empty; // SMTP server host

        public int SmtpPort { get; set; } // SMTP server port

        public bool EnableSsl { get; set; } // enable SSL for SMTP connection

        public string AppPassword { get; set; } = string.Empty; // email application password
    }
}
