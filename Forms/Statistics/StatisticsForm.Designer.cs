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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            lblTitle = new Label();
            pnlTop = new FlowLayoutPanel();
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            btnFilter = new Button();
            btnRefresh = new Button();
            btnToday = new Button();
            btnLast7Days = new Button();
            btnThisMonth = new Button();
            btnExportCsv = new Button();
            tlpKpi = new TableLayoutPanel();
            dgvStatistics = new DataGridView();
            pnlDivider = new Panel();
            pnlBottom = new Panel();
            lblOrderCount = new Label();
            lblTotalRevenue = new Label();
            pnlCard = new Panel();
            pnlTopItemsWrapper = new Panel();
            pnlTopItemsCard = new Panel();
            pnlTopItemsBody = new Panel();
            dgvTopItems = new DataGridView();
            pnlTopItemsDivider = new Panel();
            lblTopItemsTitle = new Label();
            pnlChartWrapper = new Panel();
            pnlChartCard = new Panel();
            pnlChart = new Panel();
            pnlContent = new Panel();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStatistics).BeginInit();
            pnlBottom.SuspendLayout();
            pnlCard.SuspendLayout();
            pnlTopItemsWrapper.SuspendLayout();
            pnlTopItemsCard.SuspendLayout();
            pnlTopItemsBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopItems).BeginInit();
            pnlChartWrapper.SuspendLayout();
            pnlChartCard.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(100, 23);
            lblTitle.TabIndex = 4;
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(lblFrom);
            pnlTop.Controls.Add(dtpFrom);
            pnlTop.Controls.Add(lblTo);
            pnlTop.Controls.Add(dtpTo);
            pnlTop.Controls.Add(btnFilter);
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Controls.Add(btnToday);
            pnlTop.Controls.Add(btnLast7Days);
            pnlTop.Controls.Add(btnThisMonth);
            pnlTop.Controls.Add(btnExportCsv);
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(200, 100);
            pnlTop.TabIndex = 3;
            // 
            // lblFrom
            // 
            lblFrom.Location = new Point(3, 0);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(100, 23);
            lblFrom.TabIndex = 0;
            // 
            // dtpFrom
            // 
            dtpFrom.Location = new Point(3, 26);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(200, 23);
            dtpFrom.TabIndex = 1;
            // 
            // lblTo
            // 
            lblTo.Location = new Point(3, 52);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(100, 23);
            lblTo.TabIndex = 2;
            // 
            // dtpTo
            // 
            dtpTo.Location = new Point(3, 78);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(200, 23);
            dtpTo.TabIndex = 3;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(0, 104);
            btnFilter.Margin = new Padding(0, 0, 8, 0);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(92, 30);
            btnFilter.TabIndex = 4;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(100, 104);
            btnRefresh.Margin = new Padding(0, 0, 8, 0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(84, 30);
            btnRefresh.TabIndex = 5;
            // 
            // btnToday
            // 
            btnToday.Location = new Point(0, 134);
            btnToday.Margin = new Padding(0, 0, 8, 0);
            btnToday.Name = "btnToday";
            btnToday.Size = new Size(88, 30);
            btnToday.TabIndex = 6;
            // 
            // btnLast7Days
            // 
            btnLast7Days.Location = new Point(96, 134);
            btnLast7Days.Margin = new Padding(0, 0, 8, 0);
            btnLast7Days.Name = "btnLast7Days";
            btnLast7Days.Size = new Size(82, 30);
            btnLast7Days.TabIndex = 7;
            // 
            // btnThisMonth
            // 
            btnThisMonth.Location = new Point(0, 164);
            btnThisMonth.Margin = new Padding(0, 0, 8, 0);
            btnThisMonth.Name = "btnThisMonth";
            btnThisMonth.Size = new Size(96, 30);
            btnThisMonth.TabIndex = 8;
            // 
            // btnExportCsv
            // 
            btnExportCsv.Location = new Point(0, 194);
            btnExportCsv.Margin = new Padding(0, 0, 8, 0);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(92, 30);
            btnExportCsv.TabIndex = 9;
            // 
            // tlpKpi
            // 
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tlpKpi.Location = new Point(0, 0);
            tlpKpi.Name = "tlpKpi";
            tlpKpi.Size = new Size(200, 100);
            tlpKpi.TabIndex = 2;
            // 
            // dgvStatistics
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(246, 238, 228);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(125, 108, 96);
            dataGridViewCellStyle1.Padding = new Padding(12, 0, 12, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(246, 238, 228);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(125, 108, 96);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvStatistics.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(52, 37, 30);
            dataGridViewCellStyle2.Padding = new Padding(12, 0, 12, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(250, 235, 218);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(52, 37, 30);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvStatistics.DefaultCellStyle = dataGridViewCellStyle2;
            dgvStatistics.Location = new Point(0, 0);
            dgvStatistics.Name = "dgvStatistics";
            dgvStatistics.RowTemplate.Height = 40;
            dgvStatistics.Size = new Size(240, 150);
            dgvStatistics.TabIndex = 0;
            // 
            // pnlDivider
            // 
            pnlDivider.Location = new Point(0, 0);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(200, 100);
            pnlDivider.TabIndex = 2;
            // 
            // pnlBottom
            // 
            pnlBottom.Controls.Add(lblOrderCount);
            pnlBottom.Controls.Add(lblTotalRevenue);
            pnlBottom.Controls.Add(pnlDivider);
            pnlBottom.Location = new Point(0, 0);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(200, 100);
            pnlBottom.TabIndex = 1;
            // 
            // lblOrderCount
            // 
            lblOrderCount.Location = new Point(0, 0);
            lblOrderCount.Name = "lblOrderCount";
            lblOrderCount.Size = new Size(100, 23);
            lblOrderCount.TabIndex = 0;
            // 
            // lblTotalRevenue
            // 
            lblTotalRevenue.Location = new Point(0, 0);
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Size = new Size(100, 23);
            lblTotalRevenue.TabIndex = 1;
            // 
            // pnlCard
            // 
            pnlCard.Controls.Add(dgvStatistics);
            pnlCard.Controls.Add(pnlBottom);
            pnlCard.Location = new Point(0, 0);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(200, 100);
            pnlCard.TabIndex = 0;
            // 
            // pnlTopItemsWrapper
            // 
            pnlTopItemsWrapper.Controls.Add(pnlTopItemsCard);
            pnlTopItemsWrapper.Location = new Point(0, 0);
            pnlTopItemsWrapper.Name = "pnlTopItemsWrapper";
            pnlTopItemsWrapper.Size = new Size(200, 100);
            pnlTopItemsWrapper.TabIndex = 1;
            // 
            // pnlTopItemsCard
            // 
            pnlTopItemsCard.Controls.Add(pnlTopItemsBody);
            pnlTopItemsCard.Location = new Point(0, 0);
            pnlTopItemsCard.Name = "pnlTopItemsCard";
            pnlTopItemsCard.Size = new Size(200, 100);
            pnlTopItemsCard.TabIndex = 0;
            // 
            // pnlTopItemsBody
            // 
            pnlTopItemsBody.Controls.Add(dgvTopItems);
            pnlTopItemsBody.Controls.Add(pnlTopItemsDivider);
            pnlTopItemsBody.Controls.Add(lblTopItemsTitle);
            pnlTopItemsBody.Location = new Point(0, 0);
            pnlTopItemsBody.Name = "pnlTopItemsBody";
            pnlTopItemsBody.Size = new Size(200, 100);
            pnlTopItemsBody.TabIndex = 0;
            // 
            // dgvTopItems
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(246, 238, 228);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(125, 108, 96);
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(246, 238, 228);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(125, 108, 96);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvTopItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(52, 37, 30);
            dataGridViewCellStyle4.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(250, 235, 218);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(52, 37, 30);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvTopItems.DefaultCellStyle = dataGridViewCellStyle4;
            dgvTopItems.EnableHeadersVisualStyles = false;
            dgvTopItems.Location = new Point(0, 0);
            dgvTopItems.Name = "dgvTopItems";
            dgvTopItems.RowTemplate.Height = 36;
            dgvTopItems.Size = new Size(240, 150);
            dgvTopItems.TabIndex = 0;
            // 
            // pnlTopItemsDivider
            // 
            pnlTopItemsDivider.Location = new Point(0, 0);
            pnlTopItemsDivider.Name = "pnlTopItemsDivider";
            pnlTopItemsDivider.Size = new Size(200, 100);
            pnlTopItemsDivider.TabIndex = 1;
            // 
            // lblTopItemsTitle
            // 
            lblTopItemsTitle.Location = new Point(0, 0);
            lblTopItemsTitle.Name = "lblTopItemsTitle";
            lblTopItemsTitle.Size = new Size(100, 23);
            lblTopItemsTitle.TabIndex = 2;
            // 
            // pnlChartWrapper
            // 
            pnlChartWrapper.Controls.Add(pnlChartCard);
            pnlChartWrapper.Location = new Point(0, 0);
            pnlChartWrapper.Name = "pnlChartWrapper";
            pnlChartWrapper.Size = new Size(200, 100);
            pnlChartWrapper.TabIndex = 1;
            // 
            // pnlChartCard
            // 
            pnlChartCard.Controls.Add(pnlChart);
            pnlChartCard.Location = new Point(0, 0);
            pnlChartCard.Name = "pnlChartCard";
            pnlChartCard.Size = new Size(200, 100);
            pnlChartCard.TabIndex = 0;
            // 
            // pnlChart
            // 
            pnlChart.Location = new Point(0, 0);
            pnlChart.Name = "pnlChart";
            pnlChart.Size = new Size(200, 100);
            pnlChart.TabIndex = 0;
            // 
            // pnlContent
            // 
            pnlContent.Controls.Add(pnlCard);
            pnlContent.Controls.Add(pnlTopItemsWrapper);
            pnlContent.Location = new Point(0, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(200, 100);
            pnlContent.TabIndex = 0;
            // 
            // StatisticsForm
            // 
            BackColor = Color.FromArgb(250, 246, 240);
            ClientSize = new Size(661, 321);
            Controls.Add(pnlContent);
            Controls.Add(pnlChartWrapper);
            Controls.Add(tlpKpi);
            Controls.Add(pnlTop);
            Controls.Add(lblTitle);
            Name = "StatisticsForm";
            Padding = new Padding(28, 20, 28, 20);
            Text = "Thống kê doanh thu";
           
            pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvStatistics).EndInit();
            pnlBottom.ResumeLayout(false);
            pnlCard.ResumeLayout(false);
            pnlTopItemsWrapper.ResumeLayout(false);
            pnlTopItemsCard.ResumeLayout(false);
            pnlTopItemsBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTopItems).EndInit();
            pnlChartWrapper.ResumeLayout(false);
            pnlChartCard.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        private FlowLayoutPanel pnlTop;
        private TableLayoutPanel tlpKpi;
        private Panel pnlDivider;
        private Panel pnlBottom;
        private Panel pnlCard;
        private Panel pnlTopItemsWrapper;
        private Panel pnlTopItemsCard;
        private Panel pnlTopItemsBody;
        private Panel pnlTopItemsDivider;
        private Label lblTopItemsTitle;
        private Panel pnlChartWrapper;
        private Panel pnlChartCard;
        private Panel pnlContent;
    }
}