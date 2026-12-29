using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace AowEmailWrapper.Helpers
{
    /// <summary>
    /// Builds the system tray icon by stamping a small green activity arrow (checking or sending) onto the
    /// underlying normal or waiting-envelope icon, and encodes it as a 32-bit BGRA .ico so alpha transparency
    /// and icons with more than 255 colours stay intact on Windows and under Wine.
    /// </summary>
    public static class TrayIconBuilder
    {
        private const int BadgeWidth = 9;
        private const int BadgeHeight = 9;

        private static readonly Color Outline = Color.FromArgb(255, 8, 42, 6);
        private static readonly Color Shadow = Color.FromArgb(255, 16, 168, 12);
        private static readonly Color Body = Color.FromArgb(255, 40, 224, 16);
        private static readonly Color Highlight = Color.FromArgb(255, 195, 255, 64);

        //9x9 downward arrow (Checking); Sending uses the same shape mirrored vertically
        private static readonly string[] DownArrow =
        {
            "..OOOOO..",
            "..OLLGO..",
            "..OLGDO..",
            "OOOLGDOOO",
            "OLLGGGDDO",
            ".OLGGDDO.",
            "..OLGDO..",
            "...OGO...",
            "....O...."
        };

        /// <summary>
        /// Returns a 32-bit ARGB copy of <paramref name="baseImage"/> with the checking (down) or sending (up)
        /// arrow badge drawn in the bottom-right corner. Other overlay values leave the base image untouched.
        /// </summary>
        public static Bitmap Compose(Bitmap baseImage, IconState overlay)
        {
            if (baseImage == null)
            {
                throw new ArgumentNullException(nameof(baseImage));
            }

            Bitmap canvas = new Bitmap(baseImage.Width, baseImage.Height, PixelFormat.Format32bppArgb);
            using (Graphics graphics = Graphics.FromImage(canvas))
            {
                graphics.CompositingMode = CompositingMode.SourceCopy;
                graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
                graphics.PixelOffsetMode = PixelOffsetMode.Half;
                graphics.DrawImage(
                    baseImage,
                    new Rectangle(0, 0, canvas.Width, canvas.Height),
                    new Rectangle(0, 0, baseImage.Width, baseImage.Height),
                    GraphicsUnit.Pixel);
            }

            if (overlay == IconState.Checking || overlay == IconState.Sending)
            {
                StampArrow(canvas, overlay == IconState.Sending);
            }

            return canvas;
        }

        /// <summary>Composes the tray bitmap and encodes it as a 32-bit <see cref="Icon"/>.</summary>
        public static Icon Build(Bitmap baseImage, IconState overlay)
        {
            using (Bitmap composed = Compose(baseImage, overlay))
            {
                return ToIcon(composed);
            }
        }

        /// <summary>Encodes a bitmap as an uncompressed 32-bit BGRA .ico stream and loads it as an <see cref="Icon"/>.</summary>
        public static Icon ToIcon(Bitmap bitmap)
        {
            byte[] bytes = EncodeIcon(bitmap);
            using (MemoryStream stream = new MemoryStream(bytes))
            {
                return new Icon(stream);
            }
        }

        /// <summary>
        /// Encodes a bitmap (up to 256x256) as a single-image 32-bit BGRA DIB .ico, matching the format of
        /// Main.resx's notifyIcon.Icon: ICONDIR + ICONDIRENTRY + 40-byte BITMAPINFOHEADER + bottom-up BGRA pixels
        /// + bottom-up 1bpp AND mask padded to 4-byte rows.
        /// </summary>
        public static byte[] EncodeIcon(Bitmap bitmap)
        {
            if (bitmap == null)
            {
                throw new ArgumentNullException(nameof(bitmap));
            }
            if (bitmap.Width < 1 || bitmap.Width > 256 || bitmap.Height < 1 || bitmap.Height > 256)
            {
                throw new ArgumentOutOfRangeException(nameof(bitmap), "Icon dimensions must be between 1 and 256 pixels.");
            }

            int width = bitmap.Width;
            int height = bitmap.Height;
            int xorBytes = width * height * 4;
            int andStride = ((width + 31) / 32) * 4;
            int andBytes = andStride * height;
            uint bytesInRes = (uint)(40 + xorBytes + andBytes);

            using (MemoryStream stream = new MemoryStream(22 + (int)bytesInRes))
            using (BinaryWriter writer = new BinaryWriter(stream))
            {
                //ICONDIR
                writer.Write((ushort)0);
                writer.Write((ushort)1);
                writer.Write((ushort)1);

                //ICONDIRENTRY
                writer.Write((byte)(width == 256 ? 0 : width));
                writer.Write((byte)(height == 256 ? 0 : height));
                writer.Write((byte)0);
                writer.Write((byte)0);
                writer.Write((ushort)1);
                writer.Write((ushort)32);
                writer.Write(bytesInRes);
                writer.Write((uint)22);

                //BITMAPINFOHEADER (height is doubled for XOR + AND masks)
                writer.Write((uint)40);
                writer.Write(width);
                writer.Write(height * 2);
                writer.Write((ushort)1);
                writer.Write((ushort)32);
                writer.Write((uint)0);
                writer.Write((uint)0);
                writer.Write(0);
                writer.Write(0);
                writer.Write((uint)0);
                writer.Write((uint)0);

                //XOR: bottom-up BGRA; clear RGB on transparent pixels so blending cannot pick up dark fringes
                for (int y = height - 1; y >= 0; y--)
                {
                    for (int x = 0; x < width; x++)
                    {
                        Color pixel = bitmap.GetPixel(x, y);
                        if (pixel.A == 0)
                        {
                            writer.Write((uint)0);
                        }
                        else
                        {
                            writer.Write(pixel.B);
                            writer.Write(pixel.G);
                            writer.Write(pixel.R);
                            writer.Write(pixel.A);
                        }
                    }
                }

                //AND: bottom-up 1bpp transparency mask (1 = transparent, 0 = opaque)
                byte[] maskRow = new byte[andStride];
                for (int y = height - 1; y >= 0; y--)
                {
                    Array.Clear(maskRow, 0, maskRow.Length);
                    for (int x = 0; x < width; x++)
                    {
                        if (bitmap.GetPixel(x, y).A == 0)
                        {
                            maskRow[x >> 3] |= (byte)(0x80 >> (x & 7));
                        }
                    }
                    writer.Write(maskRow);
                }

                writer.Flush();
                return stream.ToArray();
            }
        }

        private static void StampArrow(Bitmap canvas, bool upward)
        {
            int ox = Math.Max(0, canvas.Width - BadgeWidth);
            int oy = Math.Max(0, canvas.Height - BadgeHeight);

            for (int y = 0; y < BadgeHeight; y++)
            {
                string row = DownArrow[upward ? BadgeHeight - 1 - y : y];
                int py = oy + y;
                if (py >= canvas.Height)
                {
                    continue;
                }

                for (int x = 0; x < BadgeWidth; x++)
                {
                    int px = ox + x;
                    if (px >= canvas.Width)
                    {
                        continue;
                    }

                    Color? color = PaletteColor(row[x]);
                    if (color.HasValue)
                    {
                        canvas.SetPixel(px, py, color.Value);
                    }
                }
            }
        }

        private static Color? PaletteColor(char pixel)
        {
            switch (pixel)
            {
                case 'O': return Outline;
                case 'D': return Shadow;
                case 'G': return Body;
                case 'L': return Highlight;
                default: return null;
            }
        }
    }
}
