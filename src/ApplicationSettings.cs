using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace QuickIpSwitcher
{
    internal sealed class NetworkProfile
    {
        public NetworkProfile()
        {
            ConfigureIp = true;
            UseAutomaticIp = true;
            IpAddress = string.Empty;
            SubnetMask = string.Empty;
            DefaultGateway = string.Empty;

            ConfigureDns = true;
            UseAutomaticDns = true;
            PreferredDns = string.Empty;
            AlternateDns = string.Empty;

            ConfigureProxy = true;
            UseProxy = false;
            ProxyAddress = string.Empty;
            ProxyPort = string.Empty;
        }

        public bool ConfigureIp { get; set; }
        public bool UseAutomaticIp { get; set; }
        public string IpAddress { get; set; }
        public string SubnetMask { get; set; }
        public string DefaultGateway { get; set; }

        public bool ConfigureDns { get; set; }
        public bool UseAutomaticDns { get; set; }
        public string PreferredDns { get; set; }
        public string AlternateDns { get; set; }
        public bool ConfigureProxy { get; set; }
        public bool UseProxy { get; set; }
        public string ProxyAddress { get; set; }
        public string ProxyPort { get; set; }

        public NetworkProfile Clone()
        {
            NetworkProfile copy = new NetworkProfile();
            copy.ConfigureIp = ConfigureIp;
            copy.UseAutomaticIp = UseAutomaticIp;
            copy.IpAddress = IpAddress;
            copy.SubnetMask = SubnetMask;
            copy.DefaultGateway = DefaultGateway;
            copy.ConfigureDns = ConfigureDns;
            copy.UseAutomaticDns = UseAutomaticDns;
            copy.PreferredDns = PreferredDns;
            copy.AlternateDns = AlternateDns;
            copy.ConfigureProxy = ConfigureProxy;
            copy.UseProxy = UseProxy;
            copy.ProxyAddress = ProxyAddress;
            copy.ProxyPort = ProxyPort;
            return copy;
        }
    }

    internal sealed class ProfileSet
    {
        public ProfileSet(string name)
        {
            Name = name;
            SelectedAdapterId = string.Empty;
            Profile = new NetworkProfile();
        }

        public string Name { get; set; }
        public string SelectedAdapterId { get; set; }
        public NetworkProfile Profile { get; set; }
    }

    internal sealed class ApplicationSettings
    {
        public const int MaximumSets = 30;

        public ApplicationSettings()
        {
            Sets = new List<ProfileSet>();
            SelectedAdapterId = string.Empty;
            SelectedSetIndex = 0;
            AutoCloseActivation = true;
            AskBeforeLoadCurrent = true;
            AskBeforeExit = true;
            Language = Localization.English;
            CloseToTray = true;
        }

        public string SelectedAdapterId { get; set; }
        public int SelectedSetIndex { get; set; }
        public bool AutoCloseActivation { get; set; }
        public bool AskBeforeLoadCurrent { get; set; }
        public bool AskBeforeExit { get; set; }
        public string Language { get; set; }
        public bool CloseToTray { get; set; }
        public List<ProfileSet> Sets { get; private set; }

        public static ApplicationSettings CreateDefault()
        {
            ApplicationSettings settings = new ApplicationSettings();
            for (int i = 1; i <= 5; i++)
            {
                settings.Sets.Add(new ProfileSet("SET" + i.ToString(CultureInfo.InvariantCulture)));
            }
            return settings;
        }
    }

    internal static class SettingsStore
    {
        public static string DataDirectory
        {
            get
            {
                return Path.GetFullPath(AppDomain.CurrentDomain.BaseDirectory)
                    .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            }
        }

        public static string SettingsFilePath
        {
            get { return Path.Combine(DataDirectory, "settings.xml"); }
        }

        public static ApplicationSettings Load()
        {
            try
            {
#if !UI_SMOKE_TEST
                TryMigrateLegacySettings();
#endif
                if (!File.Exists(SettingsFilePath))
                {
                    return ApplicationSettings.CreateDefault();
                }

                XmlDocument document = new XmlDocument();
                document.Load(SettingsFilePath);

                XmlElement root = document.DocumentElement;
                if (root == null || root.Name != "quickIpSwitcher")
                {
                    return ApplicationSettings.CreateDefault();
                }

                ApplicationSettings settings = new ApplicationSettings();
                settings.SelectedAdapterId = root.GetAttribute("selectedAdapterId");
                int configVersion;
                if (!int.TryParse(
                    root.GetAttribute("version"),
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out configVersion))
                {
                    configVersion = 1;
                }

                XmlElement optionsElement =
                    document.SelectSingleNode("/quickIpSwitcher/options") as XmlElement;
                if (optionsElement != null)
                {
                    settings.AutoCloseActivation = ReadBoolean(
                        optionsElement.GetAttribute("autoCloseActivation"),
                        true);
                    settings.AskBeforeLoadCurrent = ReadBoolean(
                        optionsElement.GetAttribute("askBeforeLoadCurrent"),
                        true);
                    settings.AskBeforeExit = ReadBoolean(
                        optionsElement.GetAttribute("askBeforeExit"),
                        true);
                    settings.Language = Localization.NormalizeLanguage(
                        optionsElement.GetAttribute("language"));
                    settings.CloseToTray = ReadBoolean(
                        optionsElement.GetAttribute("closeToTray"),
                        true);
                }

                int selectedIndex;
                if (!int.TryParse(
                    root.GetAttribute("selectedSetIndex"),
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out selectedIndex))
                {
                    selectedIndex = 0;
                }
                settings.SelectedSetIndex = selectedIndex;

                XmlNodeList setNodes = document.SelectNodes("/quickIpSwitcher/sets/set");
                if (setNodes != null)
                {
                    foreach (XmlNode node in setNodes)
                    {
                        if (settings.Sets.Count >= ApplicationSettings.MaximumSets)
                        {
                            break;
                        }

                        XmlElement setElement = node as XmlElement;
                        if (setElement == null)
                        {
                            continue;
                        }

                        string name = setElement.GetAttribute("name");
                        if (string.IsNullOrEmpty(name))
                        {
                            name = "SET" + (settings.Sets.Count + 1).ToString(CultureInfo.InvariantCulture);
                        }

                        ProfileSet set = new ProfileSet(name);
                        set.SelectedAdapterId = setElement.GetAttribute("adapterId");
                        if (string.IsNullOrEmpty(set.SelectedAdapterId))
                        {
                            set.SelectedAdapterId = settings.SelectedAdapterId;
                        }
                        ReadProfile(setElement, set.Profile);
                        if (configVersion < 2 &&
                            set.Profile.UseAutomaticIp &&
                            string.Equals(
                                set.Profile.SubnetMask,
                                "255.255.255.0",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            set.Profile.SubnetMask = string.Empty;
                        }
                        settings.Sets.Add(set);
                    }
                }

                if (settings.Sets.Count == 0)
                {
                    settings.Sets.Add(new ProfileSet("SET1"));
                }

                if (settings.SelectedSetIndex < 0 ||
                    settings.SelectedSetIndex >= settings.Sets.Count)
                {
                    settings.SelectedSetIndex = 0;
                }

                return settings;
            }
            catch
            {
                TryPreserveUnreadableSettings();
                return ApplicationSettings.CreateDefault();
            }
        }

        public static void Save(ApplicationSettings settings)
        {
            if (settings == null || settings.Sets.Count == 0)
            {
                return;
            }

            Directory.CreateDirectory(DataDirectory);
            string temporaryPath = SettingsFilePath + ".tmp";

            XmlWriterSettings writerSettings = new XmlWriterSettings();
            writerSettings.Indent = true;
            writerSettings.Encoding = new UTF8Encoding(false);

            using (XmlWriter writer = XmlWriter.Create(temporaryPath, writerSettings))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("quickIpSwitcher");
                writer.WriteAttributeString("version", "4");
                writer.WriteAttributeString("selectedAdapterId", settings.SelectedAdapterId ?? string.Empty);
                writer.WriteAttributeString(
                    "selectedSetIndex",
                    settings.SelectedSetIndex.ToString(CultureInfo.InvariantCulture));

                writer.WriteStartElement("options");
                writer.WriteAttributeString(
                    "autoCloseActivation",
                    ToInvariant(settings.AutoCloseActivation));
                writer.WriteAttributeString(
                    "askBeforeLoadCurrent",
                    ToInvariant(settings.AskBeforeLoadCurrent));
                writer.WriteAttributeString(
                    "askBeforeExit",
                    ToInvariant(settings.AskBeforeExit));
                writer.WriteAttributeString(
                    "language",
                    Localization.NormalizeLanguage(settings.Language));
                writer.WriteAttributeString(
                    "closeToTray",
                    ToInvariant(settings.CloseToTray));
                writer.WriteEndElement();

                writer.WriteStartElement("sets");
                for (int i = 0;
                    i < settings.Sets.Count && i < ApplicationSettings.MaximumSets;
                    i++)
                {
                    ProfileSet set = settings.Sets[i];
                    writer.WriteStartElement("set");
                    writer.WriteAttributeString("name", set.Name ?? ("SET" + (i + 1)));
                    writer.WriteAttributeString(
                        "adapterId",
                        set.SelectedAdapterId ?? string.Empty);

                    writer.WriteStartElement("ip");
                    writer.WriteAttributeString("configure", ToInvariant(set.Profile.ConfigureIp));
                    writer.WriteAttributeString("mode", set.Profile.UseAutomaticIp ? "dhcp" : "static");
                    writer.WriteElementString("address", set.Profile.IpAddress ?? string.Empty);
                    writer.WriteElementString("subnetMask", set.Profile.SubnetMask ?? string.Empty);
                    writer.WriteElementString("gateway", set.Profile.DefaultGateway ?? string.Empty);
                    writer.WriteEndElement();

                    writer.WriteStartElement("dns");
                    writer.WriteAttributeString("configure", ToInvariant(set.Profile.ConfigureDns));
                    writer.WriteAttributeString("mode", set.Profile.UseAutomaticDns ? "dhcp" : "static");
                    writer.WriteElementString("preferred", set.Profile.PreferredDns ?? string.Empty);
                    writer.WriteElementString("alternate", set.Profile.AlternateDns ?? string.Empty);
                    writer.WriteEndElement();

                    writer.WriteStartElement("proxy");
                    writer.WriteAttributeString("configure", ToInvariant(set.Profile.ConfigureProxy));
                    writer.WriteAttributeString("enabled", ToInvariant(set.Profile.UseProxy));
                    writer.WriteElementString("address", set.Profile.ProxyAddress ?? string.Empty);
                    writer.WriteElementString("port", set.Profile.ProxyPort ?? string.Empty);
                    writer.WriteEndElement();

                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
                writer.WriteEndElement();
                writer.WriteEndDocument();
            }

            if (File.Exists(SettingsFilePath))
            {
                try
                {
                    File.Replace(temporaryPath, SettingsFilePath, null);
                }
                catch
                {
                    File.Copy(temporaryPath, SettingsFilePath, true);
                    File.Delete(temporaryPath);
                }
            }
            else
            {
                File.Move(temporaryPath, SettingsFilePath);
            }
        }

        private static void ReadProfile(XmlElement setElement, NetworkProfile profile)
        {
            XmlElement ipElement = setElement.SelectSingleNode("ip") as XmlElement;
            if (ipElement != null)
            {
                profile.ConfigureIp = ReadBoolean(ipElement.GetAttribute("configure"), true);
                profile.UseAutomaticIp = !string.Equals(
                    ipElement.GetAttribute("mode"),
                    "static",
                    StringComparison.OrdinalIgnoreCase);
                profile.IpAddress = ReadElement(ipElement, "address");
                profile.SubnetMask = ReadElement(ipElement, "subnetMask");
                profile.DefaultGateway = ReadElement(ipElement, "gateway");
            }

            XmlElement dnsElement = setElement.SelectSingleNode("dns") as XmlElement;
            if (dnsElement != null)
            {
                profile.ConfigureDns = ReadBoolean(dnsElement.GetAttribute("configure"), true);
                profile.UseAutomaticDns = !string.Equals(
                    dnsElement.GetAttribute("mode"),
                    "static",
                    StringComparison.OrdinalIgnoreCase);
                profile.PreferredDns = ReadElement(dnsElement, "preferred");
                profile.AlternateDns = ReadElement(dnsElement, "alternate");
            }

            XmlElement proxyElement = setElement.SelectSingleNode("proxy") as XmlElement;
            if (proxyElement != null)
            {
                profile.ConfigureProxy = ReadBoolean(
                    proxyElement.GetAttribute("configure"),
                    false);
                profile.UseProxy = ReadBoolean(
                    proxyElement.GetAttribute("enabled"),
                    false);
                profile.ProxyAddress = ReadElement(proxyElement, "address");
                profile.ProxyPort = ReadElement(proxyElement, "port");
            }
        }

        private static string ReadElement(XmlElement parent, string name)
        {
            XmlElement valueElement = parent.SelectSingleNode(name) as XmlElement;
            return valueElement == null ? string.Empty : valueElement.InnerText.Trim();
        }

        private static bool ReadBoolean(string value, bool fallback)
        {
            bool parsed;
            return bool.TryParse(value, out parsed) ? parsed : fallback;
        }

        private static string ToInvariant(bool value)
        {
            return value ? "true" : "false";
        }

        private static void TryPreserveUnreadableSettings()
        {
            try
            {
                if (!File.Exists(SettingsFilePath))
                {
                    return;
                }

                string backupPath = SettingsFilePath + ".unreadable-" +
                    DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture) + ".xml";
                File.Move(SettingsFilePath, backupPath);
            }
            catch
            {
                // A broken settings file should never prevent the application from opening.
            }
        }

#if !UI_SMOKE_TEST
        private static void TryMigrateLegacySettings()
        {
            try
            {
                string legacyDirectory = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "QuickIpSwitcher");
                string legacySettings = Path.Combine(legacyDirectory, "settings.xml");
                if (File.Exists(SettingsFilePath) || !Directory.Exists(legacyDirectory))
                {
                    return;
                }

                string[] legacyFiles = Directory.GetFiles(
                    legacyDirectory,
                    "settings.xml*",
                    SearchOption.TopDirectoryOnly);
                if (legacyFiles.Length == 0)
                {
                    return;
                }

                Directory.CreateDirectory(DataDirectory);
                for (int i = 0; i < legacyFiles.Length; i++)
                {
                    string destination = Path.Combine(
                        DataDirectory,
                        Path.GetFileName(legacyFiles[i]));
                    File.Copy(legacyFiles[i], destination, false);
                }

                if (File.Exists(legacySettings) && File.Exists(SettingsFilePath))
                {
                    for (int i = 0; i < legacyFiles.Length; i++)
                    {
                        try
                        {
                            File.Delete(legacyFiles[i]);
                        }
                        catch
                        {
                        }
                    }

                    try
                    {
                        if (Directory.GetFileSystemEntries(legacyDirectory).Length == 0)
                        {
                            Directory.Delete(legacyDirectory);
                        }
                    }
                    catch
                    {
                    }
                }
            }
            catch
            {
                // A failed legacy migration must not prevent opening the portable application.
            }
        }
#endif
    }
}
