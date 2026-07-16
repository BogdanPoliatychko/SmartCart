using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartCart
{
    public partial class MainWindow
    {
        // save buttons for which animation is already running
        private readonly HashSet<Control> controlsWithRunningAnimation = new HashSet<Control>();

        // softly blink control color with smooth transition
        private async void SoftBlinkItem(Control control, Color blinkColor, Color normalColor,
            short countBlink, bool isBackColor)
        {
            const int fadeSteps = 8;
            const int stepDelayMilliseconds = 35;
            const int pauseAfterBlinkMilliseconds = 200;

            if (control == null || control.IsDisposed)
                return;

            // prevent starting new animation if this control is already blinking
            if (controlsWithRunningAnimation.Contains(control))
                return;

            // mark control as currently animated
            controlsWithRunningAnimation.Add(control);

            try
            {
                Color hoverColor = Color.SeaGreen;

                // repeat blink animation specified number of times
                for (int blinkIndex = 0; blinkIndex < countBlink; blinkIndex++)
                {
                    // fade from normal to blink color
                    for (int step = 0; step <= fadeSteps; step++)
                    {
                        if (control.IsDisposed)
                            return;

                        // calculate intermediate color between normal and blink color
                        Color targetColor = InterpolateColor(
                            normalColor, blinkColor, step / (double)fadeSteps
                        );

                        // apply calculated color with hover and active state support
                        SetControlColor(control, targetColor, hoverColor, isBackColor);

                        await Task.Delay(stepDelayMilliseconds);
                    }

                    // keep blink color visible for a short moment
                    await Task.Delay(pauseAfterBlinkMilliseconds);

                    // fade from blink color back to normal
                    for (int step = fadeSteps; step >= 0; step--)
                    {
                        if (control.IsDisposed)
                            return;

                        // calculate intermediate color between normal and blink color
                        Color targetColor = InterpolateColor(
                            normalColor, blinkColor, step / (double)fadeSteps);

                        // apply calculated color with hover and active state support
                        SetControlColor(control, targetColor, hoverColor, isBackColor);

                        await Task.Delay(stepDelayMilliseconds);
                    }
                }

                // restore normal color after animation ends
                if (!control.IsDisposed)
                    SetControlColor(control, normalColor, hoverColor, isBackColor);
            }
            finally
            {
                // remove control from running animations list
                controlsWithRunningAnimation.Remove(control);
            }
        }

        // smoothly interpolate between two colors
        private Color InterpolateColor(Color startColor, Color endColor, double progress)
        {
            progress = Math.Max(0, Math.Min(1, progress));

            int red = (int)(startColor.R + (endColor.R - startColor.R) * progress);
            int green = (int)(startColor.G + (endColor.G - startColor.G) * progress);
            int blue = (int)(startColor.B + (endColor.B - startColor.B) * progress);

            return Color.FromArgb(red, green, blue);
        }

        // set control color with active and hover state support
        private void SetControlColor(Control control, Color color, Color hoverColor, bool isBackColor)
        {
            Color activeColor = Color.SeaGreen;

            // keep active menu item highlighted
            if (isBackColor && currentMenuItem != null && ReferenceEquals(control, currentMenuItem))
            {
                control.BackColor = activeColor;
                return;
            }

            // use hover color if mouse is over control
            Color finalColor = IsMouseOverControl(control) ? hoverColor : color;

            // apply color to background or foreground
            if (isBackColor)
                control.BackColor = finalColor;
            else control.ForeColor = finalColor;
        }

        // check if mouse cursor is currently over specified control
        private bool IsMouseOverControl(Control control)
        {
            Point mousePosition = control.PointToClient(Cursor.Position);

            return control.ClientRectangle.Contains(mousePosition);
        }
    }
}
