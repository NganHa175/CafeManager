namespace CafeManagement.Helpers
{
    public static class ImageHelper
    {
        public static string MenuImagesFolder => Path.Combine(AppContext.BaseDirectory, "Images", "Menu");

        /// <summary>
        /// Sao chép ảnh món vào thư mục Images/Menu cạnh file thực thi và trả về đường dẫn tương đối.
        /// </summary>
        public static string SaveMenuImage(string sourceFilePath)
        {
            Directory.CreateDirectory(MenuImagesFolder);
            string ext = Path.GetExtension(sourceFilePath);
            if (string.IsNullOrWhiteSpace(ext)) ext = ".png";
            string fileName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
            string destPath = Path.Combine(MenuImagesFolder, fileName);
            File.Copy(sourceFilePath, destPath, overwrite: true);
            return Path.Combine("Images", "Menu", fileName);
        }

        /// <summary>
        /// Tải ảnh vào bộ nhớ (không giữ khóa file trên đĩa). Trả về null nếu không tồn tại hoặc lỗi.
        /// </summary>
        public static Image? LoadImageSafe(string? storedPath)
        {
            if (string.IsNullOrWhiteSpace(storedPath)) return null;

            string fullPath = Path.IsPathRooted(storedPath)
                ? storedPath
                : Path.Combine(AppContext.BaseDirectory, storedPath);

            if (!File.Exists(fullPath)) return null;

            try
            {
                byte[] bytes = File.ReadAllBytes(fullPath);
                using var ms = new MemoryStream(bytes);
                using var original = Image.FromStream(ms);
                return new Bitmap(original);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Xóa an toàn file ảnh món cũ (chỉ xóa nếu nằm trong thư mục MenuImagesFolder).
        /// </summary>
        public static void DeleteMenuImageSafe(string? storedPath)
        {
            if (string.IsNullOrWhiteSpace(storedPath)) return;

            try
            {
                string fullPath = Path.IsPathRooted(storedPath)
                    ? Path.GetFullPath(storedPath)
                    : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, storedPath));

                string baseFolder = Path.GetFullPath(MenuImagesFolder)
                    .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                    + Path.DirectorySeparatorChar;

                if (!fullPath.StartsWith(baseFolder, StringComparison.OrdinalIgnoreCase))
                    return;

                if (File.Exists(fullPath))
                    File.Delete(fullPath);
            }
            catch
            {
                // Bỏ qua lỗi I/O khi dọn ảnh cũ để không làm gián đoạn nghiệp vụ chính
            }
        }

        /// <summary>
        /// Thay ảnh mới cho PictureBox và giải phóng ảnh cũ để tránh rò rỉ tài nguyên GDI+.
        /// </summary>
        public static void SetPictureBoxImage(PictureBox pictureBox, Image? newImage)
        {
            var old = pictureBox.Image;
            pictureBox.Image = newImage;
            old?.Dispose();
        }

        /// <summary>
        /// Tạo ảnh mặc định nhẹ (nền kem + biểu tượng tách cà phê) khi món chưa có ảnh riêng.
        /// </summary>
        public static Bitmap CreatePlaceholderImage(int width = 80, int height = 80)
        {
            var bmp = new Bitmap(width, height);
            using var g = Graphics.FromImage(bmp);
            g.Clear(Theme.Cream);
            using var borderPen = new Pen(Theme.Border, 1f);
            g.DrawRectangle(borderPen, 0, 0, width - 1, height - 1);
            float fontSize = Math.Max(12f, Math.Min(width, height) * 0.36f);
            using var font = new Font("Segoe UI Emoji", fontSize, FontStyle.Regular);
            using var brush = new SolidBrush(Theme.TextMuted);
            using var sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
            };
            g.DrawString("☕", font, brush, new RectangleF(0, 0, width, height), sf);
            return bmp;
        }
    }
}
