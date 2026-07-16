using System.Drawing;

namespace SmartCart.Helpers
{
    public static class ImageHelper
    {
        // clone resource image to avoid sharing/disposal problems
        private static Image CloneResourceImage(Image resourceImage)
        {
            if (resourceImage == null)
                return null;

            return new Bitmap(resourceImage);
        }

        // load product image fallback from resources
        public static Image LoadProductImage() => LoadDefaultProductImage();

        // load market image fallback from resources
        public static Image LoadMarketImage() => LoadDefaultMarketImage();

        // load profile picture fallback from resources
        public static Image LoadProfilePicture() => LoadDefaultProfilePicture();

        // load default product image from resources
        public static Image LoadDefaultProductImage() =>
            CloneResourceImage(Properties.Resources.NoImageAvailable_Product);

        // load default market image from resources
        public static Image LoadDefaultMarketImage() =>
            CloneResourceImage(Properties.Resources.NoImageAvailable_Market);

        // load default profile picture from resources
        public static Image LoadDefaultProfilePicture() =>
            CloneResourceImage(Properties.Resources.NoImageAvailable_ProfilePicture);
    }
}
