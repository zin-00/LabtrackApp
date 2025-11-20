using Microsoft.Win32;

namespace WinFormsApp1.Helper
{
    public static class RegistryHelper
    {
        public static void SetTaskManager(bool enable)
        {
            try
            {
                RegistryKey objRegistryKey = Registry.CurrentUser.CreateSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Policies\System");

                if (enable)
                {
                    if (objRegistryKey.GetValue("DisableTaskMgr") != null)
                    {
                        objRegistryKey.DeleteValue("DisableTaskMgr");
                    }
                }
                else
                {
                    objRegistryKey.SetValue("DisableTaskMgr", "1", RegistryValueKind.DWord);
                }

                objRegistryKey.Close();
            }
            catch
            {
                // Silent fail for registry operations
            }
        }
    }
}