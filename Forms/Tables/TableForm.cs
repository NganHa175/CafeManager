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
            dgvTable.CellDoubleClick += dgvTable_CellDoubleClick;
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

        private void dgvTable_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvTable.Rows[e.RowIndex].DataBoundItem is not CafeTable table) return;

            if (table.Status != "Occupied") return;

            var items = _tableRepo.GetOpenOrderItemsByTable(table.Id);

            using var popup = new OrderQuickViewDialog(table.TableName, items);
            popup.ShowDialog(this);
        }
    }
}

internal sealed class OrderQuickViewDialog : Form
{
    public OrderQuickViewDialog(
        string tableName,
        List<(string ItemName, int Quantity, long Price, long Subtotal, string Note)> items)
    {
        Text = $"Món đang gọi - {tableName}";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.None;
        Size = new Size(460, 420);
        BackColor = Theme.Cream;
        KeyPreview = true;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Enter) Close(); };

        // Viền khung popup
        Paint += (_, e) =>
        {
            using var pen = new Pen(Theme.Caramel, 2);
            e.Graphics.DrawRectangle(pen, 1, 1, Width - 3, Height - 3);
        };

        // Header nâu đậm đồng bộ sidebar
        var pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 48,
            BackColor = Color.FromArgb(44, 30, 24),
            Padding = new Padding(16, 0, 12, 0)
        };

        var lblTitle = new Label
        {
            Text = $"☕  Món đang gọi — {tableName}",
            ForeColor = Color.White,
            Font = Theme.MakeFont(11f, FontStyle.Bold),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var btnCloseX = new Button
        {
            Text = "✕",
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            FlatStyle = FlatStyle.Flat,
            Font = Theme.MakeFont(10f, FontStyle.Bold),
            Dock = DockStyle.Right,
            Width = 36,
            Cursor = Cursors.Hand
        };
        btnCloseX.FlatAppearance.BorderSize = 0;
        btnCloseX.Click += (_, _) => Close();

        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(btnCloseX);

        // Footer hiển thị tổng tạm tính & nút Đóng
        long total = items.Sum(x => x.Subtotal);
        var pnlFooter = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 64,
            BackColor = Theme.HeaderBack,
            Padding = new Padding(16, 12, 16, 12)
        };

        var lblTotal = new Label
        {
            Text = $"Tổng tạm tính:  {total:N0}đ",
            ForeColor = Theme.Caramel,
            Font = Theme.MakeFont(11.5f, FontStyle.Bold),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var btnClose = new Button
        {
            Text = "Đóng (Esc)",
            BackColor = Theme.Caramel,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = Theme.MakeFont(9.5f, FontStyle.Bold),
            Dock = DockStyle.Right,
            Width = 110,
            Cursor = Cursors.Hand
        };
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.Click += (_, _) => Close();

        pnlFooter.Controls.Add(lblTotal);
        pnlFooter.Controls.Add(btnClose);

        // Danh sách món cuộn mượt
        var flowPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(16, 12, 16, 12),
            BackColor = Theme.Cream
        };

        if (items.Count == 0)
        {
            flowPanel.Controls.Add(new Label
            {
                Text = "Bàn này hiện chưa có món nào trong đơn mở.",
                ForeColor = Theme.TextMuted,
                Font = Theme.MakeFont(10f, FontStyle.Italic),
                AutoSize = true,
                Margin = new Padding(0, 20, 0, 0)
            });
        }
        else
        {
            foreach (var item in items)
            {
                var card = new Panel
                {
                    Width = 410,
                    Height = string.IsNullOrWhiteSpace(item.Note) ? 54 : 74,
                    BackColor = Color.White,
                    Margin = new Padding(0, 0, 0, 8),
                    Padding = new Padding(12, 8, 12, 8)
                };

                var lblName = new Label
                {
                    Text = $"{item.ItemName}  ×{item.Quantity}",
                    Font = Theme.MakeFont(10f, FontStyle.Bold),
                    ForeColor = Color.FromArgb(44, 30, 24),
                    Location = new Point(12, 8),
                    AutoSize = true
                };

                var lblSub = new Label
                {
                    Text = $"Đơn giá: {item.Price:N0}đ",
                    Font = Theme.MakeFont(8.5f, FontStyle.Regular),
                    ForeColor = Theme.TextMuted,
                    Location = new Point(12, 30),
                    AutoSize = true
                };

                var lblPrice = new Label
                {
                    Text = $"{item.Subtotal:N0}đ",
                    Font = Theme.MakeFont(10f, FontStyle.Bold),
                    ForeColor = Theme.Caramel,
                    AutoSize = false,
                    Width = 120,
                    Height = 24,
                    TextAlign = ContentAlignment.MiddleRight,
                    Location = new Point(278, 8)
                };

                card.Controls.Add(lblName);
                card.Controls.Add(lblSub);
                card.Controls.Add(lblPrice);

                if (!string.IsNullOrWhiteSpace(item.Note))
                {
                    var lblNote = new Label
                    {
                        Text = $"📝 Ghi chú: {item.Note}",
                        Font = Theme.MakeFont(8.5f, FontStyle.Italic),
                        ForeColor = Theme.Warning,
                        Location = new Point(12, 50),
                        AutoSize = true
                    };
                    card.Controls.Add(lblNote);
                }

                flowPanel.Controls.Add(card);
            }
        }

        Controls.Add(flowPanel);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
    }
}