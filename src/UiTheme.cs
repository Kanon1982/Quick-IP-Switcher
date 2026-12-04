using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace QuickIpSwitcher
{
    internal static class UiTheme
    {
        public static readonly Color HeaderDark = Color.FromArgb(42, 105, 201);
        public static readonly Color HeaderLight = Color.FromArgb(101, 169, 241);
        public static readonly Color Accent = Color.FromArgb(35, 126, 231);
        public static readonly Color AccentHover = Color.FromArgb(24, 105, 202);
        public static readonly Color PageBackground = Color.FromArgb(242, 246, 251);
        public static readonly Color CardBorder = Color.FromArgb(205, 216, 230);
        public static readonly Color MutedText = Color.FromArgb(232, 241, 255);

        public static Font BodyFont
        {
            get
            {
                try
                {
                    return new Font("Microsoft YaHei UI", 8.5F, FontStyle.Regular);
                }
                catch
                {
                    return new Font("Microsoft YaHei", 8.5F, FontStyle.Regular);
                }
            }
        }

        public static Button CreatePrimaryButton(string text)
        {
            Button button = CreateBaseButton(text);
            button.BackColor = Accent;
            button.ForeColor = Color.White;
            button.FlatAppearance.BorderColor = Accent;
            button.FlatAppearance.MouseOverBackColor = AccentHover;
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(18, 89, 176);
            return button;
        }

        public static Button CreateSecondaryButton(string text)
        {
            Button button = CreateBaseButton(text);
            button.BackColor = Color.White;
            button.ForeColor = Color.FromArgb(45, 58, 75);
            button.FlatAppearance.BorderColor = Color.FromArgb(188, 201, 219);
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(238, 244, 252);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(224, 235, 249);
            return button;
        }

        public static void PaintHeaderBackground(
            Control control,
            PaintEventArgs e,
            Rectangle bounds)
        {
            using (SolidBrush background = new SolidBrush(HeaderDark))
            {
                e.Graphics.FillRectangle(background, bounds);
            }
        }

        public static void EnableDoubleBuffering(Control control)
        {
            if (control == null)
            {
                return;
            }

            try
            {
                PropertyInfo property = control.GetType().GetProperty(
                    "DoubleBuffered",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                if (property != null && property.CanWrite)
                {
                    property.SetValue(control, true, null);
                }
            }
            catch
            {
                // A few native-backed controls do not expose double buffering.
            }

            for (int i = 0; i < control.Controls.Count; i++)
            {
                EnableDoubleBuffering(control.Controls[i]);
            }
        }

        public static void DrawNetworkGlobe(
            Graphics graphics,
            Rectangle bounds,
            Color primary,
            Color accent)
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush fill = new SolidBrush(Color.FromArgb(220, 255, 255, 255)))
            using (Pen outline = new Pen(primary, 1.8F))
            using (Pen latitude = new Pen(Color.FromArgb(155, primary), 1.2F))
            {
                graphics.FillEllipse(fill, bounds);
                Rectangle inner = new Rectangle(
                    bounds.X + 1,
                    bounds.Y + 1,
                    bounds.Width - 2,
                    bounds.Height - 2);
                graphics.DrawEllipse(outline, inner);
                graphics.DrawEllipse(
                    latitude,
                    bounds.X + bounds.Width / 3,
                    bounds.Y + 1,
                    bounds.Width / 3,
                    bounds.Height - 2);
                graphics.DrawLine(
                    latitude,
                    bounds.X + 4,
                    bounds.Y + bounds.Height / 2,
                    bounds.Right - 4,
                    bounds.Y + bounds.Height / 2);
                graphics.DrawArc(
                    latitude,
                    bounds.X + 4,
                    bounds.Y + bounds.Height / 4,
                    bounds.Width - 8,
                    bounds.Height / 2,
                    0,
                    180);
            }

            using (SolidBrush node = new SolidBrush(accent))
            {
                graphics.FillEllipse(
                    node,
                    bounds.Right - 9,
                    bounds.Bottom - 10,
                    11,
                    11);
            }
        }

        private static Button CreateBaseButton(string text)
        {
            Button button = new Button();
            button.Text = text;
            button.Font = new Font(BodyFont.FontFamily, 8.5F, FontStyle.Bold);
            button.Height = 36;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            return button;
        }
    }
}
