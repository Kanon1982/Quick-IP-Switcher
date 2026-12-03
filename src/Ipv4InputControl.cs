using System;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace QuickIpSwitcher
{
    internal sealed class Ipv4InputControl : UserControl
    {
        private readonly TextBox[] octetTextBoxes;
        private bool updating;

        public Ipv4InputControl()
        {
            Height = 27;
            BorderStyle = BorderStyle.FixedSingle;
            BackColor = Color.White;
            Padding = new Padding(2, 1, 2, 1);
            Margin = new Padding(0, 3, 20, 3);
            Font = new Font("Consolas", 10F, FontStyle.Regular);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 7;
            layout.RowCount = 1;
            layout.Margin = new Padding(0);
            layout.Padding = new Padding(0);
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.Paint += PaintDots;
            Controls.Add(layout);

            octetTextBoxes = new TextBox[4];
            int column = 0;
            for (int i = 0; i < 4; i++)
            {
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
                TextBox textBox = new TextBox();
                textBox.BorderStyle = BorderStyle.None;
                textBox.BackColor = Color.White;
                textBox.ForeColor = Color.FromArgb(47, 60, 78);
                textBox.Font = new Font("Consolas", 10F, FontStyle.Regular);
                textBox.TextAlign = HorizontalAlignment.Center;
                textBox.MaxLength = 3;
                textBox.Margin = new Padding(0, 4, 0, 0);
                textBox.Tag = i;
                textBox.TextChanged += OctetTextChanged;
                textBox.KeyPress += OctetKeyPress;
                textBox.KeyDown += OctetKeyDown;
                textBox.Enter += delegate { Invalidate(); };
                textBox.Leave += delegate { Invalidate(); };
                layout.Controls.Add(textBox, column, 0);
                octetTextBoxes[i] = textBox;
                column++;

                if (i < 3)
                {
                    layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 9F));
                    column++;
                }
            }

            EnabledChanged += delegate { UpdateInputAppearance(); };
            Resize += delegate { Invalidate(); };
        }

        public new string Text
        {
            get
            {
                bool hasValue = false;
                for (int i = 0; i < octetTextBoxes.Length; i++)
                {
                    if (octetTextBoxes[i].TextLength > 0)
                    {
                        hasValue = true;
                        break;
                    }
                }

                if (!hasValue)
                {
                    return string.Empty;
                }

                StringBuilder value = new StringBuilder();
                for (int i = 0; i < octetTextBoxes.Length; i++)
                {
                    if (i > 0)
                    {
                        value.Append('.');
                    }
                    value.Append(octetTextBoxes[i].Text);
                }
                return value.ToString();
            }
            set
            {
                string[] parts = (value ?? string.Empty).Split('.');
                updating = true;
                try
                {
                    for (int i = 0; i < octetTextBoxes.Length; i++)
                    {
                        octetTextBoxes[i].Text = i < parts.Length
                            ? KeepDigits(parts[i], 3)
                            : string.Empty;
                    }
                }
                finally
                {
                    updating = false;
                }
                OnTextChanged(EventArgs.Empty);
            }
        }

        public void SelectFirstEmptyOctet()
        {
            for (int i = 0; i < octetTextBoxes.Length; i++)
            {
                if (octetTextBoxes[i].TextLength == 0)
                {
                    octetTextBoxes[i].Focus();
                    return;
                }
            }
            octetTextBoxes[0].Focus();
            octetTextBoxes[0].SelectAll();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            UpdateInputAppearance();
        }

        private void PaintDots(object sender, PaintEventArgs e)
        {
            using (Font dotFont = new Font("Consolas", 10F, FontStyle.Bold))
            using (SolidBrush dotBrush = new SolidBrush(Color.FromArgb(82, 96, 114)))
            {
                for (int i = 0; i < octetTextBoxes.Length - 1; i++)
                {
                    float centerX =
                        (octetTextBoxes[i].Right + octetTextBoxes[i + 1].Left) / 2F;
                    SizeF dotSize = e.Graphics.MeasureString(".", dotFont);
                    e.Graphics.DrawString(
                        ".",
                        dotFont,
                        dotBrush,
                        centerX - (dotSize.Width / 2F),
                        (ClientSize.Height - dotSize.Height) / 2F - 1F);
                }
            }
        }

        private void OctetTextChanged(object sender, EventArgs e)
        {
            if (updating)
            {
                return;
            }

            TextBox textBox = sender as TextBox;
            if (textBox == null)
            {
                return;
            }

            string digits = KeepDigits(textBox.Text, 3);
            if (!string.Equals(textBox.Text, digits, StringComparison.Ordinal))
            {
                int selectionStart = textBox.SelectionStart;
                updating = true;
                try
                {
                    textBox.Text = digits;
                    textBox.SelectionStart = Math.Min(selectionStart, digits.Length);
                }
                finally
                {
                    updating = false;
                }
            }

            OnTextChanged(EventArgs.Empty);

            int octetIndex = (int)textBox.Tag;
            if (digits.Length == 3 && octetIndex < octetTextBoxes.Length - 1)
            {
                octetTextBoxes[octetIndex + 1].Focus();
                octetTextBoxes[octetIndex + 1].SelectAll();
            }
        }

        private void OctetKeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox == null)
            {
                return;
            }

            if (e.KeyChar == '.')
            {
                int octetIndex = (int)textBox.Tag;
                if (octetIndex < octetTextBoxes.Length - 1)
                {
                    octetTextBoxes[octetIndex + 1].Focus();
                    octetTextBoxes[octetIndex + 1].SelectAll();
                }
                e.Handled = true;
                return;
            }

            if (!char.IsDigit(e.KeyChar) &&
                e.KeyChar != '\b' &&
                e.KeyChar != '\u001b' &&
                e.KeyChar != '\u0001' &&
                e.KeyChar != '\u0003' &&
                e.KeyChar != '\u0016' &&
                e.KeyChar != '\u0018')
            {
                e.Handled = true;
            }
        }

        private void OctetKeyDown(object sender, KeyEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox == null)
            {
                return;
            }

            int octetIndex = (int)textBox.Tag;
            if (e.KeyCode == Keys.Back &&
                textBox.SelectionStart == 0 &&
                textBox.SelectionLength == 0 &&
                octetIndex > 0)
            {
                TextBox previous = octetTextBoxes[octetIndex - 1];
                previous.Focus();
                previous.SelectionStart = previous.TextLength;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Right &&
                textBox.SelectionStart >= textBox.TextLength &&
                octetIndex < octetTextBoxes.Length - 1)
            {
                octetTextBoxes[octetIndex + 1].Focus();
                octetTextBoxes[octetIndex + 1].SelectionStart = 0;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Left &&
                textBox.SelectionStart == 0 &&
                octetIndex > 0)
            {
                TextBox previous = octetTextBoxes[octetIndex - 1];
                previous.Focus();
                previous.SelectionStart = previous.TextLength;
                e.SuppressKeyPress = true;
            }
        }

        private void UpdateInputAppearance()
        {
            Color backgroundColor = Enabled
                ? Color.White
                : Color.FromArgb(244, 246, 249);
            BackColor = backgroundColor;
            for (int i = 0; i < octetTextBoxes.Length; i++)
            {
                octetTextBoxes[i].Enabled = Enabled;
                octetTextBoxes[i].BackColor = backgroundColor;
            }
            Invalidate();
        }

        private static string KeepDigits(string value, int maximumLength)
        {
            StringBuilder result = new StringBuilder();
            string text = value ?? string.Empty;
            for (int i = 0; i < text.Length && result.Length < maximumLength; i++)
            {
                if (char.IsDigit(text[i]))
                {
                    result.Append(text[i]);
                }
            }
            return result.ToString();
        }
    }
}
