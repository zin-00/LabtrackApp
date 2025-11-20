using Microsoft.Win32.TaskScheduler;
using System;
using System.Security.Principal;

namespace WinFormsApp1.Helper
{
    public static class StartupHelper
    {
        public delegate void DebugMessageHandler(string message);
        public static event DebugMessageHandler OnDebugMessage;

        public static bool RegisterStartupWithTaskScheduler()
        {
            try
            {
                // Check if running with admin privileges
                WindowsIdentity identity = WindowsIdentity.GetCurrent();
                WindowsPrincipal principal = new WindowsPrincipal(identity);
                bool isAdmin = principal.IsInRole(WindowsBuiltInRole.Administrator);

                if (!isAdmin)
                {
                    OnDebugMessage?.Invoke("⚠️ WARNING: Not running as administrator. Startup registration may fail.");
                    OnDebugMessage?.Invoke("Please run the application as administrator to enable startup registration.");
                }

                string exePath = System.Windows.Forms.Application.ExecutablePath;
                OnDebugMessage?.Invoke($"Attempting to register startup: {exePath}");

                using (TaskService ts = new TaskService())
                {
                    // Remove old task if it exists
                    var existingTask = ts.FindTask("LabTrackClient");
                    if (existingTask != null)
                    {
                        OnDebugMessage?.Invoke("Removing existing LabTrackClient task...");
                        ts.RootFolder.DeleteTask("LabTrackClient", false);
                    }

                    // Create a new task
                    TaskDefinition td = ts.NewTask();
                    td.RegistrationInfo.Description = "LabTrack Client - Auto start on login";
                    td.RegistrationInfo.Author = "LabTrack";

                    // Trigger: At logon for current user
                    string currentUser = WindowsIdentity.GetCurrent().Name;
                    td.Triggers.Add(new LogonTrigger { UserId = currentUser });
                    OnDebugMessage?.Invoke($"Set logon trigger for user: {currentUser}");

                    // Action: Run the app
                    td.Actions.Add(new ExecAction(exePath, null, null));

                    // Settings
                    td.Settings.DisallowStartIfOnBatteries = false;
                    td.Settings.StopIfGoingOnBatteries = false;
                    td.Settings.AllowHardTerminate = true;
                    td.Settings.RunOnlyIfNetworkAvailable = false; // Allow startup even without network
                    td.Principal.RunLevel = TaskRunLevel.Highest; // Run with admin rights
                    td.Principal.DisplayName = "LabTrack Client";

                    // Register the task
                    ts.RootFolder.RegisterTaskDefinition("LabTrackClient", td);
                    OnDebugMessage?.Invoke("✅ LabTrackClient startup task registered successfully!");

                    // Verify the task was created
                    var verifyTask = ts.FindTask("LabTrackClient");
                    if (verifyTask != null)
                    {
                        OnDebugMessage?.Invoke("✅ Startup task verification: SUCCESS");
                        return true;
                    }
                    else
                    {
                        OnDebugMessage?.Invoke("❌ Startup task verification: FAILED - Task not found after creation");
                        return false;
                    }
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                OnDebugMessage?.Invoke($"❌ Access Denied: {ex.Message}");
                OnDebugMessage?.Invoke("Please run the application as administrator to register startup.");
                return false;
            }
            catch (Exception ex)
            {
                OnDebugMessage?.Invoke($"❌ Startup registration error: {ex.Message}");
                OnDebugMessage?.Invoke($"Exception type: {ex.GetType().Name}");
                return false;
            }
        }
    }
}