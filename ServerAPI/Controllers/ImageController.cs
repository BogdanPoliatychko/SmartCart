using Microsoft.AspNetCore.Mvc;
using ServerAPI.Models;

namespace ServerAPI.Controllers
{
    [ApiController]
    [Route("api/images")]
    public class ImageController(IWebHostEnvironment webHostEnvironment,
        ILogger<ImageController> logger) : ControllerBase
    {
        private readonly IWebHostEnvironment webHostEnvironment = webHostEnvironment; // web host environment
        private readonly ILogger<ImageController> logger = logger; // image controller logger

        private const long MaxImageSize = 5 * 1024 * 1024; // maximum image size in bytes

        // allowed image file extensions
        private static readonly HashSet<string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };
        // allowed image upload types
        private static readonly HashSet<string> AllowedImageTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "products", "markets", "profiles"
        };

        // upload image to server
        [HttpPost("upload/{imageType}")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(MaxImageSize)]
        public async Task<ActionResult<ImageUploadResponseModel>> UploadImage(string imageType, IFormFile image)
        {
            if (!AllowedImageTypes.Contains(imageType))
                return BadRequest("Invalid image type. Allowed values: products, markets, profiles.");

            if (image == null || image.Length == 0)
                return BadRequest("Image file is required.");

            if (image.Length > MaxImageSize)
                return BadRequest("Image size must be less than 5 MB.");

            // get uploaded image extension
            string extension = Path.GetExtension(image.FileName);

            if (!AllowedImageExtensions.Contains(extension))
                return BadRequest("Invalid image format. Allowed formats: jpg, jpeg, png, webp.");

            if (!string.IsNullOrWhiteSpace(image.ContentType) &&
                !image.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                return BadRequest("Uploaded file must be an image.");

            // get wwwroot directory path
            string webRootPath = webHostEnvironment.WebRootPath;

            // use wwwroot inside content root if web root path is missing
            if (string.IsNullOrWhiteSpace(webRootPath))
                webRootPath = Path.Combine(webHostEnvironment.ContentRootPath, "wwwroot");

            string uploadDirectory = Path.Combine(webRootPath, "uploads", imageType);

            // create upload directory if it does not exist
            Directory.CreateDirectory(uploadDirectory);

            string fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";

            string filePath = Path.Combine(uploadDirectory, fileName);

            // create image file on server
            await using FileStream fileStream = System.IO.File.Create(filePath);

            // copy uploaded image to server file
            await image.CopyToAsync(fileStream);

            // create relative image path
            string relativePath = $"uploads/{imageType}/{fileName}";

            // create full image URL
            string imageUrl = $"{Request.Scheme}://{Request.Host}/{relativePath}";

            logger.LogInformation(
                "Image uploaded. Type: {ImageType}, FileName: {FileName}, Size: {ImageSize} bytes.\n",
                imageType, fileName, image.Length);

            // return uploaded image response
            return Ok(new ImageUploadResponseModel
            {
                FileName = fileName,
                RelativePath = relativePath,
                Url = imageUrl
            });
        }
    }
}
