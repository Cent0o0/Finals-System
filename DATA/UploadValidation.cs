using System.IO;
using System.Runtime.InteropServices;

namespace Barangay_E_Service_System.DATA
{
    internal static class UploadValidation
    {
        internal const int MaxFileBytes = 5 * 1024 * 1024;

        internal static byte[] ReadFile(string path, bool pictureOnly = false)
        {
            string fileName = Path.GetFileName(path);
            if (string.IsNullOrWhiteSpace(fileName) || fileName.Length > 255)
                throw new IOException("The filename must contain 1 to 255 characters.");

            string extension = Path.GetExtension(fileName).ToLowerInvariant();
            ReadOnlySpan<byte> signature = extension switch
            {
                ".jpg" or ".jpeg" => new byte[] { 0xFF, 0xD8, 0xFF },
                ".png" => new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A },
                ".pdf" when !pictureOnly => "%PDF-"u8,
                ".bmp" when pictureOnly => "BM"u8,
                _ => throw new IOException("This type of file is unsupported.")
            };

            using var stream = File.OpenRead(path);
            long length = stream.Length;
            if (length == 0 || length > MaxFileBytes)
                throw new IOException("Each file must contain data and be 5 MB or less.");

            byte[] data = new byte[(int)length];
            stream.ReadExactly(data);
            if (!data.AsSpan().StartsWith(signature))
                throw new IOException("The file contents do not match its extension.");

            if (extension == ".pdf")
            {
                // A complete PDF includes a cross-reference offset and an end marker.
                ReadOnlySpan<byte> contents = data;
                int end = contents.LastIndexOf("%%EOF"u8);
                int offsetStart = end >= 0 ? contents[..end].LastIndexOf("startxref"u8) : -1;
                if (offsetStart < 0 || !int.TryParse(System.Text.Encoding.ASCII.GetString(
                    contents[(offsetStart + 9)..end]).Trim(), out int offset) || offset < 0 || offset >= offsetStart)
                    throw new IOException("The PDF appears incomplete or damaged.");

                // The offset points to either the cross-reference table or a stream object.
                if (!contents[offset..].StartsWith("xref"u8) &&
                    (contents[offset] < (byte)'0' || contents[offset] > (byte)'9'))
                    throw new IOException("The PDF has an invalid cross-reference.");
            }
            else
            {
                if (extension == ".png" && !data.AsSpan().EndsWith(
                    new byte[] { 0x49, 0x45, 0x4E, 0x44, 0xAE, 0x42, 0x60, 0x82 }))
                    throw new IOException("The PNG appears incomplete or damaged.");

                if (extension is ".jpg" or ".jpeg" && !data.AsSpan().EndsWith(new byte[] { 0xFF, 0xD9 }))
                    throw new IOException("The JPEG appears incomplete or damaged.");

                using Image? image = TryDecodePicture(data);
                if (image == null)
                    throw new IOException("The image is damaged or its dimensions are too large.");
            }
            return data;
        }

        internal static Image? TryDecodePicture(byte[] data)
        {
            if (data.Length == 0 || data.Length > MaxFileBytes)
                return null;

            try
            {
                using var stream = new MemoryStream(data, writable: false);
                using Image image = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: true);
                if ((long)image.Width * image.Height > 20_000_000)
                    return null;
                return new Bitmap(image);
            }
            catch (ArgumentException) { return null; }
            catch (ExternalException) { return null; }
            catch (OutOfMemoryException) { return null; }
        }
    }
}

