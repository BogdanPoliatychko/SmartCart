using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace SmartCart.Helpers
{
    public static class ServerImageHelper
    {
        private static readonly HttpClient httpClient = new HttpClient(); // shared HTTP client

        private static readonly Dictionary<string, byte[]> imageBytesCache =
            new Dictionary<string, byte[]>(); // cached server image bytes by URL

        // check whether image path points to server upload
        public static bool IsServerImagePath(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return false;

            return imagePath.StartsWith("uploads/", StringComparison.OrdinalIgnoreCase) ||
                   imagePath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                   imagePath.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
        }

        // convert relative uploads path to full server URL
        public static string GetServerImageUrl(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return string.Empty;

            // return original path if it is already full URL
            if (imagePath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                imagePath.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return imagePath;

            // convert relative server image path to full URL
            return ApiRoutes.ServerImage(imagePath);
        }

        // load image from server
        public static async Task<Image> LoadServerImageAsync(string imagePath)
        {
            // get full server image URL
            string imageUrl = GetServerImageUrl(imagePath);

            if (string.IsNullOrWhiteSpace(imageUrl))
                return null;

            byte[] imageBytes;

            // try to get image bytes from cache
            lock (imageBytesCache)
                imageBytesCache.TryGetValue(imageUrl, out imageBytes);

            if (imageBytes == null)
            {
                // download image bytes from server
                imageBytes = await httpClient.GetByteArrayAsync(imageUrl);

                // add image bytes to cache
                lock (imageBytesCache)
                    if (!imageBytesCache.ContainsKey(imageUrl))
                        imageBytesCache.Add(imageUrl, imageBytes);
            }

            // create image from cached bytes
            using MemoryStream memoryStream = new MemoryStream(imageBytes);
            using Image image = Image.FromStream(memoryStream);

            // return bitmap copy that does not depend on memory stream
            return new Bitmap(image);
        }

        // clear image cache if needed
        public static void ClearCache()
        {
            lock (imageBytesCache)
                imageBytesCache.Clear();
        }
    }
}
