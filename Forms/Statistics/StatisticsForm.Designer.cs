using CafeManagement.Helpers;

namespace CafeManagement.Forms.Statistics
{
    partial class StatisticsForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle = null!;
        private Label lblFrom = null!;
        private DateTimePicker dtpFrom = null!;
        private Label lblTo = null!;
        private DateTimePicker dtpTo = null!;
        private Button btnFilter = null!;
        private Button btnRefresh = null!;
        private Button btnToday = null!;
        private Button btnLast7Days = null!;
        private Button btnThisMonth = null!;
        private Button btnExportCsv = null!;
        private Label lblKpiRevenue = null!;
        private Label lblKpiOrders = null!;
        private Label lblKpiAverage = null!;
        private DataGridView dgvStatistics = null!;
        private DataGridView dgvTopItems = null!;
        private Panel pnlChart = null!;
        private Label lblOrderCount = null!;
        private Label lblTotalRevenue = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private Panel CreateKpiCard(string title, out Label lblValue, Color valueColor)
        {
            var cardBorder = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Border,
                Padding = new Padding(1),
                Margin = new Padding(0, 0, 12, 12),
            };

            var cardBody = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(14, 10, 14, 10),
            };

            var lblCardTitle = new Label
            {
                Text = title,
                Font = Theme.MakeFont(9f),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Top,
                Height = 20,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            lblValue = new Label
            {
                Text = "0",
                Font = Theme.MakeFont(15f, FontStyle.Bold),
                ForeColor = valueColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            cardBody.Controls.Add(lblValue);
            cardBody.Controls.Add(lblCardTitle);
            cardBorder.Controls.Add(cardBody);
            return cardBorder;
        }

        private void InitializeComponent()
        {
            this.Text = "Thống kê doanh thu";
            this.BackColor = Theme.Cream;
            this.Padding = new Padding(28, 20, 28, 20);

            lblTitle = new Label
            {
                Text = "Statistics",
                Font = Theme.MakeFont(20, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Dock = DockStyle.Top,
                Height = 44,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            var pnlTop = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Theme.Cream,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(0, 8, 0, 8),
            };

            lblFrom = new Label
            {
                Text = "Từ ngày:",
                Font = Theme.MakeFont(9.5f),
                ForeColor = Theme.TextMuted,
                AutoSize = true,
                Margin = new Padding(0, 8, 8, 0),
            };

            dtpFrom = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Font = Theme.MakeFont(10),
                Size = new Size(140, 30),
                Margin = new Padding(0, 4, 20, 0),
            };

            lblTo = new Label
            {
                Text = "Đến ngày:",
                Font = Theme.MakeFont(9.5f),
                ForeColor = Theme.TextMuted,
                AutoSize = true,
                Margin = new Padding(0, 8, 8, 0),
            };

            dtpTo = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Font = Theme.MakeFont(10),
                Size = new Size(140, 30),
                Margin = new Padding(0, 4, 20, 0),
            };

            btnFilter = new Button
            {
                Text = "Thống kê",
                Size = new Size(112, 34),
                Margin = new Padding(0, 0, 10, 6),
            };
            Theme.Primary(btnFilter);

            btnRefresh = new Button
            {
                Text = "Refresh",
                Size = new Size(100, 34),
                Margin = new Padding(0, 0, 16, 6),
            };
            Theme.Outline(btnRefresh, Theme.TextMuted);

            btnToday = new Button
            {
                Text = "Hôm nay",
                Size = new Size(88, 34),
                Margin = new Padding(0, 0, 8, 6),
            };
            Theme.Outline(btnToday, Theme.CaramelDark);

            btnLast7Days = new Button
            {
                Text = "7 ngày",
                Size = new Size(80, 34),
                Margin = new Padding(0, 0, 8, 6),
            };
            Theme.Outline(btnLast7Days, Theme.CaramelDark);

            btnThisMonth = new Button
            {
                Text = "Tháng này",
                Size = new Size(96, 34),
                Margin = new Padding(0, 0, 16, 6),
            };
            Theme.Outline(btnThisMonth, Theme.CaramelDark);

            btnExportCsv = new Button
            {
                Text = "Xuất CSV",
                Size = new Size(100, 34),
                Margin = new Padding(0, 0, 0, 6),
            };
            Theme.Outline(btnExportCsv, Theme.CaramelDark);

            pnlTop.Controls.AddRange(new Control[]
            {
                lblFrom, dtpFrom,
                lblTo, dtpTo,
                btnFilter, btnRefresh,
                btnToday, btnLast7Days, btnThisMonth,
                btnExportCsv,
            });

            // 3 thẻ KPI Cards
            var tlpKpi = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 82,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = Theme.Cream,
                Margin = new Padding(0),
            };
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));

            var cardRevenue = CreateKpiCard("Tổng doanh thu", out lblKpiRevenue, Theme.CaramelDark);
            var cardOrders = CreateKpiCard("Số đơn đã thanh toán", out lblKpiOrders, Theme.TextDark);
            var cardAverage = CreateKpiCard("Trung bình / đơn", out lblKpiAverage, Theme.TextDark);
            cardAverage.Margin = new Padding(0, 0, 0, 12);

            tlpKpi.Controls.Add(cardRevenue, 0, 0);
            tlpKpi.Controls.Add(cardOrders, 1, 0);
            tlpKpi.Controls.Add(cardAverage, 2, 0);

            dgvStatistics = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = Theme.MakeFont(10),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Theme.Border,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 42,
            };
            dgvStatistics.RowTemplate.Height = 40;

            dgvStatistics.ColumnHeadersDefaultCellStyle.BackColor = Theme.HeaderBack;
            dgvStatistics.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextMuted;
            dgvStatistics.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.HeaderBack;
            dgvStatistics.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.TextMuted;
            dgvStatistics.ColumnHeadersDefaultCellStyle.Font = Theme.MakeFont(9.5f, FontStyle.Bold);
            dgvStatistics.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 0, 12, 0);
            dgvStatistics.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            dgvStatistics.DefaultCellStyle.ForeColor = Theme.TextDark;
            dgvStatistics.DefaultCellStyle.SelectionBackColor = Theme.SelectedRow;
            dgvStatistics.DefaultCellStyle.SelectionForeColor = Theme.TextDark;
            dgvStatistics.DefaultCellStyle.Padding = new Padding(12, 0, 12, 0);

            var pnlDivider = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = Theme.Border,
            };

            var pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 52,
                BackColor = Color.White,
                Padding = new Padding(14, 0, 18, 0),
            };

            lblOrderCount = new Label
            {
                Text = "0 đơn hàng",
                Font = Theme.MakeFont(9.5f),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            lblTotalRevenue = new Label
            {
                Text = "Tổng doanh thu: 0 VNĐ",
                Font = Theme.MakeFont(12, FontStyle.Bold),
                ForeColor = Theme.CaramelDark,
                Dock = DockStyle.Right,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleRight,
            };

            pnlBottom.Controls.Add(lblOrderCount);
            pnlBottom.Controls.Add(lblTotalRevenue);
            pnlBottom.Controls.Add(pnlDivider);

            var pnlCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Border,
                Padding = new Padding(1),
            };
            pnlCard.Controls.Add(dgvStatistics);
            pnlCard.Controls.Add(pnlBottom);

            // Panel bên phải hiển thị Top món bán chạy
            var pnlTopItemsWrapper = new Panel
            {
                Dock = DockStyle.Right,
                Width = 332,
                BackColor = Theme.Cream,
                Padding = new Padding(12, 0, 0, 0),
            };

            var pnlTopItemsCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Border,
                Padding = new Padding(1),
            };

            var pnlTopItemsBody = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
            };

            var lblTopItemsTitle = new Label
            {
                Text = "Top món bán chạy",
                Font = Theme.MakeFont(11f, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Dock = DockStyle.Top,
                Height = 42,
                Padding = new Padding(12, 0, 0, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.White,
            };

            var pnlTopItemsDivider = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = Theme.Border,
            };

            dgvTopItems = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = Theme.MakeFont(9.5f),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Theme.Border,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 36,
            };
            dgvTopItems.RowTemplate.Height = 36;
            dgvTopItems.ColumnHeadersDefaultCellStyle.BackColor = Theme.HeaderBack;
            dgvTopItems.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextMuted;
            dgvTopItems.ColumnHeadersDefaultCellStyle.Font = Theme.MakeFont(9f, FontStyle.Bold);
            dgvTopItems.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgvTopItems.DefaultCellStyle.ForeColor = Theme.TextDark;
            dgvTopItems.DefaultCellStyle.SelectionBackColor = Theme.SelectedRow;
            dgvTopItems.DefaultCellStyle.SelectionForeColor = Theme.TextDark;
            dgvTopItems.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            pnlTopItemsBody.Controls.Add(dgvTopItems);
            pnlTopItemsBody.Controls.Add(pnlTopItemsDivider);
            pnlTopItemsBody.Controls.Add(lblTopItemsTitle);
            pnlTopItemsCard.Controls.Add(pnlTopItemsBody);
            pnlTopItemsWrapper.Controls.Add(pnlTopItemsCard);

            // Panel biểu đồ cột doanh thu theo ngày (GDI+)
            var pnlChartWrapper = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 192,
                BackColor = Theme.Cream,
                Padding = new Padding(0, 12, 0, 0),
            };

            var pnlChartCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Border,
                Padding = new Padding(1),
            };

            pnlChart = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
            };

            pnlChartCard.Controls.Add(pnlChart);
            pnlChartWrapper.Controls.Add(pnlChartCard);

            var pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Cream,
            };
            pnlContent.Controls.Add(pnlCard);
            pnlContent.Controls.Add(pnlTopItemsWrapper);

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlChartWrapper);
            this.Controls.Add(tlpKpi);
            this.Controls.Add(pnlTop);
            this.Controls.Add(lblTitle);
        }
    }
}