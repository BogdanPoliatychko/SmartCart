namespace SmartCart.Models
{
    public class ImageUploadResponseModel
    {
        public string FileName { get; set; } = string.Empty; // uploaded image file name
        public string RelativePath { get; set; } = string.Empty; // uploaded image relative path
        public string Url { get; set; } = string.Empty; // uploaded image URL
    }
}
