using System.Reflection;
using System.Windows.Forms;

namespace SmartCart.Helpers
{
    public static class ControlDoubleBufferHelper
    {
        // enable double buffering for control to reduce flickering
        public static void EnableDoubleBuffering(Control control)
        {
            if (control == null)
                return;

            // get non-public DoubleBuffered property from Control
            PropertyInfo doubleBufferedProperty =
                typeof(Control).GetProperty( "DoubleBuffered",
                    BindingFlags.Instance | BindingFlags.NonPublic);

            // enable double buffering
            doubleBufferedProperty?.SetValue(control, true, null);
        }
    }
}
