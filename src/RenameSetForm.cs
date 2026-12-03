using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuickIpSwitcher
{
    internal sealed class RenameSetForm : Form
    {
        private readonly TextBox nameTextBox;
        private readonly Label errorLabel;

        public RenameSetForm(string currentName)
        {
            Text = Localization.T("rename_window_title");
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(430, 204);
            Font = UiTheme.BodyFont;
            BackColor = Color.White;
            NewName = string.Empty;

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
            heading.Height = 54;
            heading.BackColor = UiTheme.HeaderDark;
            Controls.Add(heading);

            Label title = new Label();
            title.AutoSize = true;
            Localization.Bind(title, "rename_title");
            title.Font = new Font(UiTheme.BodyFont.FontFamily, 14F, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.Location = new Point(20, 13);
            heading.Controls.Add(title);

            Label prompt = new Label();
            prompt.AutoSize = false;
            Localization.Bind(prompt, "rename_prompt");
            prompt.ForeColor = Color.FromArgb(91, 104, 121);
            prompt.Location = new Point(22, 72);
            prompt.Size = new Size(386, 22);
            Controls.Add(prompt);

            nameTextBox = new TextBox();
            nameTextBox.Location = new Point(22, 99);
            nameTextBox.Size = new Size(386, 27);
            nameTextBox.Font = new Font(UiTheme.BodyFont.FontFamily, 10F, FontStyle.Regular);
            nameTextBox.MaxLength = 24;
            nameTextBox.Text = currentName ?? string.Empty;
            nameTextBox.SelectAll();
            Controls.Add(nameTextBox);

            errorLabel = new Label();
            errorLabel.AutoSize = false;
            errorLabel.Text = string.Empty;
            errorLabel.ForeColor = Color.FromArgb(190, 48, 48);
            errorLabel.Location = new Point(22, 130);
            errorLabel.Size = new Size(386, 22);
            Controls.Add(errorLabel);

            Button cancelButton = UiTheme.CreateSecondaryButton("Cancel");
            Localization.Bind(cancelButton, "cancel");
            cancelButton.Location = new Point(234, 158);
            cancelButton.Size = new Size(82, 32);
            cancelButton.DialogResult = DialogResult.Cancel;
            Controls.Add(cancelButton);

            Button saveButton = UiTheme.CreatePrimaryButton("Save");
            Localization.Bind(saveButton, "save");
            saveButton.Location = new Point(326, 158);
            saveButton.Size = new Size(82, 32);
            saveButton.Click += SaveName;
            Controls.Add(saveButton);

            AcceptButton = saveButton;
            CancelButton = cancelButton;
            UiTheme.EnableDoubleBuffering(this);
            Localization.Apply(this);
        }

        public string NewName { get; private set; }

        private void SaveName(object sender, EventArgs e)
        {
            string name = nameTextBox.Text.Trim();
            if (name.Length == 0)
            {
                errorLabel.Text = Localization.T("name_empty");
                nameTextBox.Focus();
                return;
            }

            NewName = name;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
