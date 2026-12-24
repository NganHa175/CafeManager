using CafeManagement.Helpers;
using CafeManagement.Models;
using CafeManagement.Repositories;

namespace CafeManagement.Forms.Tables
{
    public partial class TableForm : Form
    {
        private List<CafeTable> lsTables = new();
        private readonly List<string> lsStatus = new() { "Empty", "Occupied" };
        private readonly TableRepository _tableRepo = new();
        private CafeTable? tableSelected;

        public TableForm()
        {
            InitializeComponent();
        }

        public void LoadData()
        {
            dgvTable.AutoGenerateColumns = false;

            lsTables = _tableRepo.GetAll();
            SetNextTableId();

            dgvTable.DataSource = lsTables;
            dgvTable.ClearSelection();

            UpdateTableCountLabel();
            tableSelected = null;
            BindData(null);
        }

        private void SetNextTableId()
        {
            if (lsTables.Count > 0)
            {
                int nextID = lsTables.Max(table => table.Id) + 1;
                tbTbID.Text = nextID.ToString();
            }
            else
            {
                tbTbID.Text = "1";
            }
        }

        public void BindData(CafeTable? table)
        {
            if (table != null)
            {
                tbTbID.Text = table.Id.ToString();
                tbTbName.Text = table.TableName;
                cbbStatus.SelectedItem = table.Status;
            }
            else
            {
                SetNextTableId();
                tbTbName.Text = "";
                if (cbbStatus.Items.Count > 0)
                    cbbStatus.SelectedIndex = 0;
            }
        }

        private string GetDefaultTablePrefix()
            => lsTables.Any(t => t.TableName.StartsWith("Bàn ", StringComparison.OrdinalIgnoreCase))
                ? "Bàn"
                : "Table";

        private string GenerateDefaultTableName()
        {
            var allTables = _tableRepo.GetAll();

            string prefix = allTables.Any(t =>
                t.TableName.StartsWith("Bàn ", StringComparison.OrdinalIgnoreCase))
                ? "Bàn"
                : "Table";

            var existing = new HashSet<string>(
                allTables.Select(t => t.TableName),
                StringComparer.OrdinalIgnoreCase);

            int num = allTables.Count > 0 ? allTables.Max(t => t.Id) + 1 : 1;

            while (existing.Contains($"{prefix} {num}"))
                num++;

            return $"{prefix} {num}";
        }

        private void TableForm_Load(object? sender, EventArgs e)
        {
            cbbStatus.DataSource = lsStatus;
            LoadData();
        }

        private void dgvTable_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvTable.Columns[e.ColumnIndex].Name == "Status" && e.Value is string status && e.CellStyle != null)
            {
                e.CellStyle.Font = Theme.MakeFont(9.5f, FontStyle.Bold);
                e.CellStyle.ForeColor = status switch
                {
                    "Empty" => Theme.Success,
                    "Occupied" => Theme.Warning,
                    _ => Theme.TextMuted,
                };

                e.Value = status == "Empty" ? "Trống" : "Đang dùng";
                e.FormattingApplied = true;
            }
        }

        private void btnAddTb_Click(object? sender, EventArgs e)
        {
            try
            {
                string name = tbTbName.Text.Trim();
                string finalName = string.IsNullOrEmpty(name) ? GenerateDefaultTableName() : name;

                if (_tableRepo.ExistsByName(finalName))
                {
                    ToastForm.Warning($"Tên bàn \"{finalName}\" đã tồn tại.");
                    return;
                }

                string status = cbbStatus.SelectedItem?.ToString() ?? "Empty";
                if (!string.Equals(status, "Empty", StringComparison.OrdinalIgnoreCase))
                {
                    ToastForm.Warning("Bàn mới tạo phải ở trạng thái Empty (Occupied được cập nhật tự động khi có đơn).");
                    cbbStatus.SelectedItem = "Empty";
                    return;
                }

                var table = new CafeTable
                {
                    TableName = finalName,
                    Status = "Empty",
                };
                _tableRepo.Add(table);
                ToastForm.Success("Thêm bàn thành công!");
                LoadData();
            }
            catch (Exception ex)
            {
                ToastForm.Error(ex.Message);
            }
        }

        private void dgvTable_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= lsTables.Count) return;
            tableSelected = lsTables[e.RowIndex];
            BindData(tableSelected);
        }

        private void btnUpdateTb_Click(object? sender, EventArgs e)
        {
            try
            {
                if (tableSelected == null)
                {
                    ToastForm.Warning("Vui lòng chọn một bàn để cập nhật.");
                    return;
                }

                string inputName = tbTbName.Text.Trim();
                string finalName = string.IsNullOrEmpty(inputName) ? $"{GetDefaultTablePrefix()} {tableSelected.Id}" : inputName;
                if (_tableRepo.ExistsByName(finalName, tableSelected.Id))
                {
                    ToastForm.Warning($"Tên bàn \"{finalName}\" đã tồn tại.");
                    return;
                }

                string newStatus = cbbStatus.SelectedItem?.ToString() ?? tableSelected.Status;
                bool hasOpenOrder = _tableRepo.HasOpenOrder(tableSelected.Id);

                if (hasOpenOrder && !string.Equals(newStatus, "Occupied", StringComparison.OrdinalIgnoreCase))
                {
                    ToastForm.Warning("Bàn đang có đơn chưa thanh toán. Vui lòng thanh toán hoặc hủy đơn ở mục Orders.");
                    cbbStatus.SelectedItem = "Occupied";
                    return;
                }

                if (!hasOpenOrder && string.Equals(newStatus, "Occupied", StringComparison.OrdinalIgnoreCase))
                {
                    ToastForm.Warning("Không thể tự chuyển sang Occupied khi bàn chưa có đơn ở mục Orders.");
                    cbbStatus.SelectedItem = "Empty";
                    return;
                }

                var table = new CafeTable
                {
                    Id = tableSelected.Id,
                    TableName = finalName,
                    Status = newStatus,
                };
                _tableRepo.Update(table);
                ToastForm.Success("Cập nhật bàn thành công!");
                LoadData();
            }
            catch (Exception ex)
            {
                ToastForm.Error(ex.Message);
            }
        }

        private void btnClearTb_Click(object? sender, EventArgs e)
        {
            tableSelected = null;
            BindData(null);
            dgvTable.ClearSelection();
        }

        private void btnDeleteTb_Click(object? sender, EventArgs e)
        {
            try
            {
                if (tableSelected == null)
                {
                    ToastForm.Warning("Vui lòng chọn một bàn để xóa.");
                    return;
                }

                if (string.Equals(tableSelected.Status, "Occupied", StringComparison.OrdinalIgnoreCase)
                    || _tableRepo.HasOpenOrder(tableSelected.Id))
                {
                    ToastForm.Warning("Không thể xóa bàn đang có khách phục vụ! Hãy thanh toán hoặc hủy đơn trước.");
                    return;
                }

                var confirm = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa bàn này không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );
                if (confirm == DialogResult.Yes)
                {
                    _tableRepo.Delete(tableSelected);
                    ToastForm.Success("Xóa bàn thành công!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                ToastForm.Error(ex.Message);
            }
        }

        private void tbSearch_TextChanged(object? sender, EventArgs e)
        {
            string keyword = tbSearch.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                LoadData();
            }
            else
            {
                lsTables = _tableRepo.Search(keyword);
                dgvTable.DataSource = null;
                dgvTable.DataSource = lsTables;
                dgvTable.ClearSelection();

                lbTbCount.Text = $"{lsTables.Count} tables";
                tableSelected = null;
                BindData(null);
            }
        }

        private void UpdateTableCountLabel(List<CafeTable>? list = null)
        {
            var targetList = list ?? lsTables;
            int emptyCount = targetList.Count(t => t.Status == "Empty");
            int occupiedCount = targetList.Count(t => t.Status == "Occupied");

            lbTbCount.Text = $"Tổng: {targetList.Count} bàn ({emptyCount} Trống, {occupiedCount} Đang dùng)";
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                btnClearTb.PerformClick();
                return true;
            }

            if (keyData == Keys.Enter && tbTbName.Focused)
            {
                if (tableSelected == null)
                    btnAddTb.PerformClick();
                else
                    btnUpdateTb.PerformClick();

                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
