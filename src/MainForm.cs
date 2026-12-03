using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace QuickIpSwitcher
{
    internal sealed class MainForm : Form
    {
        private readonly bool startMinimized;
        private readonly ApplicationSettings applicationSettings;

        private readonly ComboBox adapterComboBox;
        private readonly Button refreshAdaptersButton;
        private readonly Panel setButtonsPanel;
        private readonly Label setCountLabel;
        private readonly Button previousSetsButton;
        private readonly Button nextSetsButton;

        private readonly CheckBox configureIpCheckBox;
        private readonly RadioButton automaticIpRadioButton;
        private readonly RadioButton staticIpRadioButton;
        private readonly Ipv4InputControl ipAddressTextBox;
        private readonly Ipv4InputControl subnetMaskTextBox;
        private readonly Ipv4InputControl gatewayTextBox;

        private readonly CheckBox configureDnsCheckBox;
        private readonly RadioButton automaticDnsRadioButton;
        private readonly RadioButton staticDnsRadioButton;
        private readonly Ipv4InputControl preferredDnsTextBox;
        private readonly Ipv4InputControl alternateDnsTextBox;

        private readonly Button activateButton;
        private readonly Button addSetButton;
        private readonly Button deleteSetButton;
        private readonly Button renameSetButton;
        private readonly Button loadCurrentButton;
        private readonly Label statusLabel;
        private readonly Timer autoSaveTimer;
        private readonly ToolTip toolTip;
        private readonly NotifyIcon trayIcon;
        private readonly ContextMenuStrip trayMenu;
        private readonly Dictionary<string, ToolStripMenuItem> languageMenuItems;
        private ToolStripMenuItem languageMenu;

        private int selectedSetIndex;
        private int setScrollOffset;
        private bool loadingControls;
        private bool closingAfterSave;
        private bool hidingToTray;
        private bool explicitExitRequested;

        private const int WsExComposited = 0x02000000;

        public MainForm(bool startMinimized)
        {
            this.startMinimized = startMinimized;
            this.applicationSettings = SettingsStore.Load();
            this.selectedSetIndex = applicationSettings.SelectedSetIndex;
            Localization.SetLanguage(applicationSettings.Language);
            languageMenuItems = new Dictionary<string, ToolStripMenuItem>(
                StringComparer.OrdinalIgnoreCase);

            Text = Localization.T("main_window_title");
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(970, 684);
            MinimumSize = new Size(900, 650);
            BackColor = UiTheme.PageBackground;
            Font = UiTheme.BodyFont;
            AutoScaleMode = AutoScaleMode.Dpi;
            KeyPreview = true;
            ResizeRedraw = true;
            DoubleBuffered = true;

            try
            {
                Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch
            {
                Icon = SystemIcons.Application;
            }

            toolTip = new ToolTip();
            toolTip.AutoPopDelay = 5000;

            trayMenu = new ContextMenuStrip();
            ToolStripMenuItem showFromTrayItem = new ToolStripMenuItem();
            Localization.BindItem(showFromTrayItem, "tray_open");
            showFromTrayItem.Click += delegate { ShowFromTray(); };
            trayMenu.Items.Add(showFromTrayItem);
            ToolStripMenuItem exitFromTrayItem = new ToolStripMenuItem();
            Localization.BindItem(exitFromTrayItem, "tray_exit");
            exitFromTrayItem.Click += delegate { RequestExit(); };
            trayMenu.Items.Add(exitFromTrayItem);

            trayIcon = new NotifyIcon();
            trayIcon.Icon = Icon;
            trayIcon.Text = Localization.T("main_window_title");
            trayIcon.ContextMenuStrip = trayMenu;
            trayIcon.MouseClick += delegate(object sender, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left)
                {
                    ShowFromTray();
                }
            };
            trayIcon.DoubleClick += delegate { ShowFromTray(); };
            trayIcon.Visible = false;

            TableLayoutPanel rootLayout = new TableLayoutPanel();
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.ColumnCount = 1;
            rootLayout.RowCount = 3;
            rootLayout.Margin = new Padding(0);
            rootLayout.Padding = new Padding(0);
            rootLayout.BackColor = UiTheme.PageBackground;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 108F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            Controls.Add(rootLayout);

            MenuStrip menuStrip = BuildMenu();
            MainMenuStrip = menuStrip;
            Panel header = BuildHeader();

            Panel topChrome = new Panel();
            topChrome.Dock = DockStyle.Fill;
            topChrome.BackColor = UiTheme.HeaderDark;
            topChrome.Margin = new Padding(0);
            rootLayout.Controls.Add(topChrome, 0, 0);

            TableLayoutPanel chromeLayout = new TableLayoutPanel();
            chromeLayout.Dock = DockStyle.Fill;
            chromeLayout.ColumnCount = 1;
            chromeLayout.RowCount = 2;
            chromeLayout.Margin = new Padding(0);
            chromeLayout.Padding = new Padding(0);
            chromeLayout.BackColor = UiTheme.HeaderDark;
            chromeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            chromeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            chromeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
            topChrome.Controls.Add(chromeLayout);

            menuStrip.Dock = DockStyle.Fill;
            chromeLayout.Controls.Add(menuStrip, 0, 0);
            header.Dock = DockStyle.Fill;
            chromeLayout.Controls.Add(header, 0, 1);

            Panel statusPanel = new Panel();
            statusPanel.Dock = DockStyle.Fill;
            statusPanel.BackColor = Color.White;
            statusPanel.Margin = new Padding(0);
            statusPanel.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (Pen pen = new Pen(Color.FromArgb(220, 226, 235)))
                {
                    e.Graphics.DrawLine(pen, 0, 0, statusPanel.Width, 0);
                }
            };
            rootLayout.Controls.Add(statusPanel, 0, 2);

            statusLabel = new Label();
            statusLabel.AutoSize = false;
            statusLabel.Dock = DockStyle.Fill;
            statusLabel.Padding = new Padding(14, 0, 0, 0);
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            statusLabel.ForeColor = Color.FromArgb(81, 94, 111);
            Localization.Bind(statusLabel, "status_ready");
            statusPanel.Controls.Add(statusLabel);

            TableLayoutPanel bodyLayout = new TableLayoutPanel();
            bodyLayout.Dock = DockStyle.Fill;
            bodyLayout.ColumnCount = 2;
            bodyLayout.RowCount = 1;
            bodyLayout.Margin = new Padding(0);
            bodyLayout.Padding = new Padding(0);
            bodyLayout.BackColor = UiTheme.PageBackground;
            bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 158F));
            bodyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(bodyLayout, 0, 1);

            Panel actionsPanel = new Panel();
            actionsPanel.Dock = DockStyle.Fill;
            actionsPanel.Padding = new Padding(12, 12, 14, 12);
            actionsPanel.BackColor = UiTheme.PageBackground;
            actionsPanel.Margin = new Padding(0);
            bodyLayout.Controls.Add(actionsPanel, 1, 0);

            FlowLayoutPanel actionButtons = new FlowLayoutPanel();
            actionButtons.Dock = DockStyle.Fill;
            actionButtons.FlowDirection = FlowDirection.TopDown;
            actionButtons.WrapContents = false;
            actionButtons.AutoScroll = true;
            actionButtons.BackColor = UiTheme.PageBackground;
            actionsPanel.Controls.Add(actionButtons);

            Label setsTitle = new Label();
            Localization.Bind(setsTitle, "profiles");
            setsTitle.Font = new Font(UiTheme.BodyFont.FontFamily, 10F, FontStyle.Bold);
            setsTitle.ForeColor = Color.FromArgb(47, 61, 79);
            setsTitle.AutoSize = false;
            setsTitle.Size = new Size(126, 25);
            setsTitle.Margin = new Padding(0, 2, 0, 1);
            actionButtons.Controls.Add(setsTitle);

            setCountLabel = new Label();
            setCountLabel.Text = "5 / 30 SETS";
            setCountLabel.ForeColor = Color.FromArgb(111, 123, 140);
            setCountLabel.AutoSize = false;
            setCountLabel.Size = new Size(126, 24);
            setCountLabel.Margin = new Padding(0, 0, 0, 12);
            actionButtons.Controls.Add(setCountLabel);

            activateButton = AddActionButton(actionButtons, "应用", true);
            Localization.Bind(activateButton, "button_apply");
            activateButton.Height = 44;
            activateButton.Click += ActivateClicked;

            addSetButton = AddActionButton(actionButtons, "添加新配置", false);
            Localization.Bind(addSetButton, "button_add");
            addSetButton.Click += AddSetClicked;

            loadCurrentButton = AddActionButton(actionButtons, "读取当前", false);
            Localization.Bind(loadCurrentButton, "button_load");
            loadCurrentButton.Click += LoadCurrentClicked;

            deleteSetButton = AddActionButton(actionButtons, "删除配置", false);
            Localization.Bind(deleteSetButton, "button_delete");
            deleteSetButton.Click += DeleteSetClicked;

            renameSetButton = AddActionButton(actionButtons, "重命名配置", false);
            Localization.Bind(renameSetButton, "button_rename");
            renameSetButton.Click += RenameSetClicked;

            AddActionSpacer(actionButtons);

            Button settingsButton = AddActionButton(actionButtons, "设置", false);
            Localization.Bind(settingsButton, "button_settings");
            settingsButton.Click += SettingsClicked;

            Button exitButton = AddActionButton(actionButtons, "退出", false);
            Localization.Bind(exitButton, "button_exit");
            exitButton.Click += delegate { RequestExit(); };

            Panel contentPanel = new Panel();
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Padding = new Padding(16, 12, 0, 12);
            contentPanel.BackColor = UiTheme.PageBackground;
            contentPanel.Margin = new Padding(0);
            bodyLayout.Controls.Add(contentPanel, 0, 0);

            TableLayoutPanel contentLayout = new TableLayoutPanel();
            contentLayout.Dock = DockStyle.Fill;
            contentLayout.ColumnCount = 1;
            contentLayout.RowCount = 3;
            contentLayout.Margin = new Padding(0);
            contentLayout.Padding = new Padding(0);
            contentLayout.BackColor = UiTheme.PageBackground;
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contentPanel.Controls.Add(contentLayout);

            Panel adapterCard = new Panel();
            adapterCard.Dock = DockStyle.Top;
            adapterCard.Height = 58;
            adapterCard.BackColor = Color.White;
            adapterCard.Padding = new Padding(14, 10, 12, 10);
            adapterCard.Margin = new Padding(0, 0, 0, 10);
            adapterCard.Paint += PaintCardBorder;
            contentLayout.Controls.Add(adapterCard, 0, 1);

            TableLayoutPanel adapterLayout = new TableLayoutPanel();
            adapterLayout.Dock = DockStyle.Fill;
            adapterLayout.ColumnCount = 3;
            adapterLayout.RowCount = 1;
            adapterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
            adapterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            adapterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
            adapterLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            adapterCard.Controls.Add(adapterLayout);

            Label adapterLabel = new Label();
            Localization.Bind(adapterLabel, "network_adapter");
            adapterLabel.Font = new Font(UiTheme.BodyFont.FontFamily, 9F, FontStyle.Bold);
            adapterLabel.ForeColor = Color.FromArgb(48, 61, 78);
            adapterLabel.Dock = DockStyle.Fill;
            adapterLabel.TextAlign = ContentAlignment.MiddleLeft;
            adapterLabel.BackColor = Color.White;
            adapterLayout.Controls.Add(adapterLabel, 0, 0);

            adapterComboBox = new ComboBox();
            adapterComboBox.Dock = DockStyle.Fill;
            adapterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            adapterComboBox.IntegralHeight = false;
            adapterComboBox.MaxDropDownItems = 12;
            adapterComboBox.Margin = new Padding(0, 2, 10, 2);
            adapterComboBox.SelectedIndexChanged += AdapterSelectionChanged;
            adapterLayout.Controls.Add(adapterComboBox, 1, 0);

            refreshAdaptersButton = UiTheme.CreateSecondaryButton("刷新");
            Localization.Bind(refreshAdaptersButton, "button_refresh");
            refreshAdaptersButton.Dock = DockStyle.Fill;
            refreshAdaptersButton.Margin = new Padding(0);
            refreshAdaptersButton.Click += delegate { RefreshAdapters(true); };
            adapterLayout.Controls.Add(refreshAdaptersButton, 2, 0);

            Panel setHeader = new Panel();
            setHeader.Dock = DockStyle.Top;
            setHeader.Height = 43;
            setHeader.Padding = new Padding(0, 12, 0, 4);
            setHeader.Margin = new Padding(0);
            setHeader.BackColor = UiTheme.PageBackground;
            contentLayout.Controls.Add(setHeader, 0, 0);

            TableLayoutPanel setNavigation = new TableLayoutPanel();
            setNavigation.Dock = DockStyle.Fill;
            setNavigation.ColumnCount = 3;
            setNavigation.RowCount = 1;
            setNavigation.Margin = new Padding(0);
            setNavigation.Padding = new Padding(0);
            setNavigation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            setNavigation.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 29F));
            setNavigation.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 29F));
            setNavigation.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            setHeader.Controls.Add(setNavigation);

            setButtonsPanel = new Panel();
            setButtonsPanel.Dock = DockStyle.Fill;
            setButtonsPanel.Margin = new Padding(0);
            setButtonsPanel.BackColor = UiTheme.PageBackground;
            setNavigation.Controls.Add(setButtonsPanel, 0, 0);

            previousSetsButton = CreateSetNavigationButton("<");
            previousSetsButton.Click += delegate
            {
                ScrollSetButtons(-1);
            };
            previousSetsButton.Margin = new Padding(2, 0, 1, 0);
            setNavigation.Controls.Add(previousSetsButton, 1, 0);

            nextSetsButton = CreateSetNavigationButton(">");
            nextSetsButton.Click += delegate
            {
                ScrollSetButtons(1);
            };
            nextSetsButton.Margin = new Padding(1, 0, 0, 0);
            setNavigation.Controls.Add(nextSetsButton, 2, 0);
            setButtonsPanel.Resize += delegate
            {
                ClampSetScroll();
                LayoutSetButtons();
            };

            Panel editorCard = new Panel();
            editorCard.Dock = DockStyle.Fill;
            editorCard.BackColor = Color.White;
            editorCard.Padding = new Padding(16, 14, 16, 14);
            editorCard.Margin = new Padding(0);
            editorCard.Paint += PaintCardBorder;
            contentLayout.Controls.Add(editorCard, 0, 2);

            TableLayoutPanel editorLayout = new TableLayoutPanel();
            editorLayout.Dock = DockStyle.Fill;
            editorLayout.ColumnCount = 2;
            editorLayout.RowCount = 2;
            editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 92F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 8F));
            editorLayout.BackColor = Color.White;
            editorCard.Controls.Add(editorLayout);

            GroupBox ipGroup = CreateGroupBox("ipv4_group");
            ipGroup.Margin = new Padding(0, 0, 8, 0);
            editorLayout.Controls.Add(ipGroup, 0, 0);

            TableLayoutPanel ipLayout = CreateEditorTable(7);
            ipGroup.Controls.Add(ipLayout);

            configureIpCheckBox = CreateCheckBox("configure_ip");
            configureIpCheckBox.Font = new Font(UiTheme.BodyFont.FontFamily, 10F, FontStyle.Bold);
            ipLayout.Controls.Add(configureIpCheckBox, 0, 0);
            ipLayout.SetColumnSpan(configureIpCheckBox, 2);

            automaticIpRadioButton = CreateRadioButton("automatic_ip");
            automaticIpRadioButton.Click += UpdateControlStates;
            ipLayout.Controls.Add(automaticIpRadioButton, 0, 1);
            ipLayout.SetColumnSpan(automaticIpRadioButton, 2);

            staticIpRadioButton = CreateRadioButton("static_ip");
            staticIpRadioButton.Click += UpdateControlStates;
            ipLayout.Controls.Add(staticIpRadioButton, 0, 2);
            ipLayout.SetColumnSpan(staticIpRadioButton, 2);

            ipAddressTextBox = CreateValueTextBox();
            AddField(ipLayout, 3, "ip_address", ipAddressTextBox);

            subnetMaskTextBox = CreateValueTextBox();
            AddField(ipLayout, 4, "subnet_mask", subnetMaskTextBox);

            gatewayTextBox = CreateValueTextBox();
            AddField(ipLayout, 5, "default_gateway", gatewayTextBox);

            Label ipHint = CreateHintLabel("ip_hint");
            ipLayout.Controls.Add(ipHint, 1, 6);

            GroupBox dnsGroup = CreateGroupBox("dns_group");
            dnsGroup.Margin = new Padding(8, 0, 0, 0);
            editorLayout.Controls.Add(dnsGroup, 1, 0);

            TableLayoutPanel dnsLayout = CreateEditorTable(7);
            dnsGroup.Controls.Add(dnsLayout);

            configureDnsCheckBox = CreateCheckBox("configure_dns");
            configureDnsCheckBox.Font = new Font(UiTheme.BodyFont.FontFamily, 10F, FontStyle.Bold);
            dnsLayout.Controls.Add(configureDnsCheckBox, 0, 0);
            dnsLayout.SetColumnSpan(configureDnsCheckBox, 2);

            automaticDnsRadioButton = CreateRadioButton("automatic_dns");
            automaticDnsRadioButton.Click += UpdateControlStates;
            dnsLayout.Controls.Add(automaticDnsRadioButton, 0, 1);
            dnsLayout.SetColumnSpan(automaticDnsRadioButton, 2);

            staticDnsRadioButton = CreateRadioButton("static_dns");
            staticDnsRadioButton.Click += UpdateControlStates;
            dnsLayout.Controls.Add(staticDnsRadioButton, 0, 2);
            dnsLayout.SetColumnSpan(staticDnsRadioButton, 2);

            preferredDnsTextBox = CreateValueTextBox();
            AddField(dnsLayout, 3, "preferred_dns", preferredDnsTextBox);

            alternateDnsTextBox = CreateValueTextBox();
            AddField(dnsLayout, 4, "alternate_dns", alternateDnsTextBox);

            Label dnsHint = CreateHintLabel("dns_hint");
            dnsLayout.Controls.Add(dnsHint, 1, 5);

            Label footerNote = new Label();
            Localization.Bind(footerNote, "footer_note");
            footerNote.Dock = DockStyle.Fill;
            footerNote.TextAlign = ContentAlignment.MiddleLeft;
            footerNote.ForeColor = Color.FromArgb(113, 125, 141);
            footerNote.BackColor = Color.White;
            editorLayout.Controls.Add(footerNote, 0, 1);
            editorLayout.SetColumnSpan(footerNote, 2);

            configureIpCheckBox.CheckedChanged += UpdateControlStates;
            configureDnsCheckBox.CheckedChanged += UpdateControlStates;
            Ipv4InputControl[] inputControls = new Ipv4InputControl[]
            {
                ipAddressTextBox,
                subnetMaskTextBox,
                gatewayTextBox,
                preferredDnsTextBox,
                alternateDnsTextBox
            };
            for (int i = 0; i < inputControls.Length; i++)
            {
                inputControls[i].TextChanged += MarkSettingsDirty;
            }

            autoSaveTimer = new Timer();
            autoSaveTimer.Interval = 600;
            autoSaveTimer.Tick += delegate
            {
                autoSaveTimer.Stop();
                SaveCurrentProfile();
                SaveApplicationSettings(false);
            };

            RebuildSetButtons();
            RefreshAdapters(false);
            LoadProfileToEditor();
            UiTheme.EnableDoubleBuffering(this);
            Localization.Apply(this);
            FormClosed += delegate
            {
                trayIcon.Visible = false;
                trayIcon.Dispose();
                trayMenu.Dispose();
            };
            ResizeEnd += delegate
            {
                Invalidate(true);
                Update();
            };
            FormClosing += MainFormClosing;

#if RESIZE_UI_SMOKE_TEST
            Timer resizeTestTimer = new Timer();
            resizeTestTimer.Interval = 25;
            resizeTestTimer.Tick += delegate
            {
                int nextWidth = Math.Min(1880, ClientSize.Width + 36);
                int nextHeight = Math.Min(1000, ClientSize.Height + 12);
                ClientSize = new Size(nextWidth, nextHeight);
                if (nextWidth >= 1880 && nextHeight >= 1000)
                {
                    resizeTestTimer.Stop();
                }
            };
            Shown += delegate { resizeTestTimer.Start(); };
#endif

            Shown += delegate
            {
                EnsureSelectedSetVisible();
                if (this.startMinimized)
                {
                    BeginInvoke(new MethodInvoker(HideToTray));
                }
            };
        }

        private MenuStrip BuildMenu()
        {
            MenuStrip menu = new MenuStrip();
            menu.BackColor = Color.FromArgb(249, 250, 252);
            menu.Padding = new Padding(8, 2, 0, 2);

            ToolStripMenuItem fileMenu = new ToolStripMenuItem();
            Localization.BindItem(fileMenu, "menu_file");
            ToolStripMenuItem saveItem = new ToolStripMenuItem();
            Localization.BindItem(saveItem, "menu_save");
            saveItem.ShortcutKeys = Keys.Control | Keys.S;
            saveItem.Click += delegate
            {
                SaveCurrentProfile();
                SaveApplicationSettings(true);
            };
            fileMenu.DropDownItems.Add(saveItem);
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            ToolStripMenuItem exitItem = new ToolStripMenuItem();
            Localization.BindItem(exitItem, "menu_exit");
            exitItem.Click += delegate { RequestExit(); };
            fileMenu.DropDownItems.Add(exitItem);
            menu.Items.Add(fileMenu);

            ToolStripMenuItem settingsMenu = new ToolStripMenuItem();
            Localization.BindItem(settingsMenu, "menu_settings");
            ToolStripMenuItem openSettingsItem = new ToolStripMenuItem();
            Localization.BindItem(openSettingsItem, "menu_app_settings");
            openSettingsItem.Click += SettingsClicked;
            settingsMenu.DropDownItems.Add(openSettingsItem);
            ToolStripMenuItem deleteItem = new ToolStripMenuItem();
            Localization.BindItem(deleteItem, "menu_delete_current");
            deleteItem.Click += DeleteSetClicked;
            settingsMenu.DropDownItems.Add(deleteItem);
            ToolStripMenuItem renameItem = new ToolStripMenuItem();
            Localization.BindItem(renameItem, "menu_rename_current");
            renameItem.Click += RenameSetClicked;
            settingsMenu.DropDownItems.Add(renameItem);
            menu.Items.Add(settingsMenu);

            languageMenu = new ToolStripMenuItem();
            Localization.BindItem(languageMenu, "menu_language");
            languageMenuItems.Clear();
            AddLanguageMenuItem(Localization.English, "English");
            AddLanguageMenuItem(Localization.SimplifiedChinese, "简体中文");
            AddLanguageMenuItem(Localization.TraditionalChinese, "繁體中文");
            AddLanguageMenuItem(Localization.Hindi, "हिन्दी");
            AddLanguageMenuItem(Localization.Spanish, "Español");
            AddLanguageMenuItem(Localization.Arabic, "العربية");
            AddLanguageMenuItem(Localization.Japanese, "日本語");
            AddLanguageMenuItem(Localization.Korean, "한국어");
            AddLanguageMenuItem(Localization.French, "Français");
            AddLanguageMenuItem(Localization.German, "Deutsch");
            AddLanguageMenuItem(Localization.Russian, "Русский");
            menu.Items.Add(languageMenu);

            ToolStripMenuItem helpMenu = new ToolStripMenuItem();
            Localization.BindItem(helpMenu, "menu_help");
            ToolStripMenuItem aboutItem = new ToolStripMenuItem();
            Localization.BindItem(aboutItem, "menu_about");
            aboutItem.Click += delegate
            {
                MessageBox.Show(
                    Localization.F(
                        "about_body",
                        "v1.1.1",
                        SettingsStore.SettingsFilePath),
                    Localization.T("about_title"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };
            helpMenu.DropDownItems.Add(aboutItem);
            menu.Items.Add(helpMenu);

            UpdateLanguageMenuChecks();
            return menu;
        }

        private void AddLanguageMenuItem(string code, string nativeName)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(nativeName);
            item.Tag = "language:" + code;
            item.Click += delegate { SelectLanguage(code); };
            languageMenu.DropDownItems.Add(item);
            languageMenuItems[code] = item;
        }

        private void UpdateLanguageMenuChecks()
        {
            foreach (KeyValuePair<string, ToolStripMenuItem> pair in languageMenuItems)
            {
                pair.Value.Checked = string.Equals(
                    pair.Key,
                    applicationSettings.Language,
                    StringComparison.OrdinalIgnoreCase);
            }
        }

        private void SelectLanguage(string language)
        {
            string normalized = Localization.NormalizeLanguage(language);
            applicationSettings.Language = normalized;
            Localization.SetLanguage(normalized);
            Localization.Apply(this);
            Localization.Apply(trayMenu);
            trayIcon.Text = Localization.T("main_window_title");
            UpdateLanguageMenuChecks();
            UpdateSetCountDisplay();
            RebuildSetButtons();
            SetStatus(Localization.F(
                "status_language_changed",
                GetLanguageDisplayName(normalized)));
            SaveApplicationSettings(false);
        }

        private string GetLanguageDisplayName(string language)
        {
            if (language == Localization.SimplifiedChinese)
            {
                return "简体中文";
            }
            if (language == Localization.TraditionalChinese)
            {
                return "繁體中文";
            }
            if (language == Localization.Hindi)
            {
                return "हिन्दी";
            }
            if (language == Localization.Spanish)
            {
                return "Español";
            }
            if (language == Localization.Arabic)
            {
                return "العربية";
            }
            if (language == Localization.Japanese)
            {
                return "日本語";
            }
            if (language == Localization.Korean)
            {
                return "한국어";
            }
            if (language == Localization.French)
            {
                return "Français";
            }
            if (language == Localization.German)
            {
                return "Deutsch";
            }
            if (language == Localization.Russian)
            {
                return "Русский";
            }
            return "English";
        }

        private Panel BuildHeader()
        {
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 82;
            header.Paint += delegate(object sender, PaintEventArgs e)
            {
                UiTheme.PaintHeaderBackground(header, e, header.ClientRectangle);
                UiTheme.DrawNetworkGlobe(
                    e.Graphics,
                    new Rectangle(22, 16, 50, 50),
                    UiTheme.HeaderDark,
                    Color.FromArgb(99, 203, 137));
            };
            Control titleLabel = CreateHeaderLabel(
                "Quick IP Switcher",
                new Font(UiTheme.BodyFont.FontFamily, 21F, FontStyle.Bold),
                Color.White,
                new Point(88, 11),
                new Size(520, 37));
            Localization.Bind((Label)titleLabel, "main_window_title");
            header.Controls.Add(titleLabel);

            Control subtitleLabel = CreateHeaderLabel(
                "Windows IPv4 网络设置切换器 · 绿色版",
                new Font(UiTheme.BodyFont.FontFamily, 10F, FontStyle.Regular),
                UiTheme.MutedText,
                new Point(90, 48),
                new Size(520, 24));
            Localization.Bind((Label)subtitleLabel, "subtitle");
            header.Controls.Add(subtitleLabel);

            Control adminLabel = CreateHeaderLabel(
                "管理员模式",
                new Font(UiTheme.BodyFont.FontFamily, 9F, FontStyle.Bold),
                Color.White,
                new Point(795, 27),
                new Size(135, 28),
                ContentAlignment.MiddleRight);
            Localization.Bind((Label)adminLabel, "admin_mode");
            header.Controls.Add(adminLabel);
            return header;
        }

        private Control CreateHeaderLabel(
            string text,
            Font font,
            Color color,
            Point location,
            Size size,
            ContentAlignment alignment)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = font;
            label.ForeColor = color;
            label.BackColor = UiTheme.HeaderDark;
            label.Location = location;
            label.Size = size;
            label.TextAlign = alignment;
            label.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            if (alignment == ContentAlignment.MiddleLeft)
            {
                label.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }
            return label;
        }

        private Control CreateHeaderLabel(
            string text,
            Font font,
            Color color,
            Point location,
            Size size)
        {
            return CreateHeaderLabel(
                text,
                font,
                color,
                location,
                size,
                ContentAlignment.MiddleLeft);
        }

        private Button AddActionButton(
            FlowLayoutPanel parent,
            string text,
            bool primary)
        {
            Button button = primary
                ? UiTheme.CreatePrimaryButton(text)
                : UiTheme.CreateSecondaryButton(text);
            button.Width = 126;
            button.Height = 38;
            button.Margin = new Padding(0, 0, 0, 9);
            parent.Controls.Add(button);
            return button;
        }

        private Button CreateSetNavigationButton(string text)
        {
            Button button = UiTheme.CreateSecondaryButton(text);
            button.Dock = DockStyle.Fill;
            button.Font = new Font(UiTheme.BodyFont.FontFamily, 10F, FontStyle.Bold);
            button.FlatAppearance.BorderColor = Color.FromArgb(202, 214, 229);
            button.Height = 27;
            return button;
        }

        private void AddActionSpacer(FlowLayoutPanel parent)
        {
            Panel spacer = new Panel();
            spacer.Width = 126;
            spacer.Height = 10;
            spacer.Margin = new Padding(0, 4, 0, 8);
            parent.Controls.Add(spacer);
        }

        private GroupBox CreateGroupBox(string localizationKey)
        {
            GroupBox group = new GroupBox();
            Localization.Bind(group, localizationKey);
            group.Dock = DockStyle.Fill;
            group.Margin = new Padding(0, 0, 0, 10);
            group.Padding = new Padding(12, 10, 12, 10);
            group.ForeColor = Color.FromArgb(52, 67, 87);
            group.Font = new Font(UiTheme.BodyFont.FontFamily, 9F, FontStyle.Bold);
            group.BackColor = Color.White;
            return group;
        }

        private TableLayoutPanel CreateEditorTable(int rowCount)
        {
            TableLayoutPanel table = new TableLayoutPanel();
            table.Dock = DockStyle.Fill;
            table.ColumnCount = 2;
            table.RowCount = rowCount;
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            table.Padding = new Padding(10, 24, 10, 4);
            table.BackColor = Color.White;

            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            for (int i = 3; i < rowCount - 1; i++)
            {
                table.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            }
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            return table;
        }

        private CheckBox CreateCheckBox(string localizationKey)
        {
            CheckBox checkBox = new CheckBox();
            Localization.Bind(checkBox, localizationKey);
            checkBox.AutoSize = false;
            checkBox.Dock = DockStyle.Fill;
            checkBox.ForeColor = Color.FromArgb(42, 57, 76);
            checkBox.BackColor = Color.White;
            return checkBox;
        }

        private RadioButton CreateRadioButton(string localizationKey)
        {
            RadioButton radioButton = new RadioButton();
            Localization.Bind(radioButton, localizationKey);
            radioButton.AutoSize = false;
            radioButton.Dock = DockStyle.Fill;
            radioButton.ForeColor = Color.FromArgb(64, 77, 94);
            radioButton.BackColor = Color.White;
            return radioButton;
        }

        private Ipv4InputControl CreateValueTextBox()
        {
            Ipv4InputControl textBox = new Ipv4InputControl();
            textBox.Dock = DockStyle.Fill;
            return textBox;
        }

        private void AddField(
            TableLayoutPanel table,
            int row,
            string labelKey,
            Control textBox)
        {
            Label fieldLabel = new Label();
            Localization.Bind(fieldLabel, labelKey);
            fieldLabel.Dock = DockStyle.Fill;
            fieldLabel.TextAlign = ContentAlignment.MiddleLeft;
            fieldLabel.ForeColor = Color.FromArgb(83, 96, 113);
            fieldLabel.BackColor = Color.White;
            table.Controls.Add(fieldLabel, 0, row);
            table.Controls.Add(textBox, 1, row);
        }

        private Label CreateHintLabel(string localizationKey)
        {
            Label label = new Label();
            Localization.Bind(label, localizationKey);
            label.AutoSize = false;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.ForeColor = Color.FromArgb(117, 129, 145);
            label.Font = new Font(UiTheme.BodyFont.FontFamily, 8.5F, FontStyle.Regular);
            label.BackColor = Color.White;
            return label;
        }

        private void PaintCardBorder(object sender, PaintEventArgs e)
        {
            Control control = sender as Control;
            if (control == null)
            {
                return;
            }

            using (Pen border = new Pen(UiTheme.CardBorder))
            {
                e.Graphics.DrawRectangle(
                    border,
                    0,
                    0,
                    control.Width - 1,
                    control.Height - 1);
            }
        }

        private void RefreshAdapters(bool announce)
        {
            ProfileSet activeSet = applicationSettings.Sets[selectedSetIndex];
            string previousId = activeSet.SelectedAdapterId;
            if (string.IsNullOrEmpty(previousId))
            {
                previousId = applicationSettings.SelectedAdapterId;
            }
            AdapterDescriptor selectedAdapter = adapterComboBox.SelectedItem as AdapterDescriptor;
            if (string.IsNullOrEmpty(previousId) && selectedAdapter != null)
            {
                previousId = selectedAdapter.Id;
            }

            List<AdapterDescriptor> adapters = NetworkConfigurationService.GetAdapters();
            loadingControls = true;
            adapterComboBox.BeginUpdate();
            try
            {
                adapterComboBox.Items.Clear();
                int selectedIndex = -1;
                for (int i = 0; i < adapters.Count; i++)
                {
                    adapterComboBox.Items.Add(adapters[i]);
                    if (!string.IsNullOrEmpty(previousId) &&
                        string.Equals(adapters[i].Id, previousId, StringComparison.OrdinalIgnoreCase))
                    {
                        selectedIndex = i;
                    }
                }

                if (selectedIndex < 0 && adapters.Count > 0)
                {
                    selectedIndex = 0;
                }

                if (selectedIndex >= 0)
                {
                    adapterComboBox.SelectedIndex = selectedIndex;
                    applicationSettings.SelectedAdapterId = adapters[selectedIndex].Id;
                    activeSet.SelectedAdapterId = adapters[selectedIndex].Id;
                }
            }
            finally
            {
                adapterComboBox.EndUpdate();
                loadingControls = false;
            }

            bool hasAdapter = adapterComboBox.SelectedItem != null;
            activateButton.Enabled = hasAdapter;
            loadCurrentButton.Enabled = hasAdapter;
            refreshAdaptersButton.Enabled = true;

            if (!hasAdapter)
            {
                SetStatus(Localization.T("status_no_adapter"));
            }
            else if (announce)
            {
                SetStatus(Localization.T("status_adapters_refreshed"));
            }
        }

        private void SelectAdapterForCurrentSet()
        {
            if (applicationSettings.Sets.Count == 0 ||
                adapterComboBox.Items.Count == 0)
            {
                return;
            }

            ProfileSet activeSet = applicationSettings.Sets[selectedSetIndex];
            string adapterId = activeSet.SelectedAdapterId;
            if (string.IsNullOrEmpty(adapterId))
            {
                adapterId = applicationSettings.SelectedAdapterId;
            }

            int selectedIndex = -1;
            if (!string.IsNullOrEmpty(adapterId))
            {
                for (int i = 0; i < adapterComboBox.Items.Count; i++)
                {
                    AdapterDescriptor adapter =
                        adapterComboBox.Items[i] as AdapterDescriptor;
                    if (adapter != null &&
                        string.Equals(
                            adapter.Id,
                            adapterId,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        selectedIndex = i;
                        break;
                    }
                }
            }

            if (selectedIndex < 0)
            {
                selectedIndex = 0;
            }

            bool previousLoadingState = loadingControls;
            loadingControls = true;
            try
            {
                adapterComboBox.SelectedIndex = selectedIndex;
                AdapterDescriptor selectedAdapter =
                    adapterComboBox.Items[selectedIndex] as AdapterDescriptor;
                if (selectedAdapter != null)
                {
                    activeSet.SelectedAdapterId = selectedAdapter.Id;
                    applicationSettings.SelectedAdapterId = selectedAdapter.Id;
                }
            }
            finally
            {
                loadingControls = previousLoadingState;
            }

            bool hasAdapter = adapterComboBox.SelectedItem != null;
            activateButton.Enabled = hasAdapter;
            loadCurrentButton.Enabled = hasAdapter;
        }

        private void RebuildSetButtons()
        {
            setButtonsPanel.SuspendLayout();
            try
            {
                setButtonsPanel.Controls.Clear();
                for (int i = 0; i < applicationSettings.Sets.Count; i++)
                {
                    int setIndex = i;
                    Button button = new Button();
                    button.Text = applicationSettings.Sets[i].Name;
                    button.Width = CalculateSetButtonWidth(applicationSettings.Sets[i].Name);
                    button.Height = 27;
                    button.AutoEllipsis = true;
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderSize = 1;
                    button.Font = new Font(UiTheme.BodyFont.FontFamily, 8.5F, FontStyle.Bold);
                    button.Cursor = Cursors.Hand;
                    button.UseVisualStyleBackColor = false;
                    button.Click += delegate { SelectSet(setIndex); };
                    button.MouseDoubleClick += delegate(object sender, MouseEventArgs mouseEvent)
                    {
                        if (mouseEvent.Button == MouseButtons.Left)
                        {
                            SelectSet(setIndex);
                            RenameSet(setIndex);
                        }
                    };

                    ContextMenuStrip tabMenu = new ContextMenuStrip();
                    ToolStripMenuItem renameItem = new ToolStripMenuItem();
                    Localization.BindItem(renameItem, "context_rename");
                    renameItem.Click += delegate
                    {
                        SelectSet(setIndex);
                        RenameSet(setIndex);
                    };
                    tabMenu.Items.Add(renameItem);
                    ToolStripMenuItem deleteItem = new ToolStripMenuItem();
                    Localization.BindItem(deleteItem, "context_delete");
                    deleteItem.Click += delegate
                    {
                        SelectSet(setIndex);
                        DeleteSetClicked(null, EventArgs.Empty);
                    };
                    tabMenu.Items.Add(deleteItem);
                    button.ContextMenuStrip = tabMenu;
                    toolTip.SetToolTip(button, applicationSettings.Sets[i].Name);
                    setButtonsPanel.Controls.Add(button);
                }
            }
            finally
            {
                setButtonsPanel.ResumeLayout();
            }

            ClampSetScroll();
            LayoutSetButtons();
            EnsureSelectedSetVisible();
            UpdateSetButtonStyles();
            UpdateSetCountDisplay();
            deleteSetButton.Enabled = applicationSettings.Sets.Count > 1;
            renameSetButton.Enabled = applicationSettings.Sets.Count > 0;
            addSetButton.Enabled =
                applicationSettings.Sets.Count < ApplicationSettings.MaximumSets;
            toolTip.SetToolTip(
                addSetButton,
                applicationSettings.Sets.Count >= ApplicationSettings.MaximumSets
                    ? Localization.T("tooltip_max")
                    : Localization.T("tooltip_add"));
        }

        private int CalculateSetButtonWidth(string name)
        {
            using (Font measureFont = new Font(
                UiTheme.BodyFont.FontFamily,
                8.5F,
                FontStyle.Bold))
            {
                Size textSize = TextRenderer.MeasureText(name ?? string.Empty, measureFont);
                return Math.Max(64, Math.Min(112, textSize.Width + 20));
            }
        }

        private void LayoutSetButtons()
        {
            int left = -setScrollOffset;
            for (int i = 0; i < setButtonsPanel.Controls.Count; i++)
            {
                Button button = setButtonsPanel.Controls[i] as Button;
                if (button == null)
                {
                    continue;
                }

                button.Location = new Point(left, 0);
                left += button.Width + 3;
            }
            UpdateSetNavigationButtons();
        }

        private void ClampSetScroll()
        {
            int totalWidth = 0;
            for (int i = 0; i < setButtonsPanel.Controls.Count; i++)
            {
                Control control = setButtonsPanel.Controls[i];
                totalWidth += control.Width;
            }
            totalWidth += Math.Max(0, (setButtonsPanel.Controls.Count - 1) * 3);

            int maximumOffset = Math.Max(0, totalWidth - setButtonsPanel.ClientSize.Width);
            if (setScrollOffset < 0)
            {
                setScrollOffset = 0;
            }
            if (setScrollOffset > maximumOffset)
            {
                setScrollOffset = maximumOffset;
            }
            UpdateSetNavigationButtons();
        }

        private void ScrollSetButtons(int direction)
        {
            ClampSetScroll();
            int pageWidth = Math.Max(150, setButtonsPanel.ClientSize.Width - 70);
            setScrollOffset += direction * pageWidth;
            ClampSetScroll();
            LayoutSetButtons();
        }

        private void EnsureSelectedSetVisible()
        {
            if (selectedSetIndex < 0 ||
                selectedSetIndex >= setButtonsPanel.Controls.Count ||
                setButtonsPanel.ClientSize.Width <= 0)
            {
                return;
            }

            int left = 0;
            int selectedWidth = 0;
            for (int i = 0; i <= selectedSetIndex; i++)
            {
                Control control = setButtonsPanel.Controls[i];
                if (i == selectedSetIndex)
                {
                    selectedWidth = control.Width;
                }
                else
                {
                    left += control.Width + 3;
                }
            }

            int viewportWidth = setButtonsPanel.ClientSize.Width;
            if (left < setScrollOffset)
            {
                setScrollOffset = left;
            }
            else if (left + selectedWidth > setScrollOffset + viewportWidth)
            {
                setScrollOffset = left + selectedWidth - viewportWidth;
            }

            ClampSetScroll();
            LayoutSetButtons();
        }

        private void UpdateSetNavigationButtons()
        {
            int totalWidth = 0;
            for (int i = 0; i < setButtonsPanel.Controls.Count; i++)
            {
                totalWidth += setButtonsPanel.Controls[i].Width;
            }
            totalWidth += Math.Max(0, (setButtonsPanel.Controls.Count - 1) * 3);

            previousSetsButton.Enabled = setScrollOffset > 0;
            nextSetsButton.Enabled =
                totalWidth - setScrollOffset > setButtonsPanel.ClientSize.Width;
        }

        private void UpdateSetButtonStyles()
        {
            for (int i = 0; i < setButtonsPanel.Controls.Count; i++)
            {
                Button button = setButtonsPanel.Controls[i] as Button;
                if (button == null)
                {
                    continue;
                }

                if (i == selectedSetIndex)
                {
                    button.BackColor = Color.White;
                    button.ForeColor = UiTheme.Accent;
                    button.FlatAppearance.BorderColor = Color.FromArgb(170, 192, 222);
                    button.FlatAppearance.MouseOverBackColor = Color.White;
                }
                else
                {
                    button.BackColor = Color.FromArgb(229, 236, 246);
                    button.ForeColor = Color.FromArgb(67, 82, 101);
                    button.FlatAppearance.BorderColor = Color.FromArgb(196, 209, 226);
                    button.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 245, 252);
                }
            }
        }

        private void UpdateSetCountDisplay()
        {
            setCountLabel.Text = Localization.F(
                "sets_count",
                applicationSettings.Sets.Count);
        }

        private void SelectSet(int index)
        {
            if (index < 0 || index >= applicationSettings.Sets.Count || index == selectedSetIndex)
            {
                return;
            }

            SaveCurrentProfile();
            selectedSetIndex = index;
            applicationSettings.SelectedSetIndex = selectedSetIndex;
            LoadProfileToEditor();
            UpdateSetButtonStyles();
            UpdateSetCountDisplay();
            EnsureSelectedSetVisible();
            SetStatus(Localization.F(
                "status_current_edit",
                applicationSettings.Sets[selectedSetIndex].Name));
            SaveApplicationSettings(false);
        }

        private void LoadProfileToEditor()
        {
            loadingControls = true;
            try
            {
                NetworkProfile profile = applicationSettings.Sets[selectedSetIndex].Profile;
                SelectAdapterForCurrentSet();
                configureIpCheckBox.Checked = profile.ConfigureIp;
                automaticIpRadioButton.Checked = profile.UseAutomaticIp;
                staticIpRadioButton.Checked = !profile.UseAutomaticIp;
                ipAddressTextBox.Text = profile.IpAddress ?? string.Empty;
                subnetMaskTextBox.Text = profile.SubnetMask ?? string.Empty;
                gatewayTextBox.Text = profile.DefaultGateway ?? string.Empty;

                configureDnsCheckBox.Checked = profile.ConfigureDns;
                automaticDnsRadioButton.Checked = profile.UseAutomaticDns;
                staticDnsRadioButton.Checked = !profile.UseAutomaticDns;
                preferredDnsTextBox.Text = profile.PreferredDns ?? string.Empty;
                alternateDnsTextBox.Text = profile.AlternateDns ?? string.Empty;
            }
            finally
            {
                loadingControls = false;
            }

            UpdateControlStates(null, EventArgs.Empty);
            UpdateSetCountDisplay();
        }

        private void SaveCurrentProfile()
        {
            if (applicationSettings.Sets.Count == 0)
            {
                return;
            }

            NetworkProfile profile = applicationSettings.Sets[selectedSetIndex].Profile;
            profile.ConfigureIp = configureIpCheckBox.Checked;
            profile.UseAutomaticIp = automaticIpRadioButton.Checked;
            profile.IpAddress = ipAddressTextBox.Text.Trim();
            profile.SubnetMask = subnetMaskTextBox.Text.Trim();
            profile.DefaultGateway = gatewayTextBox.Text.Trim();

            profile.ConfigureDns = configureDnsCheckBox.Checked;
            profile.UseAutomaticDns = automaticDnsRadioButton.Checked;
            profile.PreferredDns = preferredDnsTextBox.Text.Trim();
            profile.AlternateDns = alternateDnsTextBox.Text.Trim();

            applicationSettings.SelectedSetIndex = selectedSetIndex;
            AdapterDescriptor adapter = adapterComboBox.SelectedItem as AdapterDescriptor;
            if (adapter != null)
            {
                applicationSettings.Sets[selectedSetIndex].SelectedAdapterId = adapter.Id;
                applicationSettings.SelectedAdapterId = adapter.Id;
            }
        }

        private void SaveApplicationSettings(bool showConfirmation)
        {
            try
            {
                SettingsStore.Save(applicationSettings);
                if (showConfirmation)
                {
                    SetStatus(Localization.F(
                        "status_saved",
                        SettingsStore.SettingsFilePath));
                }
            }
            catch (Exception ex)
            {
                if (showConfirmation)
                {
                    MessageBox.Show(
                        Localization.F("save_failed_message", ex.Message),
                        Localization.T("save_failed_title"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void MarkSettingsDirty(object sender, EventArgs e)
        {
            if (loadingControls)
            {
                return;
            }

            autoSaveTimer.Stop();
            autoSaveTimer.Start();
            SetStatus(Localization.T("status_dirty"));
        }

        private void UpdateControlStates(object sender, EventArgs e)
        {
            bool ipEnabled = configureIpCheckBox.Checked;
            bool useStaticIp = ipEnabled && staticIpRadioButton.Checked;
            automaticIpRadioButton.Enabled = ipEnabled;
            staticIpRadioButton.Enabled = ipEnabled;
            ipAddressTextBox.Enabled = useStaticIp;
            subnetMaskTextBox.Enabled = useStaticIp;
            gatewayTextBox.Enabled = useStaticIp;

            bool dnsEnabled = configureDnsCheckBox.Checked;
            bool useStaticDns = dnsEnabled && staticDnsRadioButton.Checked;
            automaticDnsRadioButton.Enabled = dnsEnabled;
            staticDnsRadioButton.Enabled = dnsEnabled;
            preferredDnsTextBox.Enabled = useStaticDns;
            alternateDnsTextBox.Enabled = useStaticDns;
        }

        private void AdapterSelectionChanged(object sender, EventArgs e)
        {
            if (loadingControls)
            {
                return;
            }

            AdapterDescriptor adapter = adapterComboBox.SelectedItem as AdapterDescriptor;
            bool hasAdapter = adapter != null;
            activateButton.Enabled = hasAdapter;
            loadCurrentButton.Enabled = hasAdapter;
            if (hasAdapter)
            {
                applicationSettings.Sets[selectedSetIndex].SelectedAdapterId = adapter.Id;
                applicationSettings.SelectedAdapterId = adapter.Id;
                SaveApplicationSettings(false);
                SetStatus(Localization.F(
                    "status_current_adapter",
                    adapter.DisplayName));
            }
        }

        private void AddSetClicked(object sender, EventArgs e)
        {
            if (applicationSettings.Sets.Count >= ApplicationSettings.MaximumSets)
            {
                MessageBox.Show(
                    Localization.T("max_sets_message"),
                    Localization.T("max_sets_title"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            SaveCurrentProfile();
            string name = FindNextSetName();
            ProfileSet newSet = new ProfileSet(name);
            newSet.Profile = applicationSettings.Sets[selectedSetIndex].Profile.Clone();
            newSet.SelectedAdapterId =
                applicationSettings.Sets[selectedSetIndex].SelectedAdapterId;
            applicationSettings.Sets.Add(newSet);
            selectedSetIndex = applicationSettings.Sets.Count - 1;
            applicationSettings.SelectedSetIndex = selectedSetIndex;
            RebuildSetButtons();
            LoadProfileToEditor();
            SaveApplicationSettings(false);
            SetStatus(Localization.F("status_added", name));
        }

        private string FindNextSetName()
        {
            for (int number = 1; number <= ApplicationSettings.MaximumSets; number++)
            {
                string candidate = "SET" + number.ToString(CultureInfo.InvariantCulture);
                bool exists = false;
                for (int setIndex = 0; setIndex < applicationSettings.Sets.Count; setIndex++)
                {
                    if (string.Equals(
                        applicationSettings.Sets[setIndex].Name,
                        candidate,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    return candidate;
                }
            }
            return "SET" + (applicationSettings.Sets.Count + 1).ToString(CultureInfo.InvariantCulture);
        }

        private void RenameSetClicked(object sender, EventArgs e)
        {
            RenameSet(selectedSetIndex);
        }

        private void RenameSet(int setIndex)
        {
            if (setIndex < 0 || setIndex >= applicationSettings.Sets.Count)
            {
                return;
            }

            ProfileSet set = applicationSettings.Sets[setIndex];
            while (true)
            {
                using (RenameSetForm renameForm = new RenameSetForm(set.Name))
                {
                    if (renameForm.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }

                    string newName = renameForm.NewName.Trim();
                    bool duplicate = false;
                    for (int i = 0; i < applicationSettings.Sets.Count; i++)
                    {
                        if (i != setIndex &&
                            string.Equals(
                                applicationSettings.Sets[i].Name,
                                newName,
                                StringComparison.CurrentCultureIgnoreCase))
                        {
                            duplicate = true;
                            break;
                        }
                    }

                    if (duplicate)
                    {
                        MessageBox.Show(
                            Localization.T("duplicate_name_message"),
                            Localization.T("duplicate_name_title"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        continue;
                    }

                    set.Name = newName;
                    RebuildSetButtons();
                    SaveApplicationSettings(false);
                    SetStatus(Localization.F("status_renamed", newName));
                    return;
                }
            }
        }

        private void DeleteSetClicked(object sender, EventArgs e)
        {
            if (applicationSettings.Sets.Count <= 1)
            {
                MessageBox.Show(
                    Localization.T("one_set_required_message"),
                    Localization.T("one_set_required_title"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            ProfileSet set = applicationSettings.Sets[selectedSetIndex];
            DialogResult confirmation = MessageBox.Show(
                Localization.F("delete_set_message", set.Name),
                Localization.T("delete_set_title"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            applicationSettings.Sets.RemoveAt(selectedSetIndex);
            if (selectedSetIndex >= applicationSettings.Sets.Count)
            {
                selectedSetIndex = applicationSettings.Sets.Count - 1;
            }
            applicationSettings.SelectedSetIndex = selectedSetIndex;
            RebuildSetButtons();
            LoadProfileToEditor();
            SaveApplicationSettings(false);
            SetStatus(Localization.F("status_deleted", set.Name));
        }

        private void LoadCurrentClicked(object sender, EventArgs e)
        {
            AdapterDescriptor adapter = adapterComboBox.SelectedItem as AdapterDescriptor;
            if (adapter == null)
            {
                MessageBox.Show(
                    Localization.T("select_adapter_first"),
                    Localization.T("main_window_title"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (applicationSettings.AskBeforeLoadCurrent)
            {
                DialogResult loadConfirmation = MessageBox.Show(
                    Localization.F(
                        "read_confirm",
                        applicationSettings.Sets[selectedSetIndex].Name),
                    Localization.T("read_current_title"),
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1);
                if (loadConfirmation != DialogResult.Yes)
                {
                    return;
                }
            }

            Cursor previousCursor = Cursor;
            Cursor = Cursors.WaitCursor;
            try
            {
                CurrentConfiguration current = NetworkConfigurationService.ReadCurrent(adapter);
                loadingControls = true;
                try
                {
                    configureIpCheckBox.Checked = true;
                    automaticIpRadioButton.Checked = current.UseAutomaticIp;
                    staticIpRadioButton.Checked = !current.UseAutomaticIp;
                    ipAddressTextBox.Text = current.IpAddress ?? string.Empty;
                    subnetMaskTextBox.Text = current.SubnetMask ?? string.Empty;
                    gatewayTextBox.Text = current.DefaultGateway ?? string.Empty;

                    configureDnsCheckBox.Checked = true;
                    automaticDnsRadioButton.Checked = current.UseAutomaticDns;
                    staticDnsRadioButton.Checked = !current.UseAutomaticDns;
                    preferredDnsTextBox.Text = current.PreferredDns ?? string.Empty;
                    alternateDnsTextBox.Text = current.AlternateDns ?? string.Empty;
                }
                finally
                {
                    loadingControls = false;
                }

                UpdateControlStates(null, EventArgs.Empty);
                SaveCurrentProfile();
                SaveApplicationSettings(false);
                SetStatus(Localization.F("status_read_current", adapter.Name));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Localization.F("read_failed_message", ex.Message),
                    Localization.T("read_failed_title"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = previousCursor;
            }
        }

        private void ActivateClicked(object sender, EventArgs e)
        {
            AdapterDescriptor adapter = adapterComboBox.SelectedItem as AdapterDescriptor;
            if (adapter == null)
            {
                MessageBox.Show(
                    Localization.T("select_adapter_first"),
                    Localization.T("main_window_title"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            SaveCurrentProfile();
            NetworkProfile profile = applicationSettings.Sets[selectedSetIndex].Profile;
            string validationMessage;
            if (!ValidateProfile(profile, out validationMessage))
            {
                MessageBox.Show(
                    validationMessage,
                    Localization.T("check_config_title"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            SetBusy(true);
            try
            {
                SetStatus(Localization.T("status_applying"));
                Application.DoEvents();
                ApplyResult result = NetworkConfigurationService.Apply(adapter, profile);
                SaveApplicationSettings(false);

                if (result.Success)
                {
                    SetStatus(Localization.F("status_success", adapter.Name));
                    if (!applicationSettings.AutoCloseActivation)
                    {
                        MessageBox.Show(
                            Localization.F(
                                "apply_success_message",
                                adapter.DisplayName,
                                GetIpModeText(profile),
                                GetDnsModeText(profile),
                                result.Message),
                            Localization.T("apply_success_title"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
                else
                {
                    SetStatus(Localization.T("status_failed"));
                    MessageBox.Show(
                        Localization.F("apply_failed_message", result.Message),
                        Localization.T("apply_failed_title"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                SetStatus(Localization.T("status_failed"));
                MessageBox.Show(
                    Localization.F("apply_exception_message", ex.Message),
                    Localization.T("apply_failed_title"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private string GetIpModeText(NetworkProfile profile)
        {
            if (!profile.ConfigureIp)
            {
                return Localization.T("mode_unchanged");
            }
            return Localization.T(
                profile.UseAutomaticIp ? "mode_automatic" : "mode_static");
        }

        private string GetDnsModeText(NetworkProfile profile)
        {
            if (!profile.ConfigureDns)
            {
                return Localization.T("mode_unchanged");
            }
            return Localization.T(
                profile.UseAutomaticDns ? "mode_automatic" : "mode_manual");
        }

        private bool ValidateProfile(NetworkProfile profile, out string message)
        {
            message = string.Empty;
            if (!profile.ConfigureIp && !profile.ConfigureDns)
            {
                message = Localization.T("at_least_one_config");
                return false;
            }

            if (profile.ConfigureIp && !profile.UseAutomaticIp)
            {
                if (!NetworkConfigurationService.IsValidIPv4(profile.IpAddress))
                {
                    message = Localization.T("invalid_ip");
                    ipAddressTextBox.SelectFirstEmptyOctet();
                    return false;
                }
                if (!NetworkConfigurationService.IsValidIPv4(profile.SubnetMask))
                {
                    message = Localization.T("invalid_mask");
                    subnetMaskTextBox.SelectFirstEmptyOctet();
                    return false;
                }
                if (!string.IsNullOrEmpty(profile.DefaultGateway) &&
                    !NetworkConfigurationService.IsValidIPv4(profile.DefaultGateway))
                {
                    message = Localization.T("invalid_gateway");
                    gatewayTextBox.SelectFirstEmptyOctet();
                    return false;
                }
            }

            if (profile.ConfigureDns && !profile.UseAutomaticDns)
            {
                if (!NetworkConfigurationService.IsValidIPv4(profile.PreferredDns))
                {
                    message = Localization.T("invalid_preferred_dns");
                    preferredDnsTextBox.SelectFirstEmptyOctet();
                    return false;
                }
                if (!string.IsNullOrEmpty(profile.AlternateDns) &&
                    !NetworkConfigurationService.IsValidIPv4(profile.AlternateDns))
                {
                    message = Localization.T("invalid_alternate_dns");
                    alternateDnsTextBox.SelectFirstEmptyOctet();
                    return false;
                }
                if (!string.IsNullOrEmpty(profile.AlternateDns) &&
                    string.Equals(
                        profile.PreferredDns,
                        profile.AlternateDns,
                        StringComparison.OrdinalIgnoreCase))
                {
                    message = Localization.T("duplicate_dns");
                    alternateDnsTextBox.SelectFirstEmptyOctet();
                    return false;
                }
            }

            return true;
        }

        private void SetBusy(bool busy)
        {
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
            activateButton.Enabled = !busy && adapterComboBox.SelectedItem != null;
            addSetButton.Enabled = !busy &&
                applicationSettings.Sets.Count < ApplicationSettings.MaximumSets;
            deleteSetButton.Enabled = !busy && applicationSettings.Sets.Count > 1;
            refreshAdaptersButton.Enabled = !busy;
            loadCurrentButton.Enabled = !busy && adapterComboBox.SelectedItem != null;
        }

        private void SettingsClicked(object sender, EventArgs e)
        {
            using (SettingsForm settingsForm = new SettingsForm(applicationSettings))
            {
                DialogResult result = settingsForm.ShowDialog(this);
                if (result == DialogResult.OK)
                {
                    SaveApplicationSettings(false);
                    SetStatus(Localization.T("status_settings_saved"));
                }
            }
        }

        private void SetStatus(string text)
        {
            statusLabel.Text = text;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams parameters = base.CreateParams;
                parameters.ExStyle |= WsExComposited;
                return parameters;
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (IsHandleCreated)
            {
                Invalidate(true);
            }

            if (WindowState == FormWindowState.Minimized &&
                Visible &&
                !hidingToTray &&
                !closingAfterSave)
            {
                hidingToTray = true;
                BeginInvoke(new MethodInvoker(HideToTray));
            }
        }

        private void MainFormClosing(object sender, FormClosingEventArgs e)
        {
            if (closingAfterSave)
            {
                return;
            }

            if (!explicitExitRequested &&
                e.CloseReason == CloseReason.UserClosing &&
                applicationSettings.CloseToTray)
            {
                e.Cancel = true;
                BeginInvoke(new MethodInvoker(HideToTray));
                return;
            }

            if (e.CloseReason == CloseReason.UserClosing &&
                applicationSettings.AskBeforeExit)
            {
                DialogResult exitConfirmation = MessageBox.Show(
                    Localization.T("exit_confirm_message"),
                    Localization.T("exit_confirm_title"),
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1);
                if (exitConfirmation != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }
            }

            autoSaveTimer.Stop();
            SaveCurrentProfile();
            try
            {
                SettingsStore.Save(applicationSettings);
                closingAfterSave = true;
            }
            catch (Exception ex)
            {
                DialogResult result = MessageBox.Show(
                    Localization.F(
                        "save_failed_exit",
                        Localization.F("save_failed_message", ex.Message)),
                    Localization.T("save_failed_title"),
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);
                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

        private void HideToTray()
        {
            if (!Visible)
            {
                trayIcon.Visible = true;
                hidingToTray = false;
                return;
            }

            autoSaveTimer.Stop();
            SaveCurrentProfile();
            SaveApplicationSettings(false);
            Hide();
            ShowInTaskbar = false;
            trayIcon.Visible = true;
            hidingToTray = false;
        }

        private void ShowFromTray()
        {
            trayIcon.Visible = false;
            ShowInTaskbar = true;
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
            BringToFront();
        }

        private void RequestExit()
        {
            explicitExitRequested = true;
            Close();
        }
    }
}
