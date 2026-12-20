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

        public StatisticsForm()
        {
            InitializeComponent();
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

        private void StatisticsForm_Load(object? sender, EventArgs e)
        {
            ResetFilter();
        }

        private void LoadStatistics()
        {
            try
            {
                if (dtpFrom.Value.Date > dtpTo.Value.Date)
                {
                    ToastForm.Warning("Ngày bắt đầu không được lớn hơn ngày kết thúc!");
                    return;
                }

                DataTable dt = _repo.GetPaidOrders(dtpFrom.Value, dtpTo.Value);
                dgvStatistics.DataSource = dt;

                if (dgvStatistics.Columns["Tổng Tiền"] != null)
                {
                    var col = dgvStatistics.Columns["Tổng Tiền"];
                    col.DefaultCellStyle.Format = "N0";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                dgvStatistics.ClearSelection();

                // Top món bán chạy
                DataTable dtTop = _repo.GetTopSellingItems(dtpFrom.Value, dtpTo.Value, 5);
                dgvTopItems.DataSource = dtTop;
                if (dgvTopItems.Columns["Doanh Thu"] != null)
                {
                    var col = dgvTopItems.Columns["Doanh Thu"];
                    col.DefaultCellStyle.Format = "N0";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvTopItems.Columns["Đã Bán"] != null)
                {
                    var col = dgvTopItems.Columns["Đã Bán"];
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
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

            int padLeft = 24, padRight = 24, padTop = 48, padBottom = 30;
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
                g.DrawString($"{val:N0}", valFont, textBrush, x + barW / 2f, y - 16, sf);
                g.DrawString(dateLabel, labelFont, mutedBrush2,
                    x + barW / 2f, padTop + chartH + 6, sf);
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

                using var popup = new Form
                {
                    Text = $"Chi tiết hóa đơn #{orderId}",
                    Size = new Size(580, 410),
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
                        });
                    }
                    ReceiptPrinter.ShowPreview(popup, orderId, tableName, paidAt, receiptItems, orderTotal);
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
            if (dgvStatistics.Rows.Count == 0)
            {
                ToastForm.Warning("Không có dữ liệu để xuất CSV!");
                return;
            }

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