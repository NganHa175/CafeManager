using System;
using System.Data;
using System.Windows.Forms;
using CafeManagement.Helpers;
using CafeManagement.Repositories;

namespace CafeManagement.Forms.Statistics
{
    public partial class StatisticsForm : Form
    {
        private readonly StatisticsRepository _repo = new StatisticsRepository();

        public StatisticsForm()
        {
            InitializeComponent();
            this.Load += StatisticsForm_Load;
            btnFilter.Click += btnFilter_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnToday.Click += btnToday_Click;
            btnLast7Days.Click += btnLast7Days_Click;
            btnThisMonth.Click += btnThisMonth_Click;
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