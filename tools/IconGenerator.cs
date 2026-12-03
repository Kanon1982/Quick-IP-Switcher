using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

internal static class IconGenerator
{
    private static void Main(string[] args)
    {
        string outputPath = args.Length > 0 ? args[0] : "QuickIpSwitcher.ico";
        int[] sizes = new int[] { 16, 32, 48, 256 };
        byte[][] images = new byte[sizes.Length][];

        for (int i = 0; i < sizes.Length; i++)
        {
            images[i] = Render(sizes[i]);
        }

        string directory = Path.GetDirectoryName(Path.GetFullPath(outputPath));
        Directory.CreateDirectory(directory);

        using (FileStream stream = File.Create(outputPath))
        using (BinaryWriter writer = new BinaryWriter(stream))
        {
            writer.Write((ushort)0);
            writer.Write((ushort)1);
            writer.Write((ushort)sizes.Length);

            int offset = 6 + (sizes.Length * 16);
            for (int i = 0; i < sizes.Length; i++)
            {
                int size = sizes[i];
                writer.Write((byte)(size == 256 ? 0 : size));
                writer.Write((byte)(size == 256 ? 0 : size));
                writer.Write((byte)0);
                writer.Write((byte)0);
                writer.Write((ushort)1);
                writer.Write((ushort)32);
                writer.Write(images[i].Length);
                writer.Write(offset);
                offset += images[i].Length;
            }

            for (int i = 0; i < images.Length; i++)
            {
                writer.Write(images[i]);
            }
        }
    }

    private static byte[] Render(int size)
    {
        using (Bitmap bitmap = new Bitmap(size, size, PixelFormat.Format32bppArgb))
        using (Graphics graphics = Graphics.FromImage(bitmap))
        using (MemoryStream stream = new MemoryStream())
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.Clear(Color.Transparent);

            float inset = Math.Max(1F, size * 0.06F);
            RectangleF circle = new RectangleF(
                inset,
                inset,
                size - (inset * 2F),
                size - (inset * 2F));

            using (LinearGradientBrush background = new LinearGradientBrush(
                circle,
                Color.FromArgb(45, 115, 215),
                Color.FromArgb(96, 174, 244),
                LinearGradientMode.ForwardDiagonal))
            {
                graphics.FillEllipse(background, circle);
            }

            float border = Math.Max(0.8F, size * 0.025F);
            using (Pen outline = new Pen(Color.FromArgb(210, 255, 255, 255), border))
            {
                RectangleF globe = new RectangleF(
                    size * 0.24F,
                    size * 0.17F,
                    size * 0.52F,
                    size * 0.58F);
                graphics.DrawEllipse(outline, globe);
                graphics.DrawEllipse(
                    outline,
                    size * 0.37F,
                    size * 0.17F,
                    size * 0.26F,
                    size * 0.58F);
                graphics.DrawLine(
                    outline,
                    size * 0.25F,
                    size * 0.46F,
                    size * 0.75F,
                    size * 0.46F);
                graphics.DrawArc(
                    outline,
                    size * 0.26F,
                    size * 0.27F,
                    size * 0.48F,
                    size * 0.36F,
                    0F,
                    180F);
            }

            float nodeSize = Math.Max(2.5F, size * 0.19F);
            using (SolidBrush node = new SolidBrush(Color.FromArgb(85, 205, 126)))
            {
                graphics.FillEllipse(
                    node,
                    size - nodeSize - (size * 0.05F),
                    size - nodeSize - (size * 0.06F),
                    nodeSize,
                    nodeSize);
            }

            bitmap.Save(stream, ImageFormat.Png);
            return stream.ToArray();
        }
    }
}
