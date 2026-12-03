using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuickIpSwitcher
{
    internal sealed class SettingsForm : Form
    {
        private readonly ApplicationSettings applicationSettings;
        private readonly CheckBox autoCloseActivationCheckBox;
        private readonly CheckBox askBeforeLoadCheckBox;
        private readonly CheckBox askBeforeExitCheckBox;
        private readonly CheckBox autoStartCheckBox;

        public SettingsForm(ApplicationSettings applicationSettings)
        {
            this.applicationSettings = applicationSettings;

            Text = Localization.T("settings_window_title");
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(540, 400);
            Font = UiTheme.BodyFont;
            BackColor = Color.White;

            try
            {
                Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch
            {
                Icon = SystemIcons.Application;
            }

            Panel heading = new Panel();
            heading.Dock = DockStyle.Top;
            heading.Height = 62;
            heading.BackColor = UiTheme.HeaderDark;
            Controls.Add(heading);

            Label title = new Label();
            title.AutoSize = true;
            Localization.Bind(title, "settings_title");
            title.Font = new Font(UiTheme.BodyFont.FontFamily, 15F, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.Location = new Point(22, 17);
            heading.Controls.Add(title);

            Label description = new Label();
            description.AutoSize = false;
            Localization.Bind(description, "settings_description");
            description.ForeColor = Color.FromArgb(99, 111, 128);
            description.Location = new Point(24, 76);
            description.Size = new Size(492, 24);
            Controls.Add(description);

            GroupBox promptGroup = new GroupBox();
            Localization.Bind(promptGroup, "prompt_group");
            promptGroup.Font = new Font(UiTheme.BodyFont.FontFamily, 9F, FontStyle.Bold);
            promptGroup.ForeColor = Color.FromArgb(52, 67, 87);
            promptGroup.Location = new Point(24, 108);
            promptGroup.Size = new Size(492, 126);
            Controls.Add(promptGroup);

            autoCloseActivationCheckBox = CreateOptionCheckBox(
                "option_hide_success",
                applicationSettings.AutoCloseActivation,
                28);
            promptGroup.Controls.Add(autoCloseActivationCheckBox);

            askBeforeLoadCheckBox = CreateOptionCheckBox(
                "option_ask_load",
                applicationSettings.AskBeforeLoadCurrent,
                58);
            promptGroup.Controls.Add(askBeforeLoadCheckBox);

            askBeforeExitCheckBox = CreateOptionCheckBox(
                "option_ask_exit",
                applicationSettings.AskBeforeExit,
                88);
            promptGroup.Controls.Add(askBeforeExitCheckBox);

            GroupBox startupGroup = new GroupBox();
            Localization.Bind(startupGroup, "startup_group");
            startupGroup.Font = new Font(UiTheme.BodyFont.FontFamily, 9F, FontStyle.Bold);
            startupGroup.ForeColor = Color.FromArgb(52, 67, 87);
            startupGroup.Location = new Point(24, 246);
            startupGroup.Size = new Size(492, 82);
            Controls.Add(startupGroup);

            autoStartCheckBox = new CheckBox();
            Localization.Bind(autoStartCheckBox, "auto_start");
            autoStartCheckBox.Font = new Font(UiTheme.BodyFont.FontFamily, 9.5F, FontStyle.Bold);
            autoStartCheckBox.Location = new Point(16, 23);
            autoStartCheckBox.Size = new Size(430, 26);
            autoStartCheckBox.Checked = StartupManager.IsEnabled();
            startupGroup.Controls.Add(autoStartCheckBox);

            Label note = new Label();
            note.AutoSize = false;
            Localization.Bind(note, "startup_note");
            note.ForeColor = Color.FromArgb(110, 122, 139);
            note.Location = new Point(35, 50);
            note.Size = new Size(438, 22);
            startupGroup.Controls.Add(note);

            Panel divider = new Panel();
            divider.BackColor = Color.FromArgb(226, 231, 238);
            divider.Location = new Point(0, 340);
            divider.Size = new Size(540, 1);
            Controls.Add(divider);

            Button cancelButton = UiTheme.CreateSecondaryButton("Cancel");
            Localization.Bind(cancelButton, "cancel");
            cancelButton.Location = new Point(344, 354);
            cancelButton.Size = new Size(82, 34);
            cancelButton.DialogResult = DialogResult.Cancel;
            Controls.Add(cancelButton);

            Button saveButton = UiTheme.CreatePrimaryButton("Save");
            Localization.Bind(saveButton, "save");
            saveButton.Location = new Point(434, 354);
            saveButton.Size = new Size(82, 34);
            saveButton.Click += SaveSettings;
            Controls.Add(saveButton);

            AcceptButton = saveButton;
            CancelButton = cancelButton;
            UiTheme.EnableDoubleBuffering(this);
            Localization.Apply(this);
        }

        private CheckBox CreateOptionCheckBox(string key, bool isChecked, int top)
        {
            CheckBox checkBox = new CheckBox();
            Localization.Bind(checkBox, key);
            checkBox.Font = new Font(UiTheme.BodyFont.FontFamily, 9.5F, FontStyle.Regular);
            checkBox.Location = new Point(16, top);
            checkBox.Size = new Size(454, 26);
            checkBox.Checked = isChecked;
            return checkBox;
        }

        private void SaveSettings(object sender, EventArgs e)
        {
            try
            {
                StartupManager.SetEnabled(autoStartCheckBox.Checked);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Localization.F("startup_save_failed", ex.Message),
                    Localization.T("settings_failed_title"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            applicationSettings.AutoCloseActivation = autoCloseActivationCheckBox.Checked;
            applicationSettings.AskBeforeLoadCurrent = askBeforeLoadCheckBox.Checked;
            applicationSettings.AskBeforeExit = askBeforeExitCheckBox.Checked;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
