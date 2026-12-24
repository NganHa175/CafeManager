using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CafeManagement.Helpers;
using CafeManagement.Models;
using CafeManagement.Repositories;

namespace CafeManagement.Forms.Statistics
{
    public partial class StatisticsForm : Form
    {
        private readonly StatisticsRepository _repo = new StatisticsRepository();
        private DataTable _dailyRevenue = new DataTable();
        private DateTime _loadedFromDate;
        private DateTime _loadedToDate;

        public StatisticsForm()
        {
            InitializeComponent();
            FixLayoutStyles();

            this.Load += StatisticsForm_Load;
            btnFilter.Click += btnFilter_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnToday.Click += btnToday_Click;
            btnLast7Days.Click += btnLast7Days_Click;
            btnThisMonth.Click += btnThisMonth_Click;
            btnExportCsv.Click += btnExportCsv_Click;
            dgvStatistics.CellDoubleClick += dgvStatistics_CellDoubleClick;
            pnlChart.Paint += pnlChart_Paint;
            pnlChart.Resize += (s, e) => pnlChart.Invalidate();
        }

        private void FixLayoutStyles()
        {
            // 1. Tiêu đề chính
            lblTitle.Text = "Thống kê doanh thu";
            lblTitle.Font = Theme.MakeFont(18f, FontStyle.Bold);
            lblTitle.ForeColor = Theme.TextDark;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Height = 42;
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            // 2. Thanh lọc ngày và các nút bấm
            pnlTop.Dock = DockStyle.Top;
            pnlTop.AutoSize = true;
            pnlTop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlTop.FlowDirection = FlowDirection.LeftToRight;
            pnlTop.WrapContents = true;
            pnlTop.Padding = new Padding(0, 6, 0, 6);
            pnlTop.BackColor = Color.Transparent;

            lblFrom.Text = "Từ ngày:";
            lblFrom.AutoSize = true;
            lblFrom.Font = Theme.MakeFont(9.5f);
            lblFrom.ForeColor = Theme.TextDark;
            lblFrom.Margin = new Padding(0, 6, 6, 6);

            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.CustomFormat = "dd/MM/yyyy";
            dtpFrom.Size = new Size(130, 28);
            dtpFrom.Font = Theme.MakeFont(9.5f);
            dtpFrom.Margin = new Padding(0, 2, 12, 6);

            lblTo.Text = "Đến ngày:";
            lblTo.AutoSize = true;
            lblTo.Font = Theme.MakeFont(9.5f);
            lblTo.ForeColor = Theme.TextDark;
            lblTo.Margin = new Padding(0, 6, 6, 6);

            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.CustomFormat = "dd/MM/yyyy";
            dtpTo.Size = new Size(130, 28);
            dtpTo.Font = Theme.MakeFont(9.5f);
            dtpTo.Margin = new Padding(0, 2, 14, 6);

            void StyleBtn(Button b, string text, Color back, Color fore)
            {
                b.Text = text;
                b.AutoSize = true;
                b.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                b.MinimumSize = new Size(0, 34);
                b.Padding = new Padding(10, 0, 10, 0);
                b.TextAlign = ContentAlignment.MiddleCenter;
                b.Margin = new Padding(0, 0, 8, 6);
                b.BackColor = back;
                b.ForeColor = fore;
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.Font = Theme.MakeFont(9f, FontStyle.Bold);
                b.Cursor = Cursors.Hand;
            }

            StyleBtn(btnFilter, "Lọc dữ liệu", Theme.Caramel, Color.White);
            StyleBtn(btnRefresh, "Làm mới", Color.FromArgb(230, 222, 212), Theme.TextDark);
            StyleBtn(btnToday, "Hôm nay", Color.FromArgb(240, 232, 222), Theme.TextDark);
            StyleBtn(btnLast7Days, "7 ngày qua", Color.FromArgb(240, 232, 222), Theme.TextDark);
            StyleBtn(btnThisMonth, "Tháng này", Color.FromArgb(240, 232, 222), Theme.TextDark);
            StyleBtn(btnExportCsv, "Xuất CSV", Color.FromArgb(46, 125, 50), Color.White);

            // 3. Khởi tạo & xếp 3 thẻ KPI
            tlpKpi.Dock = DockStyle.Top;
            tlpKpi.Height = 95;
            tlpKpi.ColumnCount = 3;
            tlpKpi.RowCount = 1;
            tlpKpi.Padding = new Padding(0, 4, 0, 4);
            tlpKpi.Controls.Clear();

            var cardRevenue = CreateKpiCard("Tổng doanh thu", out lblKpiRevenue, Theme.Caramel);
            var cardOrders = CreateKpiCard("Số đơn đã thanh toán", out lblKpiOrders, Theme.TextDark);
            var cardAverage = CreateKpiCard("Trung bình / đơn", out lblKpiAverage, Theme.TextDark);
            cardAverage.Margin = new Padding(0, 0, 0, 12);

            tlpKpi.Controls.Add(cardRevenue, 0, 0);
            tlpKpi.Controls.Add(cardOrders, 1, 0);
            tlpKpi.Controls.Add(cardAverage, 2, 0);

            // 4. Khung Biểu đồ doanh thu theo ngày
            pnlChartWrapper.Dock = DockStyle.Top;
            pnlChartWrapper.Height = 200;
            pnlChartWrapper.Padding = new Padding(0, 0, 0, 12);
            pnlChartWrapper.BackColor = Color.Transparent;

            pnlChartCard.Dock = DockStyle.Fill;
            pnlChartCard.BackColor = Theme.Border;
            pnlChartCard.Padding = new Padding(1);

            pnlChart.Dock = DockStyle.Fill;
            pnlChart.BackColor = Color.White;

            // 5. Khung nội dung chính bên dưới (bảng hóa đơn + bảng Top món)
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.BackColor = Color.Transparent;

            // Bên phải: Top món bán chạy
            pnlTopItemsWrapper.Dock = DockStyle.Right;
            pnlTopItemsWrapper.Width = 360;
            pnlTopItemsWrapper.Padding = new Padding(12, 0, 0, 0);
            pnlTopItemsWrapper.BackColor = Color.Transparent;

            pnlTopItemsCard.Dock = DockStyle.Fill;
            pnlTopItemsCard.BackColor = Theme.Border;
            pnlTopItemsCard.Padding = new Padding(1);

            pnlTopItemsBody.Dock = DockStyle.Fill;
            pnlTopItemsBody.BackColor = Color.White;

            lblTopItemsTitle.Text = "Top món bán chạy";
            lblTopItemsTitle.Font = Theme.MakeFont(10.5f, FontStyle.Bold);
            lblTopItemsTitle.ForeColor = Theme.TextDark;
            lblTopItemsTitle.Dock = DockStyle.Top;
            lblTopItemsTitle.Height = 38;
            lblTopItemsTitle.Padding = new Padding(12, 0, 0, 0);
            lblTopItemsTitle.TextAlign = ContentAlignment.MiddleLeft;

            pnlTopItemsDivider.Dock = DockStyle.Top;
            pnlTopItemsDivider.Height = 1;
            pnlTopItemsDivider.BackColor = Theme.Border;

            dgvTopItems.Dock = DockStyle.Fill;
            dgvTopItems.BackgroundColor = Color.White;
            dgvTopItems.BorderStyle = BorderStyle.None;
            dgvTopItems.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTopItems.GridColor = Theme.Border;
            dgvTopItems.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvTopItems.RowHeadersVisible = false;
            dgvTopItems.AllowUserToAddRows = false;
            dgvTopItems.AllowUserToDeleteRows = false;
            dgvTopItems.AllowUserToResizeRows = false;
            dgvTopItems.MultiSelect = false;
            dgvTopItems.ReadOnly = true;
            dgvTopItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTopItems.EnableHeadersVisualStyles = false;
            dgvTopItems.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(246, 238, 228);
            dgvTopItems.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(125, 108, 96);
            dgvTopItems.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            dgvTopItems.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvTopItems.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            dgvTopItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTopItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTopItems.ColumnHeadersHeight = 36;

            pnlTopItemsBody.Controls.SetChildIndex(dgvTopItems, 0);
            pnlTopItemsBody.Controls.SetChildIndex(pnlTopItemsDivider, 1);
            pnlTopItemsBody.Controls.SetChildIndex(lblTopItemsTitle, 2);

            // Bên trái: Danh sách hóa đơn
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.BackColor = Theme.Border;
            pnlCard.Padding = new Padding(1);

            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Height = 40;
            pnlBottom.BackColor = Color.White;

            pnlDivider.Dock = DockStyle.Top;
            pnlDivider.Height = 1;
            pnlDivider.BackColor = Theme.Border;

            lblOrderCount.Dock = DockStyle.Left;
            lblOrderCount.Width = 200;
            lblOrderCount.Padding = new Padding(12, 0, 0, 0);
            lblOrderCount.TextAlign = ContentAlignment.MiddleLeft;
            lblOrderCount.Font = Theme.MakeFont(9.5f, FontStyle.Bold);
            lblOrderCount.ForeColor = Theme.TextMuted;

            lblTotalRevenue.Dock = DockStyle.Right;
            lblTotalRevenue.Width = 300;
            lblTotalRevenue.Padding = new Padding(0, 0, 12, 0);
            lblTotalRevenue.TextAlign = ContentAlignment.MiddleRight;
            lblTotalRevenue.Font = Theme.MakeFont(10f, FontStyle.Bold);
            lblTotalRevenue.ForeColor = Theme.Caramel;

            dgvStatistics.Dock = DockStyle.Fill;
            dgvStatistics.BackgroundColor = Color.White;
            dgvStatistics.BorderStyle = BorderStyle.None;
            dgvStatistics.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStatistics.GridColor = Theme.Border;
            dgvStatistics.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvStatistics.EnableHeadersVisualStyles = false;
            dgvStatistics.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgvStatistics.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvStatistics.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgvStatistics.RowHeadersVisible = false;
            dgvStatistics.AllowUserToAddRows = false;
            dgvStatistics.AllowUserToDeleteRows = false;
            dgvStatistics.AllowUserToResizeRows = false;
            dgvStatistics.MultiSelect = false;
            dgvStatistics.ReadOnly = true;
            dgvStatistics.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStatistics.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStatistics.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvStatistics.ColumnHeadersHeight = 38;

            pnlCard.Controls.SetChildIndex(dgvStatistics, 0);
            pnlCard.Controls.SetChildIndex(pnlBottom, 1);

            pnlContent.Controls.SetChildIndex(pnlCard, 0);
            pnlContent.Controls.SetChildIndex(pnlTopItemsWrapper, 1);

            this.Controls.SetChildIndex(pnlContent, 0);
            this.Controls.SetChildIndex(pnlChartWrapper, 1);
            this.Controls.SetChildIndex(tlpKpi, 2);
            this.Controls.SetChildIndex(pnlTop, 3);
            this.Controls.SetChildIndex(lblTitle, 4);
        }

        private void StatisticsForm_Load(object? sender, EventArgs e)
        {
            ResetFilter();
        }

        private void LoadStatistics()
        {
            try
            {
                DateTime fromDate = dtpFrom.Value;
                DateTime toDate = dtpTo.Value;
                if (fromDate.Date > toDate.Date)
                {
                    ToastForm.Warning("Ngày bắt đầu không được lớn hơn ngày kết thúc!");
                    return;
                }

                DataTable dt = _repo.GetPaidOrders(fromDate, toDate);
                dgvStatistics.DataSource = dt;
                _loadedFromDate = fromDate;
                _loadedToDate = toDate;

                if (dgvStatistics.Columns["Mã Đơn"] != null)
                {
                    dgvStatistics.Columns["Mã Đơn"].FillWeight = 9;
                    dgvStatistics.Columns["Mã Đơn"].MinimumWidth = 60;
                }
                if (dgvStatistics.Columns["Tên Bàn"] != null)
                {
                    dgvStatistics.Columns["Tên Bàn"].FillWeight = 13;
                    dgvStatistics.Columns["Tên Bàn"].MinimumWidth = 76;
                }
                if (dgvStatistics.Columns["Thu Ngân"] != null)
                {
                    dgvStatistics.Columns["Thu Ngân"].FillWeight = 17;
                    dgvStatistics.Columns["Thu Ngân"].MinimumWidth = 96;
                }
                if (dgvStatistics.Columns["Phương Thức"] != null)
                {
                    dgvStatistics.Columns["Phương Thức"].FillWeight = 14;
                    dgvStatistics.Columns["Phương Thức"].MinimumWidth = 92;
                }
                if (dgvStatistics.Columns["Giảm Giá"] != null)
                {
                    var col = dgvStatistics.Columns["Giảm Giá"];
                    col.FillWeight = 12;
                    col.MinimumWidth = 76;
                    col.DefaultCellStyle.Format = "N0";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvStatistics.Columns["Tổng Tiền"] != null)
                {
                    var col = dgvStatistics.Columns["Tổng Tiền"];
                    col.FillWeight = 14;
                    col.MinimumWidth = 88;
                    col.DefaultCellStyle.Format = "N0";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvStatistics.Columns["Ngày Thanh Toán"] != null)
                {
                    dgvStatistics.Columns["Ngày Thanh Toán"].FillWeight = 21;
                    dgvStatistics.Columns["Ngày Thanh Toán"].MinimumWidth = 142;
                }

                dgvStatistics.ClearSelection();

                // Top món bán chạy
                DataTable dtTop = _repo.GetTopSellingItems(dtpFrom.Value, dtpTo.Value, 5);
                dgvTopItems.DataSource = dtTop;
                dgvTopItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvTopItems.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

                if (dgvTopItems.Columns["Tên Món"] != null)
                {
                    dgvTopItems.Columns["Tên Món"].FillWeight = 38;
                }
                if (dgvTopItems.Columns["Đã Bán"] != null)
                {
                    var col = dgvTopItems.Columns["Đã Bán"];
                    col.FillWeight = 25;
                    col.MinimumWidth = 78;
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                if (dgvTopItems.Columns["Doanh Thu"] != null)
                {
                    var col = dgvTopItems.Columns["Doanh Thu"];
                    col.FillWeight = 37;
                    col.MinimumWidth = 104;
                    col.DefaultCellStyle.Format = "N0";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                dgvTopItems.ClearSelection();

                // Dữ liệu biểu đồ doanh thu theo ngày
                _dailyRevenue = _repo.GetDailyRevenue(dtpFrom.Value, dtpTo.Value);
                pnlChart.Invalidate();

                long totalRevenue = 0;
                foreach (DataRow row in dt.Rows)
                {
                    totalRevenue += Convert.ToInt64(row["Tổng Tiền"]);
                }

                int orderCount = dt.Rows.Count;
                long avgRevenue = orderCount > 0 ? totalRevenue / orderCount : 0;

                lblKpiRevenue.Text = $"{totalRevenue:N0} ₫";
                lblKpiOrders.Text = $"{orderCount} đơn";
                lblKpiAverage.Text = $"{avgRevenue:N0} ₫";

                lblOrderCount.Text = $"{orderCount} đơn hàng";
                lblTotalRevenue.Text = $"Tổng doanh thu: {totalRevenue:N0} VNĐ";
            }
            catch (Exception ex)
            {
                ToastForm.Error("Lỗi tải dữ liệu thống kê: " + ex.Message);
            }
        }

        private void pnlChart_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            using var titleFont = Theme.MakeFont(10.5f, FontStyle.Bold);
            using var textBrush = new SolidBrush(Theme.TextDark);
            g.DrawString("Biểu đồ doanh thu theo ngày", titleFont, textBrush, 14, 10);

            if (_dailyRevenue == null || _dailyRevenue.Rows.Count == 0)
            {
                using var emptyFont = Theme.MakeFont(9.5f);
                using var mutedBrush = new SolidBrush(Theme.TextMuted);
                g.DrawString("Không có dữ liệu doanh thu trong khoảng ngày đã chọn.",
                    emptyFont, mutedBrush, 14, 42);
                return;
            }

            int count = _dailyRevenue.Rows.Count;
            decimal maxVal = 0;
            foreach (DataRow row in _dailyRevenue.Rows)
            {
                decimal val = Convert.ToDecimal(row["DoanhThu"]);
                if (val > maxVal) maxVal = val;
            }
            if (maxVal <= 0) maxVal = 1;

            int padLeft = 24, padRight = 24, padTop = 56, padBottom = 30;
            int chartW = pnlChart.ClientSize.Width - padLeft - padRight;
            int chartH = pnlChart.ClientSize.Height - padTop - padBottom;
            if (chartW <= 0 || chartH <= 0) return;

            float slotW = (float)chartW / count;
            float barW = Math.Min(42f, slotW * 0.6f);

            using var barBrush = new SolidBrush(Theme.Caramel);
            using var labelFont = Theme.MakeFont(8f);
            using var valFont = Theme.MakeFont(7.5f, FontStyle.Bold);
            using var mutedBrush2 = new SolidBrush(Theme.TextMuted);
            using var axisPen = new Pen(Theme.Border, 1);
            using var sf = new StringFormat { Alignment = StringAlignment.Center };

            g.DrawLine(axisPen, padLeft, padTop + chartH, padLeft + chartW, padTop + chartH);

            int labelStep = Math.Max(1, (int)Math.Ceiling(count / 10.0));
            for (int i = 0; i < count; i++)
            {
                DataRow row = _dailyRevenue.Rows[i];
                decimal val = Convert.ToDecimal(row["DoanhThu"]);
                string rawDate = row["Ngay"]?.ToString() ?? "";
                string dateLabel = DateTime.TryParse(rawDate, out DateTime parsedDate)
                    ? parsedDate.ToString("dd/MM")
                    : rawDate;

                float barH = (float)(val / maxVal) * chartH;
                float x = padLeft + i * slotW + (slotW - barW) / 2f;
                float y = padTop + (chartH - barH);

                g.FillRectangle(barBrush, x, y, barW, barH);

                if (i % labelStep == 0 || i == count - 1)
                {
                    string valText = $"{val:N0}";
                    SizeF valSize = g.MeasureString(valText, valFont);
                    g.DrawString(valText, valFont, textBrush, x + barW / 2f, y - valSize.Height - 8, sf);

                    g.DrawString(dateLabel, labelFont, mutedBrush2,
                        x + barW / 2f, padTop + chartH + 6, sf);
                }
            }
        }

        private void dgvStatistics_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var cellValue = dgvStatistics.Rows[e.RowIndex].Cells["Mã Đơn"]?.Value;
            if (cellValue == null || cellValue == DBNull.Value) return;

            int orderId = Convert.ToInt32(cellValue);
            string tableName = dgvStatistics.Rows[e.RowIndex].Cells["Tên Bàn"]?.Value?.ToString() ?? "";
            long orderTotal = Convert.ToInt64(dgvStatistics.Rows[e.RowIndex].Cells["Tổng Tiền"]?.Value ?? 0);
            DateTime paidAt = DateTime.TryParse(
                dgvStatistics.Rows[e.RowIndex].Cells["Ngày Thanh Toán"]?.Value?.ToString(),
                out var parsedPaidAt) ? parsedPaidAt : DateTime.Now;

            try
            {
                DataTable dtDetails = _repo.GetOrderDetails(orderId);
                OrderPrintInfo? printInfo = _repo.GetOrderPrintInfo(orderId);

                using var popup = new Form
                {
                    Text = $"Chi tiết hóa đơn #{orderId}",
                    Size = new Size(660, 430),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false,
                    BackColor = Theme.Cream,
                    Padding = new Padding(14),
                };

                var dgvDetails = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    DataSource = dtDetails,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    AllowUserToResizeRows = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    BackgroundColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    RowHeadersVisible = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    Font = Theme.MakeFont(9.5f),
                };

                var pnlPopupBottom = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 48,
                    Padding = new Padding(0, 10, 0, 0),
                };

                var btnPrintBill = new Button
                {
                    Text = "Xem / In hóa đơn",
                    Dock = DockStyle.Right,
                    Width = 165,
                };
                Theme.Primary(btnPrintBill);
                btnPrintBill.Click += (_, _) =>
                {
                    var receiptItems = new List<OrderItem>();
                    foreach (DataRow row in dtDetails.Rows)
                    {
                        receiptItems.Add(new OrderItem
                        {
                            OrderId = orderId,
                            MenuItemName = row["Tên Món"]?.ToString() ?? "",
                            Quantity = Convert.ToInt32(row["SL"]),
                            Price = Convert.ToInt64(row["Đơn Giá"]),
                            Note = dtDetails.Columns.Contains("Ghi Chú") ? (row["Ghi Chú"]?.ToString() ?? "") : "",
                        });
                    }

                    ReceiptPrinter.ShowPreview(
                        popup,
                        orderId,
                        printInfo?.TableName ?? tableName,
                        printInfo?.PaidAt ?? paidAt,
                        receiptItems,
                        printInfo?.TotalAmount ?? orderTotal,
                        printInfo?.CashGiven,
                        printInfo?.PaymentMethod ?? "Cash",
                        printInfo?.CashierName,
                        printInfo?.DiscountPercent ?? 0,
                        printInfo?.DiscountAmount ?? 0);
                };

                var btnClosePopup = new Button
                {
                    Text = "Đóng",
                    Dock = DockStyle.Left,
                    Width = 96,
                    DialogResult = DialogResult.Cancel,
                };
                Theme.Outline(btnClosePopup, Theme.TextMuted);

                pnlPopupBottom.Controls.Add(btnClosePopup);
                pnlPopupBottom.Controls.Add(btnPrintBill);

                popup.Controls.Add(dgvDetails);
                popup.Controls.Add(pnlPopupBottom);
                popup.Shown += (s, args) =>
                {
                    if (dgvDetails.Columns["Đơn Giá"] != null)
                        dgvDetails.Columns["Đơn Giá"].DefaultCellStyle.Format = "N0";
                    if (dgvDetails.Columns["Thành Tiền"] != null)
                        dgvDetails.Columns["Thành Tiền"].DefaultCellStyle.Format = "N0";
                    dgvDetails.ClearSelection();
                };

                popup.ShowDialog(this);
            }
            catch (Exception ex)
            {
                ToastForm.Error("Lỗi tải chi tiết hóa đơn: " + ex.Message);
            }
        }

        private static string EscapeCsv(object? value)
        {
            string s = value?.ToString() ?? "";
            if (s.Contains(',') || s.Contains('"') || s.Contains('\n'))
                return $"\"{s.Replace("\"", "\"\"")}\"";
            return s;
        }

        private void btnExportCsv_Click(object? sender, EventArgs e)
        {
            if (dgvStatistics.DataSource is not DataTable dt || dt.Rows.Count == 0)
            {
                ToastForm.Warning("Không có dữ liệu để xuất CSV!");
                return;
            }

            long totalRevenue = 0;
            foreach (DataRow row in dt.Rows)
                totalRevenue += Convert.ToInt64(row["Tổng Tiền"]);
            int orderCount = dt.Rows.Count;
            long avgRevenue = orderCount > 0 ? totalRevenue / orderCount : 0;

            using var previewDlg = new RevenueExportPreviewDialog(
                dt.Copy(), _loadedFromDate, _loadedToDate, totalRevenue, orderCount, avgRevenue);
            if (previewDlg.ShowDialog(this) != DialogResult.OK) return;

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"DoanhThu_{DateTime.Now:yyyyMMdd}.csv",
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                using (var sw = new StreamWriter(sfd.FileName, false, new UTF8Encoding(true)))
                {
                    var headers = dgvStatistics.Columns.Cast<DataGridViewColumn>()
                        .Where(c => c.Visible)
                        .Select(c => EscapeCsv(c.HeaderText));
                    sw.WriteLine(string.Join(",", headers));

                    foreach (DataGridViewRow row in dgvStatistics.Rows)
                    {
                        if (row.IsNewRow) continue;
                        var cells = dgvStatistics.Columns.Cast<DataGridViewColumn>()
                            .Where(c => c.Visible)
                            .Select(c => EscapeCsv(row.Cells[c.Index].Value));
                        sw.WriteLine(string.Join(",", cells));
                    }

                    sw.WriteLine();
                    sw.WriteLine($"Tổng số đơn,{dgvStatistics.Rows.Cast<DataGridViewRow>().Count(r => !r.IsNewRow)}");
                    sw.WriteLine($"Tổng doanh thu,{EscapeCsv(lblKpiRevenue.Text)}");
                }

                ToastForm.Success("Xuất báo cáo CSV thành công!");
            }
            catch (Exception ex)
            {
                ToastForm.Error("Lỗi xuất file CSV: " + ex.Message);
            }
        }

        private void ResetFilter()
        {
            DateTime today = DateTime.Now;
            dtpFrom.Value = new DateTime(today.Year, today.Month, 1);
            dtpTo.Value = today;
            LoadStatistics();
        }

        private void btnFilter_Click(object? sender, EventArgs e)
        {
            LoadStatistics();
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            ResetFilter();
        }

        private void btnToday_Click(object? sender, EventArgs e)
        {
            DateTime today = DateTime.Today;
            dtpFrom.Value = today;
            dtpTo.Value = today;
            LoadStatistics();
        }

        private void btnLast7Days_Click(object? sender, EventArgs e)
        {
            DateTime today = DateTime.Today;
            dtpFrom.Value = today.AddDays(-6);
            dtpTo.Value = today;
            LoadStatistics();
        }

        private void btnThisMonth_Click(object? sender, EventArgs e)
        {
            DateTime today = DateTime.Today;
            dtpFrom.Value = new DateTime(today.Year, today.Month, 1);
            dtpTo.Value = today;
            LoadStatistics();
        }
    }
}