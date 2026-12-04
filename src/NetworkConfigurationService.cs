using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Microsoft.Win32;

namespace QuickIpSwitcher
{
    internal sealed class AdapterDescriptor
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int InterfaceIndex { get; set; }

        public string DisplayName
        {
            get
            {
                if (string.IsNullOrEmpty(Description) ||
                    string.Equals(Name, Description, StringComparison.OrdinalIgnoreCase))
                {
                    return Name;
                }

                return Name + "  |  " + Description;
            }
        }

        public override string ToString()
        {
            return DisplayName;
        }
    }

    internal sealed class CurrentConfiguration
    {
        public bool UseAutomaticIp { get; set; }
        public string IpAddress { get; set; }
        public string SubnetMask { get; set; }
        public string DefaultGateway { get; set; }
        public bool UseAutomaticDns { get; set; }
        public string PreferredDns { get; set; }
        public string AlternateDns { get; set; }
        public bool ConfigureProxy { get; set; }
        public bool UseProxy { get; set; }
        public string ProxyAddress { get; set; }
        public string ProxyPort { get; set; }
    }

    internal sealed class ApplyResult
    {
        public ApplyResult()
        {
            Success = false;
            Message = string.Empty;
        }

        public bool Success { get; set; }
        public string Message { get; set; }
    }

    internal sealed class CommandResult
    {
        public bool Success { get; set; }
        public string Output { get; set; }
    }

    internal sealed class WmiNetworkState
    {
        public bool DhcpEnabled { get; set; }
        public string[] Addresses { get; set; }
        public string[] Masks { get; set; }
        public string[] Gateways { get; set; }
        public string[] DnsServers { get; set; }
    }

    internal static class NetworkConfigurationService
    {
        public static List<AdapterDescriptor> GetAdapters()
        {
            List<AdapterDescriptor> adapters = new List<AdapterDescriptor>();
            NetworkInterface[] interfaces = NetworkInterface.GetAllNetworkInterfaces();

            for (int i = 0; i < interfaces.Length; i++)
            {
                NetworkInterface networkInterface = interfaces[i];
                try
                {
                    if (networkInterface.NetworkInterfaceType == NetworkInterfaceType.Loopback ||
                        networkInterface.NetworkInterfaceType == NetworkInterfaceType.Tunnel ||
                        !networkInterface.Supports(NetworkInterfaceComponent.IPv4))
                    {
                        continue;
                    }

                    IPInterfaceProperties properties = networkInterface.GetIPProperties();
                    IPv4InterfaceProperties ipv4Properties = properties.GetIPv4Properties();
                    if (ipv4Properties == null)
                    {
                        continue;
                    }

                    AdapterDescriptor adapter = new AdapterDescriptor();
                    adapter.Id = networkInterface.Id;
                    adapter.Name = networkInterface.Name;
                    adapter.Description = networkInterface.Description;
                    adapter.InterfaceIndex = ipv4Properties.Index;
                    adapters.Add(adapter);
                }
                catch
                {
                    // Ignore pseudo adapters that do not expose IPv4 configuration.
                }
            }

            adapters.Sort(delegate(AdapterDescriptor left, AdapterDescriptor right)
            {
                return StringComparer.CurrentCultureIgnoreCase.Compare(
                    left.DisplayName,
                    right.DisplayName);
            });

            return adapters;
        }

        public static AdapterDescriptor FindAdapter(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return null;
            }

            List<AdapterDescriptor> adapters = GetAdapters();
            for (int i = 0; i < adapters.Count; i++)
            {
                if (string.Equals(adapters[i].Id, id, StringComparison.OrdinalIgnoreCase))
                {
                    return adapters[i];
                }
            }
            return null;
        }

        public static CurrentConfiguration ReadCurrent(AdapterDescriptor adapter)
        {
            if (adapter == null)
            {
                throw new ArgumentNullException("adapter");
            }

            CurrentConfiguration current = new CurrentConfiguration();
            current.IpAddress = string.Empty;
            current.SubnetMask = string.Empty;
            current.DefaultGateway = string.Empty;
            current.PreferredDns = string.Empty;
            current.AlternateDns = string.Empty;

            NetworkInterface networkInterface = FindNetworkInterface(adapter.Id);
            IPInterfaceProperties properties = null;
            if (networkInterface != null)
            {
                properties = networkInterface.GetIPProperties();
                foreach (UnicastIPAddressInformation address in properties.UnicastAddresses)
                {
                    if (address.Address.AddressFamily == AddressFamily.InterNetwork &&
                        !IPAddress.IsLoopback(address.Address))
                    {
                        current.IpAddress = address.Address.ToString();
                        break;
                    }
                }

                foreach (GatewayIPAddressInformation gateway in properties.GatewayAddresses)
                {
                    if (gateway.Address.AddressFamily == AddressFamily.InterNetwork)
                    {
                        current.DefaultGateway = gateway.Address.ToString();
                        break;
                    }
                }

                List<string> dnsAddresses = new List<string>();
                foreach (IPAddress dnsAddress in properties.DnsAddresses)
                {
                    if (dnsAddress.AddressFamily == AddressFamily.InterNetwork)
                    {
                        dnsAddresses.Add(dnsAddress.ToString());
                    }
                }
                if (dnsAddresses.Count > 0)
                {
                    current.PreferredDns = dnsAddresses[0];
                }
                if (dnsAddresses.Count > 1)
                {
                    current.AlternateDns = dnsAddresses[1];
                }

                current.UseAutomaticIp = properties.DhcpServerAddresses.Count > 0;
            }

            WmiNetworkState wmiState = TryGetWmiState(adapter.InterfaceIndex);
            if (wmiState != null)
            {
                current.UseAutomaticIp = wmiState.DhcpEnabled;

                if (!current.UseAutomaticIp && !string.IsNullOrEmpty(current.IpAddress))
                {
                    int addressIndex = IndexOfIgnoreCase(wmiState.Addresses, current.IpAddress);
                    if (addressIndex >= 0 &&
                        wmiState.Masks != null &&
                        addressIndex < wmiState.Masks.Length &&
                        IsValidIPv4(wmiState.Masks[addressIndex]))
                    {
                        current.SubnetMask = wmiState.Masks[addressIndex];
                    }
                }
            }
            current.UseAutomaticDns = IsDnsAutomaticallyAssigned(adapter);
            return current;
        }

        public static ApplyResult Apply(AdapterDescriptor adapter, NetworkProfile profile)
        {
            ApplyResult result = new ApplyResult();
            if (adapter == null)
            {
                result.Message = Localization.T("network_no_adapter");
                return result;
            }
            if (profile == null)
            {
                result.Message = Localization.T("network_no_profile");
                return result;
            }
            if (!profile.ConfigureIp && !profile.ConfigureDns)
            {
                result.Message = Localization.T("network_choose_one");
                return result;
            }
            if (adapter.Name.IndexOf('"') >= 0)
            {
                result.Message = Localization.T("network_quote_error");
                return result;
            }

            string adapterArgument = "name=\"" + adapter.Name + "\"";
            StringBuilder commandLog = new StringBuilder();
            WmiNetworkState initialState = TryGetWmiState(adapter.InterfaceIndex);

            if (profile.ConfigureIp)
            {
                CommandResult ipResult;
                if (IpConfigurationAlreadyMatches(profile, initialState))
                {
                    ipResult = new CommandResult();
                    ipResult.Success = true;
                    ipResult.Output = string.Empty;
                }
                else if (profile.UseAutomaticIp)
                {
                    ipResult = RunNetsh(
                        "interface ipv4 set address " + adapterArgument + " source=dhcp");
                }
                else
                {
                    string gatewayArgument = string.IsNullOrEmpty(profile.DefaultGateway)
                        ? " gateway=none"
                        : " gateway=" + profile.DefaultGateway + " gwmetric=1";
                    ipResult = RunNetsh(
                        "interface ipv4 set address " + adapterArgument +
                        " source=static address=" + profile.IpAddress +
                        " mask=" + profile.SubnetMask +
                        gatewayArgument);
                }

                if (!ipResult.Success &&
                    profile.UseAutomaticIp &&
                    IsDhcpAlreadyEnabledMessage(ipResult.Output))
                {
                    ipResult.Success = true;
                }

                AppendCommandOutput(commandLog, "IP", ipResult);
                if (!ipResult.Success)
                {
                    result.Message = builderFailureMessage(
                        Localization.T("section_ip"),
                        ipResult.Output);
                    return result;
                }
            }

            if (profile.ConfigureDns)
            {
                CommandResult dnsResult;
                if (DnsConfigurationAlreadyMatches(profile, initialState, adapter))
                {
                    dnsResult = new CommandResult();
                    dnsResult.Success = true;
                    dnsResult.Output = string.Empty;
                }
                else if (profile.UseAutomaticDns)
                {
                    dnsResult = SetAutomaticDns(adapter);
                }
                else
                {
                    dnsResult = RunNetsh(
                        "interface ipv4 set dnsservers " + adapterArgument +
                        " source=static address=" + profile.PreferredDns +
                        " register=primary validate=no");

                    if (dnsResult.Success && !string.IsNullOrEmpty(profile.AlternateDns))
                    {
                        CommandResult alternateResult = RunNetsh(
                            "interface ipv4 add dnsservers " + adapterArgument +
                            " address=" + profile.AlternateDns +
                            " index=2 validate=no");
                        AppendCommandOutput(commandLog, "DNS", alternateResult);
                        if (!alternateResult.Success)
                        {
                            dnsResult = alternateResult;
                        }
                    }
                }

                AppendCommandOutput(commandLog, "DNS", dnsResult);
                if (!dnsResult.Success)
                {
                    result.Message = builderFailureMessage(
                        Localization.T("section_dns"),
                        dnsResult.Output);
                    return result;
                }
            }

            string verificationMessage;
            bool verified = Verify(adapter, profile, out verificationMessage);
            if (verified)
            {
                result.Success = true;
                result.Message = Localization.T("network_verified");
            }
            else
            {
                result.Success = false;
                result.Message = verificationMessage;
                if (commandLog.Length > 0)
                {
                    result.Message += Localization.F(
                        "network_system_output",
                        commandLog.ToString().Trim());
                }
            }

            return result;
        }

        public static bool IsValidIPv4(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            string[] parts = value.Split('.');
            if (parts.Length != 4)
            {
                return false;
            }

            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Length < 1 || parts[i].Length > 3)
                {
                    return false;
                }

                for (int characterIndex = 0; characterIndex < parts[i].Length; characterIndex++)
                {
                    if (!char.IsDigit(parts[i][characterIndex]))
                    {
                        return false;
                    }
                }

                int octet;
                if (!int.TryParse(parts[i], NumberStyles.None, CultureInfo.InvariantCulture, out octet) ||
                    octet < 0 ||
                    octet > 255)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IpConfigurationAlreadyMatches(
            NetworkProfile profile,
            WmiNetworkState state)
        {
            if (state == null)
            {
                return false;
            }

            if (profile.UseAutomaticIp)
            {
                return state.DhcpEnabled;
            }
            if (state.DhcpEnabled)
            {
                return false;
            }

            int addressIndex = IndexOfIgnoreCase(state.Addresses, profile.IpAddress);
            if (addressIndex < 0 ||
                state.Masks == null ||
                addressIndex >= state.Masks.Length ||
                !string.Equals(
                    state.Masks[addressIndex],
                    profile.SubnetMask,
                    StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (string.IsNullOrEmpty(profile.DefaultGateway))
            {
                return state.Gateways == null || state.Gateways.Length == 0;
            }
            return IndexOfIgnoreCase(state.Gateways, profile.DefaultGateway) >= 0;
        }

        private static bool DnsConfigurationAlreadyMatches(
            NetworkProfile profile,
            WmiNetworkState state,
            AdapterDescriptor adapter)
        {
            if (state == null)
            {
                return false;
            }
            if (profile.UseAutomaticDns)
            {
                // A restricted/redirected registry view can hide the adapter
                // key. Never use that as proof that DNS is already automatic.
                return false;
            }

            string[] dnsServers = state.DnsServers ?? new string[0];
            int expectedCount = string.IsNullOrEmpty(profile.AlternateDns) ? 1 : 2;
            if (dnsServers.Length != expectedCount ||
                dnsServers.Length == 0 ||
                !string.Equals(
                    dnsServers[0],
                    profile.PreferredDns,
                    StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return expectedCount == 1 ||
                string.Equals(
                    dnsServers[1],
                    profile.AlternateDns,
                    StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsDhcpAlreadyEnabledMessage(string output)
        {
            if (string.IsNullOrEmpty(output))
            {
                return false;
            }

            return output.IndexOf("已在此接口上启用 DHCP", StringComparison.OrdinalIgnoreCase) >= 0 ||
                output.IndexOf("DHCP is already enabled", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static CommandResult SetAutomaticDns(
            AdapterDescriptor adapter)
        {
            CommandResult result = new CommandResult();
            string adapterIndexArgument = "name=" +
                adapter.InterfaceIndex.ToString(CultureInfo.InvariantCulture);

            // Remove the static NameServer override first. On some Windows
            // builds, WMI/netsh reports success without replacing this value.
            bool overrideCleared = ClearStaticDnsOverride(adapter);
            CommandResult modernDnsResult = RunModernDnsReset(adapter.InterfaceIndex);
            bool modernDnsSucceeded = modernDnsResult.Success;
            ClearStaticDnsOverride(adapter);
            result = RunNetsh(
                "interface ipv4 set dnsservers " + adapterIndexArgument + " source=dhcp");
            bool overrideRemovedAfterCommand = ClearStaticDnsOverride(adapter);
            if (!HasStaticDnsOverride(adapter) &&
                (modernDnsSucceeded ||
                 result.Success ||
                 (overrideCleared && overrideRemovedAfterCommand) ||
                 IsDhcpAlreadyEnabledMessage(result.Output)))
            {
                result.Success = true;
                return result;
            }

            if (TrySetAutomaticDnsViaWmi(adapter.InterfaceIndex))
            {
                ClearStaticDnsOverride(adapter);
                if (!HasStaticDnsOverride(adapter))
                {
                    result.Success = true;
                    result.Output = string.Empty;
                    return result;
                }
            }

            return result;
        }

        private static bool TrySetAutomaticDnsViaWmi(int interfaceIndex)
        {
            try
            {
                string query =
                    "SELECT * FROM Win32_NetworkAdapterConfiguration WHERE InterfaceIndex = " +
                    interfaceIndex.ToString(CultureInfo.InvariantCulture);
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(query))
                using (ManagementObjectCollection objects = searcher.Get())
                {
                    foreach (ManagementObject item in objects)
                    {
                        using (item)
                        {
                            ManagementBaseObject output = item.InvokeMethod(
                                "SetDNSServerSearchOrder",
                                null,
                                null);
                            uint returnCode = Convert.ToUInt32(
                                output["ReturnValue"],
                                CultureInfo.InvariantCulture);
                            return returnCode == 0 || returnCode == 1;
                        }
                    }
                }
            }
            catch
            {
            }
            return false;
        }

        private static bool ClearStaticDnsOverride(AdapterDescriptor adapter)
        {
            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(
                    GetTcpipInterfaceKeyPath(adapter.Id),
                    true))
                {
                    if (key == null)
                    {
                        return false;
                    }

                    key.SetValue(
                        "NameServer",
                        string.Empty,
                        RegistryValueKind.String);
                    key.Flush();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        private static bool HasStaticDnsOverride(AdapterDescriptor adapter)
        {
            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(
                    GetTcpipInterfaceKeyPath(adapter.Id),
                    false))
                {
                    if (key == null)
                    {
                        return false;
                    }

                    string nameServer = key.GetValue("NameServer") as string;
                    return !string.IsNullOrEmpty(nameServer);
                }
            }
            catch
            {
                return false;
            }
        }

        private static string GetTcpipInterfaceKeyPath(string adapterId)
        {
            string id = adapterId ?? string.Empty;
            if (id.StartsWith("{", StringComparison.Ordinal) &&
                id.EndsWith("}", StringComparison.Ordinal))
            {
                id = id.Substring(1, id.Length - 2);
            }
            return @"SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces\" + id;
        }

        private static bool Verify(
            AdapterDescriptor adapter,
            NetworkProfile profile,
            out string message)
        {
            string lastFailure = Localization.T("network_not_updated");
            WmiNetworkState latestState = null;

            // netsh can return before WMI has refreshed. Retry the actual
            // verification conditions instead of accepting the first snapshot.
            for (int attempt = 0; attempt < 8; attempt++)
            {
                latestState = TryGetWmiState(adapter.InterfaceIndex);
                if (latestState != null)
                {
                    EnrichStateFromNetworkInterface(adapter, latestState);
                    string verificationFailure;
                    if (StateMatchesProfile(
                        latestState,
                        profile,
                        adapter,
                        out verificationFailure))
                    {
                        message = Localization.T("network_verified");
                        return true;
                    }
                    lastFailure = verificationFailure;
                }

                if (attempt < 7)
                {
                    System.Threading.Thread.Sleep(700);
                }
            }

            if (latestState == null)
            {
                NetworkInterface networkInterface = FindNetworkInterface(adapter.Id);
                if (networkInterface == null)
                {
                    message = Localization.T("network_adapter_missing");
                    return false;
                }

                message = Localization.T("network_partial_readback");
                return true;
            }

            message = Localization.F("network_verify_failed", lastFailure);
            return false;
        }

        private static void EnrichStateFromNetworkInterface(
            AdapterDescriptor adapter,
            WmiNetworkState state)
        {
            try
            {
                NetworkInterface networkInterface = FindNetworkInterface(adapter.Id);
                if (networkInterface == null)
                {
                    return;
                }

                IPInterfaceProperties properties = networkInterface.GetIPProperties();
                List<string> dnsAddresses = new List<string>();
                for (int i = 0; i < properties.DnsAddresses.Count; i++)
                {
                    IPAddress address = properties.DnsAddresses[i];
                    if (address.AddressFamily == AddressFamily.InterNetwork)
                    {
                        dnsAddresses.Add(address.ToString());
                    }
                }
                state.DnsServers = MergeUnique(state.DnsServers, dnsAddresses.ToArray());

                List<string> gateways = new List<string>();
                for (int i = 0; i < properties.GatewayAddresses.Count; i++)
                {
                    IPAddress address = properties.GatewayAddresses[i].Address;
                    if (address.AddressFamily == AddressFamily.InterNetwork)
                    {
                        gateways.Add(address.ToString());
                    }
                }
                state.Gateways = MergeUnique(state.Gateways, gateways.ToArray());

                if (state.Addresses == null || state.Addresses.Length == 0)
                {
                    List<string> addresses = new List<string>();
                    for (int i = 0; i < properties.UnicastAddresses.Count; i++)
                    {
                        IPAddress address = properties.UnicastAddresses[i].Address;
                        if (address.AddressFamily == AddressFamily.InterNetwork)
                        {
                            addresses.Add(address.ToString());
                        }
                    }
                    state.Addresses = addresses.ToArray();
                }
            }
            catch
            {
                // WMI remains the primary source when the network interface API is unavailable.
            }
        }

        private static string[] MergeUnique(string[] first, string[] second)
        {
            List<string> merged = new List<string>();
            AddUniqueValues(merged, first);
            AddUniqueValues(merged, second);
            return merged.ToArray();
        }

        private static void AddUniqueValues(List<string> destination, string[] values)
        {
            if (values == null)
            {
                return;
            }

            for (int i = 0; i < values.Length; i++)
            {
                if (string.IsNullOrEmpty(values[i]))
                {
                    continue;
                }

                bool exists = false;
                for (int existingIndex = 0; existingIndex < destination.Count; existingIndex++)
                {
                    if (string.Equals(
                        destination[existingIndex],
                        values[i],
                        StringComparison.OrdinalIgnoreCase))
                    {
                        exists = true;
                        break;
                    }
                }
                if (!exists)
                {
                    destination.Add(values[i]);
                }
            }
        }

        private static bool StateMatchesProfile(
            WmiNetworkState state,
            NetworkProfile profile,
            AdapterDescriptor adapter,
            out string failure)
        {
            failure = string.Empty;

            if (profile.ConfigureIp)
            {
                if (profile.UseAutomaticIp)
                {
                    if (!state.DhcpEnabled)
                    {
                        failure = Localization.T("network_dhcp_pending");
                        return false;
                    }
                }
                else
                {
                    int addressIndex = IndexOfIgnoreCase(state.Addresses, profile.IpAddress);
                    if (addressIndex < 0)
                    {
                        failure = Localization.F(
                            "network_static_ip_missing",
                            profile.IpAddress);
                        return false;
                    }
                    if (state.Masks == null ||
                        addressIndex >= state.Masks.Length ||
                        !string.Equals(
                            state.Masks[addressIndex],
                            profile.SubnetMask,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        failure = Localization.F(
                            "network_mask_missing",
                            profile.SubnetMask);
                        return false;
                    }
                    if (!string.IsNullOrEmpty(profile.DefaultGateway) &&
                        IndexOfIgnoreCase(state.Gateways, profile.DefaultGateway) < 0)
                    {
                        failure = Localization.F(
                            "network_gateway_missing",
                            profile.DefaultGateway);
                        return false;
                    }
                }
            }

            if (profile.ConfigureDns &&
                profile.UseAutomaticDns &&
                HasStaticDnsOverride(adapter))
            {
                failure = Localization.T("network_auto_dns_still_static");
                return false;
            }

            if (profile.ConfigureDns &&
                !profile.UseAutomaticDns &&
                IndexOfIgnoreCase(state.DnsServers, profile.PreferredDns) < 0)
            {
                failure = Localization.F(
                    "network_preferred_dns_missing",
                    profile.PreferredDns);
                return false;
            }

            if (profile.ConfigureDns &&
                !profile.UseAutomaticDns &&
                !string.IsNullOrEmpty(profile.AlternateDns) &&
                IndexOfIgnoreCase(state.DnsServers, profile.AlternateDns) < 0)
            {
                failure = Localization.F(
                    "network_alternate_dns_missing",
                    profile.AlternateDns);
                return false;
            }

            return true;
        }

        private static WmiNetworkState TryGetWmiState(int interfaceIndex)
        {
            try
            {
                string query =
                    "SELECT IPAddress, IPSubnet, DefaultIPGateway, DNSServerSearchOrder, DHCPEnabled " +
                    "FROM Win32_NetworkAdapterConfiguration WHERE InterfaceIndex = " +
                    interfaceIndex.ToString(CultureInfo.InvariantCulture);

                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(query))
                using (ManagementObjectCollection objects = searcher.Get())
                {
                    foreach (ManagementObject item in objects)
                    {
                        using (item)
                        {
                            WmiNetworkState state = new WmiNetworkState();
                            state.DhcpEnabled = Convert.ToBoolean(
                                item["DHCPEnabled"],
                                CultureInfo.InvariantCulture);
                            state.Addresses = ToStringArray(item["IPAddress"]);
                            state.Masks = ToStringArray(item["IPSubnet"]);
                            state.Gateways = ToStringArray(item["DefaultIPGateway"]);
                            state.DnsServers = ToStringArray(item["DNSServerSearchOrder"]);
                            return state;
                        }
                    }
                }
            }
            catch
            {
                return null;
            }

            return null;
        }

        private static string[] ToStringArray(object value)
        {
            string[] values = value as string[];
            if (values != null)
            {
                return values;
            }

            string single = value as string;
            if (single != null)
            {
                return new string[] { single };
            }

            return new string[0];
        }

        private static CommandResult RunNetsh(string arguments)
        {
            return RunCommand(
                System.IO.Path.Combine(Environment.SystemDirectory, "netsh.exe"),
                arguments);
        }

        private static CommandResult RunModernDnsReset(int interfaceIndex)
        {
            Version osVersion = Environment.OSVersion.Version;
            if (osVersion.Major < 6 ||
                (osVersion.Major == 6 && osVersion.Minor < 2))
            {
                CommandResult unsupported = new CommandResult();
                unsupported.Success = false;
                unsupported.Output = string.Empty;
                return unsupported;
            }

            string powershellPath = System.IO.Path.Combine(
                Environment.SystemDirectory,
                @"WindowsPowerShell\v1.0\powershell.exe");
            string command =
                "Set-DnsClientServerAddress -InterfaceIndex " +
                interfaceIndex.ToString(CultureInfo.InvariantCulture) +
                " -ResetServerAddresses -ErrorAction Stop";
            string arguments = "-NoProfile -NonInteractive -ExecutionPolicy Bypass -Command \"" +
                command + "\"";
            return RunCommand(powershellPath, arguments);
        }

        private static CommandResult RunCommand(string fileName, string arguments)
        {
            CommandResult result = new CommandResult();
            try
            {
                ProcessStartInfo startInfo = new ProcessStartInfo();
                startInfo.FileName = fileName;
                startInfo.Arguments = arguments;
                startInfo.UseShellExecute = false;
                startInfo.CreateNoWindow = true;
                startInfo.RedirectStandardOutput = true;
                startInfo.RedirectStandardError = true;

                using (Process process = new Process())
                {
                    process.StartInfo = startInfo;
                    process.Start();

                    byte[] outputBytes = null;
                    byte[] errorBytes = null;
                    Stream outputStream = process.StandardOutput.BaseStream;
                    Stream errorStream = process.StandardError.BaseStream;

                    Thread outputThread = new Thread(delegate()
                    {
                        outputBytes = ReadStreamBytes(outputStream);
                    });
                    outputThread.IsBackground = true;
                    outputThread.Start();

                    Thread errorThread = new Thread(delegate()
                    {
                        errorBytes = ReadStreamBytes(errorStream);
                    });
                    errorThread.IsBackground = true;
                    errorThread.Start();

                    bool exited = process.WaitForExit(30000);
                    if (!exited)
                    {
                        try
                        {
                            process.Kill();
                        }
                        catch
                        {
                        }

                        result.Output = Localization.T("network_command_timeout");
                        return result;
                    }

                    outputThread.Join(3000);
                    errorThread.Join(3000);

                    string standardOutput = DecodeProcessOutput(outputBytes);
                    string standardError = DecodeProcessOutput(errorBytes);
                    result.Success = process.ExitCode == 0;
                    result.Output = CombineOutput(standardOutput, standardError);
                    if (!result.Success && string.IsNullOrEmpty(result.Output))
                    {
                        result.Output = Localization.F(
                            "network_return_code",
                            process.ExitCode);
                    }
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Output = ex.Message;
                return result;
            }
        }

        private static byte[] ReadStreamBytes(Stream stream)
        {
            try
            {
                using (MemoryStream memory = new MemoryStream())
                {
                    byte[] buffer = new byte[2048];
                    int count;
                    while ((count = stream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        memory.Write(buffer, 0, count);
                    }
                    return memory.ToArray();
                }
            }
            catch
            {
                return new byte[0];
            }
        }

        private static string DecodeProcessOutput(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
            {
                return string.Empty;
            }

            try
            {
                UTF8Encoding utf8 = new UTF8Encoding(false, true);
                return utf8.GetString(bytes).Trim('\uFEFF', '\0', '\r', '\n', ' ');
            }
            catch (DecoderFallbackException)
            {
                try
                {
                    Encoding nativeEncoding = Encoding.GetEncoding(
                        CultureInfo.CurrentCulture.TextInfo.OEMCodePage);
                    return nativeEncoding.GetString(bytes).Trim('\uFEFF', '\0', '\r', '\n', ' ');
                }
                catch
                {
                    return Encoding.Default.GetString(bytes).Trim('\uFEFF', '\0', '\r', '\n', ' ');
                }
            }
        }

        private static string CombineOutput(string output, string error)
        {
            string combined = (output ?? string.Empty).Trim();
            string errorText = (error ?? string.Empty).Trim();
            if (combined.Length == 0)
            {
                return errorText;
            }
            if (errorText.Length == 0)
            {
                return combined;
            }
            return combined + "\r\n" + errorText;
        }

        private static void AppendCommandOutput(
            StringBuilder commandLog,
            string section,
            CommandResult result)
        {
            if (string.IsNullOrEmpty(result.Output))
            {
                return;
            }

            if (commandLog.Length > 0)
            {
                commandLog.AppendLine();
            }
            commandLog.Append(section + ": " + result.Output);
        }

        private static string builderFailureMessage(string section, string output)
        {
            string message = Localization.F("network_command_failed", section);
            if (!string.IsNullOrEmpty(output))
            {
                message += Localization.F(
                    "network_system_output",
                    output.Trim());
            }
            return message;
        }

        private static NetworkInterface FindNetworkInterface(string id)
        {
            NetworkInterface[] interfaces = NetworkInterface.GetAllNetworkInterfaces();
            for (int i = 0; i < interfaces.Length; i++)
            {
                if (string.Equals(interfaces[i].Id, id, StringComparison.OrdinalIgnoreCase))
                {
                    return interfaces[i];
                }
            }
            return null;
        }

        private static int IndexOfIgnoreCase(string[] values, string expected)
        {
            if (values == null || string.IsNullOrEmpty(expected))
            {
                return -1;
            }

            for (int i = 0; i < values.Length; i++)
            {
                if (string.Equals(values[i], expected, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        }

        private static bool IsDnsAutomaticallyAssigned(AdapterDescriptor adapter)
        {
            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(
                    GetTcpipInterfaceKeyPath(adapter.Id),
                    false))
                {
                    if (key == null)
                    {
                        return true;
                    }

                    string staticDns = key.GetValue("NameServer") as string;
                    return string.IsNullOrEmpty(staticDns);
                }
            }
            catch
            {
                return false;
            }
        }

    }
}
