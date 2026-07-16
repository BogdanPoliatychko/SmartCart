using Newtonsoft.Json;
using SmartCart.Models;
using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace SmartCart.Helpers
{
    public static class ServerImageUploadHelper
    {
        private static readonly HttpClient httpClient = new HttpClient();

        // upload image to ServerAPI
        public static async Task<ImageUploadResponseModel> UploadImageAsync(string imageType, string imageFilePath)
        {
            if (string.IsNullOrWhiteSpace(imageFilePath))
                throw new ArgumentException("Image file path is empty.", nameof(imageFilePath));

            if (!File.Exists(imageFilePath))
                throw new FileNotFoundException("Image file was not found.", imageFilePath);

            using MultipartFormDataContent formData = new MultipartFormDataContent();
            using FileStream fileStream = File.OpenRead(imageFilePath);
            using StreamContent imageContent = new StreamContent(fileStream);

            // set image content type
            imageContent.Headers.ContentType = new MediaTypeHeaderValue(GetImageMimeType(imageFilePath));

            // add image file to form data
            formData.Add(imageContent, "image", Path.GetFileName(imageFilePath));

            // send POST request to image upload endpoint
            HttpResponseMessage response = await httpClient.PostAsync(ApiRoutes.ImageUpload(imageType), formData);

            string responseJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(responseJson);

            // deserialize image upload response
            ImageUploadResponseModel uploadResponse =
                JsonConvert.DeserializeObject<ImageUploadResponseModel>(responseJson);

            return uploadResponse;
        }

        // get MIME type by file extension
        private static string GetImageMimeType(string filePath)
        {
            // get file extension
            string extension = Path.GetExtension(filePath).ToLowerInvariant();

            // return MIME type by extension
            switch (extension)
            {
                case ".jpg":
                case ".jpeg":
                    return "image/jpeg";

                case ".png":
                    return "image/png";

                case ".webp":
                    return "image/webp";

                default:
                    return "application/octet-stream";
            }
        }
    }
}
