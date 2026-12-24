using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using CafeManagement.Helpers;

namespace CafeManagement.Forms.Statistics
{
    public sealed class RevenueExportPreviewDialog : Form
    {
        private readonly DataTable _ordersTable;
        private readonly DateTime _fromDate;
        private readonly DateTime _toDate;
        private readonly long _totalRevenue;
        private readonly int _orderCount;
        private readonly long _avgRevenue;
        private readonly DataGridView _dgvPreview;

        public RevenueExportPreviewDialog(
            DataTable ordersTable,
            DateTime fromDate,
            DateTime toDate,
            long totalRevenue,
            int orderCount,
            long avgRevenue)
        {
            _ordersTable = ordersTable;
            _fromDate = fromDate;
            _toDate = toDate;
            _totalRevenue = totalRevenue;
            _orderCount = orderCount;
            _avgRevenue = avgRevenue;

            Text = "Xem trước báo cáo doanh thu";
            Size = new Size(920, 620);
            MinimumSize = new Size(760, 500);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Theme.Cream;
            Padding = new Padding(20, 16, 20, 16);

            var lblTitle = new Label
            {
                Text = "Xem trước báo cáo doanh thu",
                Font = Theme.MakeFont(16f, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Dock = DockStyle.Top,
                Height = 36,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            var lblPeriod = new Label
            {
                Text = $"Khoảng thời gian: {fromDate:dd/MM/yyyy} — {toDate:dd/MM/yyyy}   •   Ngày lập: {DateTime.Now:dd/MM/yyyy HH:mm}",
                Font = Theme.MakeFont(9.5f),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Top,
                Height = 26,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            var tlpSummary = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 86,
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(0, 8, 0, 10),
                BackColor = Color.Transparent,
            };
            tlpSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tlpSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tlpSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));

            var c1 = MakeSummaryCard("Tổng doanh thu", $"{totalRevenue:N0} ₫", Theme.Caramel);
            var c2 = MakeSummaryCard("Số đơn đã thanh toán", $"{orderCount} đơn", Theme.TextDark);
            var c3 = MakeSummaryCard("Trung bình / đơn", $"{avgRevenue:N0} ₫", Theme.TextDark);
            c3.Margin = new Padding(0);

            tlpSummary.Controls.Add(c1, 0, 0);
            tlpSummary.Controls.Add(c2, 1, 0);
            tlpSummary.Controls.Add(c3, 2, 0);

            var pnlGridCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Border,
                Padding = new Padding(1),
            };

            _dgvPreview = new DataGridView
            {
                Dock = DockStyle.Fill,
                DataSource = _ordersTable,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Theme.Border,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 38,
            };
            _dgvPreview.RowTemplate.Height = 34;
            _dgvPreview.ColumnHeadersDefaultCellStyle.BackColor = Theme.HeaderBack;
            _dgvPreview.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextMuted;
            _dgvPreview.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.HeaderBack;
            _dgvPreview.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.TextMuted;
            _dgvPreview.ColumnHeadersDefaultCellStyle.Font = Theme.MakeFont(9f, FontStyle.Bold);
            _dgvPreview.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            _dgvPreview.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            _dgvPreview.DefaultCellStyle.Font = Theme.MakeFont(9f);
            _dgvPreview.DefaultCellStyle.ForeColor = Theme.TextDark;
            _dgvPreview.DefaultCellStyle.SelectionBackColor = Theme.SelectedRow;
            _dgvPreview.DefaultCellStyle.SelectionForeColor = Theme.TextDark;
            _dgvPreview.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            _dgvPreview.DefaultCellStyle.WrapMode = DataGridViewTriState.False;

            pnlGridCard.Controls.Add(_dgvPreview);

            var pnlFooter = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 52,
                Padding = new Padding(0, 12, 0, 0),
                BackColor = Color.Transparent,
            };

            var btnClose = new Button
            {
                Text = "Đóng",
                Dock = DockStyle.Left,
                Width = 104,
                DialogResult = DialogResult.Cancel,
            };
            Theme.Outline(btnClose, Theme.TextMuted);

            var btnExportCsv = new Button
            {
                Text = "Xuất file CSV",
                Dock = DockStyle.Right,
                Width = 150,
                DialogResult = DialogResult.OK,
            };
            Theme.Primary(btnExportCsv);
            btnExportCsv.BackColor = Color.FromArgb(46, 125, 50);
            btnExportCsv.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 98, 39);

            var pnlGap = new Panel { Dock = DockStyle.Right, Width = 10 };

            var btnPrintA4 = new Button
            {
                Text = "Xem bản in A4 / Lưu PDF",
                Dock = DockStyle.Right,
                Width = 200,
            };
            Theme.Outline(btnPrintA4, Theme.Caramel);
            btnPrintA4.Click += (_, _) => ShowA4PrintPreview();

            pnlFooter.Controls.Add(btnClose);
            pnlFooter.Controls.Add(btnPrintA4);
            pnlFooter.Controls.Add(pnlGap);
            pnlFooter.Controls.Add(btnExportCsv);

            Controls.Add(pnlGridCard);
            Controls.Add(pnlFooter);
            Controls.Add(tlpSummary);
            Controls.Add(lblPeriod);
            Controls.Add(lblTitle);

            AcceptButton = btnExportCsv;
            CancelButton = btnClose;

            Shown += (_, _) => FormatPreviewColumns();
        }

        private static Panel MakeSummaryCard(string title, string value, Color valueColor)
        {
            var border = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Border,
                Padding = new Padding(1),
                Margin = new Padding(0, 0, 10, 0),
            };
            var body = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(12, 8, 12, 8),
            };
            var lblT = new Label
            {
                Text = title,
                Font = Theme.MakeFont(8.5f),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Top,
                Height = 20,
            };
            var lblV = new Label
            {
                Text = value,
                Font = Theme.MakeFont(13f, FontStyle.Bold),
                ForeColor = valueColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
            };
            body.Controls.Add(lblV);
            body.Controls.Add(lblT);
            border.Controls.Add(body);
            return border;
        }

        private void FormatPreviewColumns()
        {
            void FormatMoney(string colName)
            {
                if (_dgvPreview.Columns[colName] is DataGridViewColumn col)
                {
                    col.DefaultCellStyle.Format = "N0";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }

            FormatMoney("Giảm Giá");
            FormatMoney("Tổng Tiền");

            if (_dgvPreview.Columns["Mã Đơn"] != null) _dgvPreview.Columns["Mã Đơn"].FillWeight = 9;
            if (_dgvPreview.Columns["Tên Bàn"] != null) _dgvPreview.Columns["Tên Bàn"].FillWeight = 13;
            if (_dgvPreview.Columns["Thu Ngân"] != null) _dgvPreview.Columns["Thu Ngân"].FillWeight = 18;
            if (_dgvPreview.Columns["Phương Thức"] != null) _dgvPreview.Columns["Phương Thức"].FillWeight = 14;
            if (_dgvPreview.Columns["Giảm Giá"] != null) _dgvPreview.Columns["Giảm Giá"].FillWeight = 12;
            if (_dgvPreview.Columns["Tổng Tiền"] != null) _dgvPreview.Columns["Tổng Tiền"].FillWeight = 14;
            if (_dgvPreview.Columns["Ngày Thanh Toán"] != null) _dgvPreview.Columns["Ngày Thanh Toán"].FillWeight = 20;

            _dgvPreview.ClearSelection();
        }

        private void ShowA4PrintPreview()
        {
            try
            {
                int currentRowIndex = 0;
                int pageNumber = 0;

                using var doc = new PrintDocument();
                doc.DocumentName = $"BaoCaoDoanhThu_{_fromDate:yyyyMMdd}_{_toDate:yyyyMMdd}";
                doc.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);

                doc.BeginPrint += (_, _) =>
                {
                    currentRowIndex = 0;
                    pageNumber = 0;
                };

                doc.PrintPage += (_, e) =>
                {
                    if (e.Graphics == null) return;
                    pageNumber++;
                    Graphics g = e.Graphics;
                    Rectangle bounds = e.MarginBounds;
                    float x = bounds.Left;
                    float y = bounds.Top;
                    float w = bounds.Width;

                    using var titleFont = new Font("Segoe UI", 15f, FontStyle.Bold);
                    using var subFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);
                    using var headerFont = new Font("Segoe UI", 9f, FontStyle.Bold);
                    using var cellFont = new Font("Segoe UI", 8.5f, FontStyle.Regular);
                    using var darkBrush = new SolidBrush(Theme.TextDark);
                    using var mutedBrush = new SolidBrush(Theme.TextMuted);
                    using var accentBrush = new SolidBrush(Theme.CaramelDark);
                    using var headerFill = new SolidBrush(Theme.HeaderBack);
                    using var altFill = new SolidBrush(Color.FromArgb(250, 248, 245));
                    using var borderPen = new Pen(Theme.Border, 1f);
                    using var sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
                    using var sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
                    using var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

                    if (pageNumber == 1)
                    {
                        g.DrawString("CAFE MANAGER — BÁO CÁO DOANH THU", titleFont, darkBrush, new RectangleF(x, y, w, 28), sfCenter);
                        y += 30;
                        g.DrawString($"Từ ngày {_fromDate:dd/MM/yyyy} đến ngày {_toDate:dd/MM/yyyy}  |  Xuất lúc {DateTime.Now:dd/MM/yyyy HH:mm}",
                            subFont, mutedBrush, new RectangleF(x, y, w, 20), sfCenter);
                        y += 28;

                        g.FillRectangle(headerFill, x, y, w, 30);
                        g.DrawRectangle(borderPen, x, y, w, 30);
                        g.DrawString($"Tổng đơn: {_orderCount}   •   Trung bình/đơn: {_avgRevenue:N0} ₫   •   Tổng doanh thu: {_totalRevenue:N0} ₫",
                            headerFont, accentBrush, new RectangleF(x + 8, y, w - 16, 30), sfCenter);
                        y += 40;
                    }

                    // Table columns (matches GetPaidOrders columns dynamically)
                    var cols = new (string Name, float Ratio, bool RightAlign)[]
                    {
                        ("Mã Đơn", 0.08f, false),
                        ("Tên Bàn", 0.13f, false),
                        ("Thu Ngân", 0.18f, false),
                        ("Phương Thức", 0.15f, false),
                        ("Giảm Giá", 0.12f, true),
                        ("Tổng Tiền", 0.14f, true),
                        ("Ngày Thanh Toán", 0.20f, false),
                    };

                    // Header row
                    float rowH = 26f;
                    g.FillRectangle(headerFill, x, y, w, rowH);
                    g.DrawRectangle(borderPen, x, y, w, rowH);
                    float cx = x;
                    foreach (var col in cols)
                    {
                        float cw = w * col.Ratio;
                        g.DrawString(col.Name, headerFont, mutedBrush,
                            new RectangleF(cx + 4, y, cw - 8, rowH), col.RightAlign ? sfRight : sfLeft);
                        cx += cw;
                    }
                    y += rowH;

                    float maxY = bounds.Bottom - 28;
                    while (currentRowIndex < _ordersTable.Rows.Count)
                    {
                        if (y + rowH > maxY)
                        {
                            e.HasMorePages = true;
                            g.DrawString($"Trang {pageNumber}", cellFont, mutedBrush, new RectangleF(x, bounds.Bottom - 18, w, 18), sfRight);
                            return;
                        }

                        DataRow row = _ordersTable.Rows[currentRowIndex];
                        if (currentRowIndex % 2 == 1)
                            g.FillRectangle(altFill, x, y, w, rowH);
                        g.DrawLine(borderPen, x, y + rowH, x + w, y + rowH);

                        cx = x;
                        foreach (var col in cols)
                        {
                            float cw = w * col.Ratio;
                            string text = "";
                            if (_ordersTable.Columns.Contains(col.Name))
                            {
                                object val = row[col.Name];
                                if (col.RightAlign && val != DBNull.Value && long.TryParse(val.ToString(), out long num))
                                    text = $"{num:N0}";
                                else
                                    text = val?.ToString() ?? "";
                            }
                            g.DrawString(text, cellFont, darkBrush,
                                new RectangleF(cx + 4, y, cw - 8, rowH), col.RightAlign ? sfRight : sfLeft);
                            cx += cw;
                        }

                        y += rowH;
                        currentRowIndex++;
                    }

                    g.DrawString($"Trang {pageNumber}", cellFont, mutedBrush, new RectangleF(x, bounds.Bottom - 18, w, 18), sfRight);
                    e.HasMorePages = false;
                };

                using var preview = new PrintPreviewDialog
                {
                    Document = doc,
                    Text = "Xem bản in báo cáo doanh thu (A4)",
                    Width = 900,
                    Height = 700,
                    StartPosition = FormStartPosition.CenterParent,
                    UseAntiAlias = true,
                };
                preview.PrintPreviewControl.Zoom = 0.85;
                preview.ShowDialog(this);
            }
            catch (InvalidPrinterException)
            {
                ToastForm.Warning("Máy chưa cài máy in mặc định (hoặc Microsoft Print to PDF) để xem bản in.");
            }
            catch (Exception ex)
            {
                ToastForm.Error("Không thể mở bản xem trước in A4: " + ex.Message);
            }
        }
    }
}
