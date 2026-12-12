using CafeManagement.Helpers;
using CafeManagement.Models;
using CafeManagement.Repositories;

namespace CafeManagement.Forms.Tables
{
    public partial class TableForm : Form
    {
        private List<CafeTable> lsTables = new();
        private readonly List<string> lsStatus = new() { "Empty", "Occupied", "Paid" };
        private readonly TableRepository _tableRepo = new();
        private CafeTable? tableSelected;

        public TableForm()
        {
            InitializeComponent();
        }

        public void LoadData()
        {
            lsTables = _tableRepo.GetAll();
            SetNextTableId();

            dgvTable.DataSource = null;
            dgvTable.DataSource = lsTables;
            dgvTable.ClearSelection();

            lbTbCount.Text = $"{lsTables.Count} tables";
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

        private string GenerateDefaultTableName()
        {
            var existing = new HashSet<string>(
                lsTables.Select(t => t.TableName),
                StringComparer.OrdinalIgnoreCase
            );
            int num = lsTables.Count > 0 ? lsTables.Max(t => t.Id) + 1 : 1;
            while (existing.Contains($"Table {num}"))
                num++;
            return $"Table {num}";
        }

        public CafeTable GetTable()
        {
            int id = int.TryParse(tbTbID.Text, out int parsedId) ? parsedId : 1;
            string name = tbTbName.Text.Trim();
            if (string.IsNullOrEmpty(name))
                name = GenerateDefaultTableName();

            return new CafeTable
            {
                Id = id,
                TableName = name,
                Status = cbbStatus.SelectedItem?.ToString() ?? "Empty",
            };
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
            }
        }

        private void btnAddTb_Click(object? sender, EventArgs e)
        {
            try
            {
                string name = tbTbName.Text.Trim();
                var table = new CafeTable
                {
                    TableName = string.IsNullOrEmpty(name) ? GenerateDefaultTableName() : name,
                    Status = cbbStatus.SelectedItem?.ToString() ?? "Empty",
                };
                _tableRepo.Add(table);
                ToastForm.Success("Table added successfully!");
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
                    ToastForm.Warning("Please select a table to update.");
                    return;
                }
                CafeTable table = GetTable();
                table.Id = tableSelected.Id;
                if (string.IsNullOrEmpty(tbTbName.Text.Trim()))
                    table.TableName = $"Table {tableSelected.Id}";
                _tableRepo.Update(table);
                ToastForm.Success("Table updated successfully!");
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
                    ToastForm.Warning("Please select a table to delete.");
                    return;
                }
                var confirm = MessageBox.Show(
                    "Are you sure you want to delete this table?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );
                if (confirm == DialogResult.Yes)
                {
                    _tableRepo.Delete(tableSelected);
                    ToastForm.Success("Table deleted successfully!");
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
    }
}
