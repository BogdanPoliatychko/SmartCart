using FontAwesome.Sharp;
using System;
using System.Collections.Generic;

namespace SmartCart.Helpers
{
    public static class IconButtonHelper
    {
        // apply icon size to all IconButton controls depending on screen DPI
        public static int ApplyAllIconsSize(IEnumerable<IconButton> iconButtons, int deviceDpi,
            int baseIconSize = 22, double multiplier = 1.0)
        {
            int iconSize = GetIconSizeByDpi(deviceDpi, baseIconSize);
            int finalIconSize = (int)Math.Round(iconSize * multiplier);

            foreach (IconButton iconButton in iconButtons)
                iconButton.IconSize = finalIconSize;

            return finalIconSize;
        }

        // apply icon size to IconButton control depending on screen DPI
        public static int ApplyIconSize(IconButton iconButton, int deviceDpi,
            int baseIconSize = 22, double multiplier = 1.0)
        {
            int iconSize = GetIconSizeByDpi(deviceDpi, baseIconSize);
            int finalIconSize = (int)Math.Round(iconSize * multiplier);

            iconButton.IconSize = finalIconSize;

            return finalIconSize;
        }

        // get icon size depending on screen DPI
        private static int GetIconSizeByDpi(int deviceDpi, int baseIconSize)
        {
            int offset = baseIconSize - 22;

            if (deviceDpi >= 96 && deviceDpi < 120)
                return 22 + offset;
            if (deviceDpi >= 120 && deviceDpi < 144)
                return 27 + offset;
            if (deviceDpi >= 144 && deviceDpi < 168)
                return 33 + offset;
            if (deviceDpi >= 168 && deviceDpi < 192)
                return 38 + offset;
            if (deviceDpi >= 192 && deviceDpi < 216)
                return 44 + offset;
            if (deviceDpi >= 216 && deviceDpi < 240)
                return 48 + offset;
            if (deviceDpi >= 240 && deviceDpi < 288)
                return 54 + offset;
            if (deviceDpi >= 288 && deviceDpi < 480)
                return 59 + offset;

            return 22 + offset;
        }
    }
}
