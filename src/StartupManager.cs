using System;
using System.Diagnostics;
using System.IO;
using System.Security.Principal;
using System.Text;
using System.Xml;
using Microsoft.Win32;

namespace QuickIpSwitcher
{
    internal enum StartupMode
    {
        Disabled,
        Standard,
        Elevated
    }

    internal static class StartupManager
    {
        private const string RunKeyPath =
            @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string ValueName = "Quick IP Switcher";
        private const string TaskName = "Quick IP Switcher Administrator";

        public static bool IsEnabled()
        {
            return GetMode() != StartupMode.Disabled;
        }

        public static StartupMode GetMode()
        {
            if (ScheduledTaskExists())
            {
                return StartupMode.Elevated;
            }

            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKeyPath, false))
            {
                if (key == null)
                {
                    return StartupMode.Disabled;
                }

                string value = key.GetValue(ValueName) as string;
                return string.IsNullOrEmpty(value)
                    ? StartupMode.Disabled
                    : StartupMode.Standard;
            }
        }

        public static void SetEnabled(bool enabled)
        {
            SetEnabled(enabled, false);
        }

        public static void SetEnabled(bool enabled, bool elevated)
        {
            if (!enabled)
            {
                RemoveRunEntry();
                RemoveScheduledTask();
                return;
            }

            if (elevated)
            {
                RemoveRunEntry();
                RegisterElevatedTask();
            }
            else
            {
                RemoveScheduledTask();
                SetRunEntry();
            }
        }

        private static void SetRunEntry()
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RunKeyPath))
            {
                if (key == null)
                {
                    throw new InvalidOperationException(
                        Localization.T("startup_registry_failed"));
                }

                string command = "\"" + System.Windows.Forms.Application.ExecutablePath +
                    "\" --startup";
                key.SetValue(ValueName, command, RegistryValueKind.String);
            }
        }

        private static void RemoveRunEntry()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKeyPath, true))
            {
                if (key != null)
                {
                    key.DeleteValue(ValueName, false);
                }
            }
        }

        private static bool ScheduledTaskExists()
        {
            CommandResult result = RunScheduledTask(
                "/Query /TN \"" + TaskName + "\"");
            return result.ExitCode == 0;
        }

        private static void RemoveScheduledTask()
        {
            RunScheduledTask("/Delete /TN \"" + TaskName + "\" /F");
        }

        private static void RegisterElevatedTask()
        {
            string taskXml = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                ".startup-task.xml");
            try
            {
                WriteElevatedTaskXml(taskXml);
                CommandResult result = RunScheduledTask(
                    "/Create /TN \"" + TaskName + "\" /XML \"" + taskXml + "\" /F");
                if (result.ExitCode != 0)
                {
                    throw new InvalidOperationException(
                        Localization.T("startup_task_failed"));
                }
            }
            finally
            {
                try
                {
                    if (File.Exists(taskXml))
                    {
                        File.Delete(taskXml);
                    }
                }
                catch
                {
                }
            }
        }

        private static void WriteElevatedTaskXml(string path)
        {
            WindowsIdentity identity = WindowsIdentity.GetCurrent();
            string userSid = identity.User.Value;

            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Indent = true;
            settings.Encoding = Encoding.Unicode;
            using (XmlWriter writer = XmlWriter.Create(path, settings))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement(
                    "Task",
                    "http://schemas.microsoft.com/windows/2004/02/mit/task");
                writer.WriteAttributeString("version", "1.2");

                writer.WriteStartElement("RegistrationInfo");
                writer.WriteElementString(
                    "Description",
                    "Quick IP Switcher administrator auto-start");
                writer.WriteElementString("URI", "\\" + TaskName);
                writer.WriteEndElement();

                writer.WriteStartElement("Triggers");
                writer.WriteStartElement("LogonTrigger");
                writer.WriteElementString("Enabled", "true");
                writer.WriteElementString("UserId", userSid);
                writer.WriteEndElement();
                writer.WriteEndElement();

                writer.WriteStartElement("Principals");
                writer.WriteStartElement("Principal");
                writer.WriteAttributeString("id", "Author");
                writer.WriteElementString("UserId", userSid);
                writer.WriteElementString("LogonType", "InteractiveToken");
                writer.WriteElementString("RunLevel", "HighestAvailable");
                writer.WriteEndElement();
                writer.WriteEndElement();

                writer.WriteStartElement("Settings");
                writer.WriteElementString("MultipleInstancesPolicy", "IgnoreNew");
                writer.WriteElementString("DisallowStartIfOnBatteries", "false");
                writer.WriteElementString("StopIfGoingOnBatteries", "false");
                writer.WriteElementString("AllowHardTerminate", "true");
                writer.WriteElementString("StartWhenAvailable", "false");
                writer.WriteElementString("RunOnlyIfNetworkAvailable", "false");
                writer.WriteStartElement("IdleSettings");
                writer.WriteElementString("StopOnIdleEnd", "false");
                writer.WriteElementString("RestartOnIdle", "false");
                writer.WriteEndElement();
                writer.WriteElementString("AllowStartOnDemand", "true");
                writer.WriteElementString("Enabled", "true");
                writer.WriteElementString("Hidden", "false");
                writer.WriteElementString("RunOnlyIfIdle", "false");
                writer.WriteElementString("WakeToRun", "false");
                writer.WriteElementString("ExecutionTimeLimit", "PT0S");
                writer.WriteElementString("Priority", "7");
                writer.WriteEndElement();

                writer.WriteStartElement("Actions");
                writer.WriteAttributeString("Context", "Author");
                writer.WriteStartElement("Exec");
                writer.WriteElementString(
                    "Command",
                    System.Windows.Forms.Application.ExecutablePath);
                writer.WriteElementString("Arguments", "--startup");
                writer.WriteEndElement();
                writer.WriteEndElement();

                writer.WriteEndElement();
                writer.WriteEndDocument();
            }
        }

        private static CommandResult RunScheduledTask(string arguments)
        {
            CommandResult result = new CommandResult();
            try
            {
                ProcessStartInfo startInfo = new ProcessStartInfo();
                startInfo.FileName = Path.Combine(
                    Environment.SystemDirectory,
                    "schtasks.exe");
                startInfo.Arguments = arguments;
                startInfo.UseShellExecute = false;
                startInfo.CreateNoWindow = true;
                startInfo.RedirectStandardOutput = true;
                startInfo.RedirectStandardError = true;
                startInfo.StandardOutputEncoding = Encoding.UTF8;
                startInfo.StandardErrorEncoding = Encoding.UTF8;

                using (Process process = new Process())
                {
                    process.StartInfo = startInfo;
                    process.Start();
                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();
                    if (!process.WaitForExit(15000))
                    {
                        try
                        {
                            process.Kill();
                        }
                        catch
                        {
                        }
                        result.ExitCode = -1;
                        result.Output = Localization.T("startup_task_timeout");
                        return result;
                    }

                    result.ExitCode = process.ExitCode;
                    result.Output = (output + "\r\n" + error).Trim();
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.ExitCode = -1;
                result.Output = ex.Message;
                return result;
            }
        }

        private sealed class CommandResult
        {
            public int ExitCode { get; set; }
            public string Output { get; set; }
        }
    }
}
