using System;
using System.Runtime.InteropServices;

namespace WinFormsApp1.Helper
{
    public static class KeyboardHelper
    {
        [DllImport("user32.dll")]
        private static extern bool BlockInput(bool fBlock);

        /// <summary>
        /// Disable keyboard and mouse input globally
        /// </summary>
        public static bool DisableInput()
        {
            try
            {
                return BlockInput(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error disabling input: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Enable keyboard and mouse input globally
        /// </summary>
        public static bool EnableInput()
        {
            try
            {
                return BlockInput(false);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error enabling input: {ex.Message}");
                return false;
            }
        }
    }
}
