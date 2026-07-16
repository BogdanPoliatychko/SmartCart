using System.Collections.Generic;
using System.Windows.Forms;

namespace SmartCart.Helpers
{
    public static class ControlHelper
    {
        // find all controls of specified type
        public static List<T> FindControlsOfType<T>(Control.ControlCollection controls,
            params string[] excludedControlNames) where T : Control
        {
            List<T> foundControls = new List<T>();

            // check all controls in collection
            foreach (Control control in controls)
            {
                if (excludedControlNames != null &&
                    System.Array.Exists(excludedControlNames, name => name == control.Name))
                    continue;

                // add control if it has specified type
                if (control is T typedControl)
                    foundControls.Add(typedControl);

                // search child controls recursively
                if (control.Controls.Count > 0)
                    foundControls.AddRange(FindControlsOfType<T>(
                        control.Controls, excludedControlNames));
            }

            return foundControls;
        }
    }
}
