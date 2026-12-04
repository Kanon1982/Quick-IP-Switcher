using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace QuickIpSwitcher
{
    internal static class ProxyConfigurationService
    {
        private const string InternetSettingsKey =
            @"Software\Microsoft\Windows\CurrentVersion\Internet Settings";
        private const int InternetOptionRefresh = 37;
        private const int InternetOptionSettingsChanged = 39;

        [DllImport("wininet.dll", SetLastError = true)]
        private static extern bool InternetSetOption(
            IntPtr internet,
            int option,
            IntPtr buffer,
            int bufferLength);

        public static ApplyResult Apply(NetworkProfile profile)
        {
            ApplyResult result = new ApplyResult();
            if (profile == null || !profile.ConfigureProxy)
            {
                result.Success = true;
                result.Message = string.Empty;
                return result;
            }

            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(InternetSettingsKey))
                {
                    if (key == null)
                    {
                        result.Message = Localization.T("proxy_registry_failed");
                        return result;
                    }

                    key.SetValue(
                        "ProxyEnable",
                        profile.UseProxy ? 1 : 0,
                        RegistryValueKind.DWord);
                    if (profile.UseProxy)
                    {
                        key.SetValue(
                            "ProxyServer",
                            profile.ProxyAddress.Trim() + ":" +
                                profile.ProxyPort.Trim(),
                            RegistryValueKind.String);
                    }
                    key.Flush();
                }

                RefreshInternetSettings();

                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(
                    InternetSettingsKey,
                    false))
                {
                    int enabled = key == null
                        ? -1
                        : Convert.ToInt32(
                            key.GetValue("ProxyEnable", 0),
                            CultureInfo.InvariantCulture);
                    bool expected = profile.UseProxy;
                    if ((expected && enabled != 1) || (!expected && enabled != 0))
                    {
                        result.Message = Localization.T("proxy_verify_failed");
                        return result;
                    }

                    if (expected)
                    {
                        string server = key == null
                            ? string.Empty
                            : Convert.ToString(
                                key.GetValue("ProxyServer", string.Empty),
                                CultureInfo.InvariantCulture);
                        if (server.IndexOf(
                            profile.ProxyAddress.Trim() + ":" +
                                profile.ProxyPort.Trim(),
                            StringComparison.OrdinalIgnoreCase) < 0)
                        {
                            result.Message = Localization.T("proxy_verify_failed");
                            return result;
                        }
                    }
                }

                result.Success = true;
                result.Message = Localization.T("proxy_apply_success");
                return result;
            }
            catch (Exception ex)
            {
                result.Message = Localization.F("proxy_apply_failed", ex.Message);
                return result;
            }
        }

        public static CurrentConfiguration ReadCurrent()
        {
            CurrentConfiguration current = new CurrentConfiguration();
            current.ConfigureProxy = true;
            current.UseProxy = false;
            current.ProxyAddress = string.Empty;
            current.ProxyPort = string.Empty;

            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(
                    InternetSettingsKey,
                    false))
                {
                    if (key == null)
                    {
                        return current;
                    }

                    current.UseProxy = Convert.ToInt32(
                        key.GetValue("ProxyEnable", 0),
                        CultureInfo.InvariantCulture) == 1;
                    string proxyServer = Convert.ToString(
                        key.GetValue("ProxyServer", string.Empty),
                        CultureInfo.InvariantCulture);
                    ParseProxyServer(proxyServer, current);
                }
            }
            catch
            {
            }
            return current;
        }

        private static void ParseProxyServer(
            string proxyServer,
            CurrentConfiguration current)
        {
            string value = (proxyServer ?? string.Empty).Trim();
            if (value.Length == 0)
            {
                return;
            }

            if (value.IndexOf('=') >= 0)
            {
                string[] entries = value.Split(';');
                string selected = string.Empty;
                for (int i = 0; i < entries.Length; i++)
                {
                    int separator = entries[i].IndexOf('=');
                    if (separator <= 0)
                    {
                        continue;
                    }
                    string scheme = entries[i].Substring(0, separator).Trim();
                    if (string.Equals(scheme, "http", StringComparison.OrdinalIgnoreCase))
                    {
                        selected = entries[i].Substring(separator + 1).Trim();
                        break;
                    }
                    if (selected.Length == 0)
                    {
                        selected = entries[i].Substring(separator + 1).Trim();
                    }
                }
                value = selected;
            }

            if (value.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
            {
                value = value.Substring(7);
            }
            int colon = value.LastIndexOf(':');
            if (colon > 0 && colon < value.Length - 1)
            {
                current.ProxyAddress = value.Substring(0, colon).Trim();
                current.ProxyPort = value.Substring(colon + 1).Trim();
            }
            else
            {
                current.ProxyAddress = value;
                current.ProxyPort = "8080";
            }
        }

        private static void RefreshInternetSettings()
        {
            InternetSetOption(
                IntPtr.Zero,
                InternetOptionSettingsChanged,
                IntPtr.Zero,
                0);
            InternetSetOption(
                IntPtr.Zero,
                InternetOptionRefresh,
                IntPtr.Zero,
                0);
        }
    }
}
