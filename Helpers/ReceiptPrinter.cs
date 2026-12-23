using System.Drawing.Printing;
using CafeManagement.Models;

namespace CafeManagement.Helpers
{
    public static class ReceiptPrinter
    {
        public static void ShowPreview(
            IWin32Window owner,
            int orderId,
            string tableName,
            DateTime paidAt,
            List<OrderItem> items,
            long totalAmount,
            long? cashGiven = null,
            string paymentMethod = "Cash",
            string? cashierName = null,
            int discountPercent = 0,
            long discountAmount = 0)
        {
            try
            {
                int noteRows = items.Count(i => !string.IsNullOrWhiteSpace(i.Note));
                int extraHeight = (cashGiven.HasValue && paymentMethod == "Cash" ? 45 : 0)
                    + (string.IsNullOrWhiteSpace(cashierName) ? 0 : 18)
                    + (discountAmount > 0 ? 40 : 0)
                    + noteRows * 16;
                int dynamicHeight = Math.Max(360, 290 + extraHeight + items.Count * 28);

                using var doc = new PrintDocument();
                doc.DocumentName = $"HoaDon_{orderId}";
                doc.DefaultPageSettings.PaperSize = new PaperSize("Receipt", 320, dynamicHeight);
                doc.DefaultPageSettings.Margins = new Margins(12, 12, 12, 12);

                doc.PrintPage += (_, e) =>
                {
                    if (e.Graphics == null) return;
                    DrawReceipt(e.Graphics, e.PageBounds.Width, orderId, tableName, paidAt, items, totalAmount, cashGiven, paymentMethod, cashierName, discountPercent, discountAmount);
                    e.HasMorePages = false;
                };

                using var preview = new PrintPreviewDialog
                {
                    Document = doc,
                    Text = $"Xem trước hóa đơn #{orderId}",
                    Width = 480,
                    Height = 660,
                    StartPosition = FormStartPosition.CenterParent,
                    UseAntiAlias = true,
                };
                preview.PrintPreviewControl.Zoom = 1.0;
                preview.ShowDialog(owner);
            }
            catch (InvalidPrinterException)
            {
                ToastForm.Warning("Máy chưa cài máy in mặc định để xem/in hóa đơn.");
            }
            catch (Exception ex)
            {
                ToastForm.Error("Không thể mở bản xem trước hóa đơn: " + ex.Message);
            }
        }

        private static void DrawReceipt(
            Graphics g,
            int pageWidth,
            int orderId,
            string tableName,
            DateTime paidAt,
            List<OrderItem> items,
            long totalAmount,
            long? cashGiven,
            string paymentMethod,
            string? cashierName,
            int discountPercent,
            long discountAmount)
        {
            float margin = 16f;
            float contentW = pageWidth - margin * 2;
            float y = 18f;

            using var titleFont = new Font("Segoe UI", 13f, FontStyle.Bold);
            using var subFont = new Font("Segoe UI", 9f, FontStyle.Bold);
            using var bodyFont = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            using var boldFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            using var totalFont = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            using var italicFont = new Font("Segoe UI", 8f, FontStyle.Italic);

            using var darkBrush = new SolidBrush(Theme.TextDark);
            using var mutedBrush = new SolidBrush(Theme.TextMuted);
            using var accentBrush = new SolidBrush(Theme.CaramelDark);
            using var dashPen = new Pen(Color.FromArgb(180, 165, 150), 1f)
            {
                DashStyle = System.Drawing.Drawing2D.DashStyle.Dash,
            };

            using var sfCenter = new StringFormat { Alignment = StringAlignment.Center };
            using var sfRight = new StringFormat { Alignment = StringAlignment.Far };
            using var sfLeftClip = new StringFormat
            {
                Alignment = StringAlignment.Near,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap,
            };

            void DrawDivider()
            {
                y += 4;
                g.DrawLine(dashPen, margin, y, pageWidth - margin, y);
                y += 8;
            }

            // Header
            g.DrawString("CAFE MANAGER", titleFont, darkBrush, new RectangleF(margin, y, contentW, 24), sfCenter);
            y += 24;
            g.DrawString("HÓA ĐƠN THANH TOÁN", subFont, accentBrush, new RectangleF(margin, y, contentW, 18), sfCenter);
            y += 20;

            DrawDivider();

            // Metadata
            g.DrawString($"Mã đơn: #{orderId}", boldFont, darkBrush, margin, y);
            g.DrawString(paidAt.ToString("dd/MM/yyyy HH:mm"), bodyFont, mutedBrush,
                new RectangleF(margin, y, contentW, 18), sfRight);
            y += 18;
            g.DrawString($"Bàn: {tableName}", bodyFont, darkBrush, margin, y);
            y += 18;
            if (!string.IsNullOrWhiteSpace(cashierName))
            {
                g.DrawString($"Thu ngân: {cashierName}", bodyFont, darkBrush, margin, y);
                y += 18;
            }

            DrawDivider();

            // Table columns
            float colNameW = contentW * 0.54f;
            float colQtyX = margin + colNameW;
            float colQtyW = contentW * 0.14f;
            float colSubX = colQtyX + colQtyW;
            float colSubW = contentW - colNameW - colQtyW;

            g.DrawString("Món", boldFont, mutedBrush, margin, y);
            g.DrawString("SL", boldFont, mutedBrush, new RectangleF(colQtyX, y, colQtyW, 18), sfCenter);
            g.DrawString("Thành tiền", boldFont, mutedBrush, new RectangleF(colSubX, y, colSubW, 18), sfRight);
            y += 20;

            foreach (var item in items)
            {
                g.DrawString(item.MenuItemName, bodyFont, darkBrush,
                    new RectangleF(margin, y, colNameW - 4, 18), sfLeftClip);
                g.DrawString(item.Quantity.ToString(), bodyFont, darkBrush,
                    new RectangleF(colQtyX, y, colQtyW, 18), sfCenter);
                g.DrawString($"{item.Subtotal:N0}", bodyFont, darkBrush,
                    new RectangleF(colSubX, y, colSubW, 18), sfRight);
                y += 20;

                if (!string.IsNullOrWhiteSpace(item.Note))
                {
                    g.DrawString($"  ↳ {item.Note}", italicFont, mutedBrush,
                        new RectangleF(margin, y - 2, contentW, 16), sfLeftClip);
                    y += 16;
                }
            }

            DrawDivider();

            // Totals
            if (discountAmount > 0)
            {
                long subtotal = totalAmount + discountAmount;
                g.DrawString("Tạm tính:", bodyFont, mutedBrush, margin, y);
                g.DrawString($"{subtotal:N0} ₫", bodyFont, darkBrush,
                    new RectangleF(margin, y, contentW, 18), sfRight);
                y += 18;

                string discountLabel = discountPercent > 0 ? $"Giảm giá ({discountPercent}%):" : "Giảm giá:";
                g.DrawString(discountLabel, bodyFont, mutedBrush, margin, y);
                g.DrawString($"-{discountAmount:N0} ₫", bodyFont, darkBrush,
                    new RectangleF(margin, y, contentW, 18), sfRight);
                y += 20;
            }

            g.DrawString("TỔNG CỘNG:", totalFont, darkBrush, margin, y);
            g.DrawString($"{totalAmount:N0} ₫", totalFont, accentBrush,
                new RectangleF(margin, y, contentW, 22), sfRight);
            y += 24;

            string methodLabel = string.Equals(paymentMethod, "Transfer", StringComparison.OrdinalIgnoreCase)
                ? "Chuyển khoản"
                : "Tiền mặt";
            g.DrawString("Phương thức:", bodyFont, mutedBrush, margin, y);
            g.DrawString(methodLabel, bodyFont, darkBrush,
                new RectangleF(margin, y, contentW, 18), sfRight);
            y += 18;

            if (cashGiven.HasValue && !string.Equals(paymentMethod, "Transfer", StringComparison.OrdinalIgnoreCase))
            {
                long change = Math.Max(0, cashGiven.Value - totalAmount);
                g.DrawString("Tiền khách đưa:", bodyFont, mutedBrush, margin, y);
                g.DrawString($"{cashGiven.Value:N0} ₫", bodyFont, darkBrush,
                    new RectangleF(margin, y, contentW, 18), sfRight);
                y += 18;

                g.DrawString("Tiền thối lại:", bodyFont, mutedBrush, margin, y);
                g.DrawString($"{change:N0} ₫", boldFont, darkBrush,
                    new RectangleF(margin, y, contentW, 18), sfRight);
                y += 20;
            }

            DrawDivider();

            // Footer
            g.DrawString("Cảm ơn quý khách & hẹn gặp lại!", italicFont, mutedBrush,
                new RectangleF(margin, y, contentW, 18), sfCenter);
        }
    }
}
