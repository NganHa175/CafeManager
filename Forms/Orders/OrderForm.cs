using CafeManagement.Helpers;
using CafeManagement.Models;
using CafeManagement.Repositories;

namespace CafeManagement.Forms.Orders
{
    public partial class OrderForm : Form
    {
        private const string AllCategories = "Tất cả";

        private readonly TableRepository _tableRepo = new();
        private readonly MenuRepository _menuRepo = new();
        private readonly OrderRepository _orderRepo = new();
        private readonly int _currentUserId;
        private readonly string _currentUserName;
        private readonly bool _isAdmin;

        private List<CafeTable> _tables = new();
        private List<MenuItem> _availableMenu = new();
        private CafeTable? _selectedTable;
        private Order? _currentOrder;
        private List<OrderItem> _currentItems = new();

        public OrderForm(int currentUserId = 0, string currentUserName = "", bool isAdmin = false)
        {
            InitializeComponent();
            _currentUserId = currentUserId;
            _currentUserName = currentUserName;
            _isAdmin = isAdmin;
        }

        private void OrderForm_Load(object? sender, EventArgs e)
        {
            colBillQuantity.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colBillSubtotal.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            colMenuPrice.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            UpdateMenuPreview(null);
            LoadMenuData();
            LoadTables();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            ImageHelper.SetPictureBoxImage(picMenuPreview, null);
            base.OnFormClosed(e);
        }

        private void UpdateMenuPreview(MenuItem? item)
        {
            Image? img = item != null ? ImageHelper.LoadImageSafe(item.ImagePath) : null;
            ImageHelper.SetPictureBoxImage(picMenuPreview, img ?? ImageHelper.CreatePlaceholderImage(40, 40));
        }

        private void dgvMenuItems_SelectionChanged(object? sender, EventArgs e)
        {
            var selected = dgvMenuItems.SelectedRows.Count > 0
                ? dgvMenuItems.SelectedRows[0].Tag as MenuItem
                : null;
            UpdateMenuPreview(selected);
        }

        // ==================== TABLES ====================

        private void LoadTables(int? selectTableId = null, int? selectOrderItemId = null)
        {
            _tables = _tableRepo.GetAll();
            int occupiedCount = _tables.Count(t => string.Equals(t.Status, "Occupied", StringComparison.OrdinalIgnoreCase));
            lblTableSummary.Text = $"{occupiedCount}/{_tables.Count} đang dùng";

            int targetId = selectTableId ?? _selectedTable?.Id ?? (_tables.Count > 0 ? _tables[0].Id : 0);
            _selectedTable = _tables.FirstOrDefault(t => t.Id == targetId);

            RenderTableTiles();
            LoadCurrentOrder(selectOrderItemId);
        }

        private void RenderTableTiles()
        {
            flpTables.SuspendLayout();
            foreach (Control old in flpTables.Controls.Cast<Control>().ToList())
            {
                flpTables.Controls.Remove(old);
                old.Dispose();
            }

            foreach (var table in _tables)
            {
                bool isOccupied = string.Equals(table.Status, "Occupied", StringComparison.OrdinalIgnoreCase);
                bool isSelected = _selectedTable != null && _selectedTable.Id == table.Id;

                var btn = new Button
                {
                    Size = new Size(108, 66),
                    Margin = new Padding(0, 0, 8, 8),
                    Padding = Padding.Empty,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    Text = $"{table.TableName}\n{(isOccupied ? "Đang dùng" : "Trống")}",
                    Font = Theme.MakeFont(8.5f, isSelected ? FontStyle.Bold : FontStyle.Regular),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Tag = table,
                };

                if (isSelected)
                {
                    btn.BackColor = isOccupied ? Color.FromArgb(254, 236, 208) : Theme.SelectedRow;
                    btn.ForeColor = Theme.TextDark;
                    btn.FlatAppearance.BorderSize = 2;
                    btn.FlatAppearance.BorderColor = Theme.Caramel;
                }
                else if (isOccupied)
                {
                    btn.BackColor = Color.FromArgb(255, 247, 235);
                    btn.ForeColor = Theme.CaramelDark;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = Color.FromArgb(236, 200, 154);
                }
                else
                {
                    btn.BackColor = Color.White;
                    btn.ForeColor = Theme.TextDark;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = Theme.Border;
                }

                btn.FlatAppearance.MouseOverBackColor = Theme.SelectedRow;
                btn.Click += (_, _) =>
                {
                    _selectedTable = table;
                    RenderTableTiles();
                    LoadCurrentOrder();
                };

                flpTables.Controls.Add(btn);
            }

            flpTables.ResumeLayout();
        }

        // ==================== MENU ====================

        private void LoadMenuData()
        {
            _availableMenu = _menuRepo.GetAll().Where(m => m.IsAvailable).ToList();

            var categories = new List<string> { AllCategories };
            categories.AddRange(
                _availableMenu
                    .Select(m => m.Category)
                    .Where(c => !string.IsNullOrWhiteSpace(c))
                    .Distinct()
                    .OrderBy(c => c)
            );

            cbbCategory.Items.Clear();
            foreach (var cat in categories)
                cbbCategory.Items.Add(cat);
            cbbCategory.SelectedIndex = 0;

            FilterMenuGrid();
        }

        private void FilterMenuGrid()
        {
            string keyword = txtSearchMenu.Text.Trim();
            string selectedCat = cbbCategory.SelectedItem?.ToString() ?? AllCategories;

            var filtered = _availableMenu.Where(m =>
                (selectedCat == AllCategories || string.Equals(m.Category, selectedCat, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrEmpty(keyword) || m.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            ).ToList();

            dgvMenuItems.Rows.Clear();
            foreach (var item in filtered)
            {
                int idx = dgvMenuItems.Rows.Add(
                    item.Id,
                    item.Name,
                    item.Category,
                    $"{item.Price:N0} ₫"
                );
                dgvMenuItems.Rows[idx].Tag = item;
            }
            dgvMenuItems.ClearSelection();
        }

        private void txtSearchMenu_TextChanged(object? sender, EventArgs e) => FilterMenuGrid();

        private void cbbCategory_SelectedIndexChanged(object? sender, EventArgs e) => FilterMenuGrid();

        private void btnAddToOrder_Click(object? sender, EventArgs e) => AddSelectedMenuItem();

        private void dgvMenuItems_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            AddSelectedMenuItem();
        }

        private void AddSelectedMenuItem()
        {
            if (_selectedTable == null)
            {
                ToastForm.Warning("Vui lòng chọn một bàn trước.");
                return;
            }

            if (dgvMenuItems.SelectedRows.Count == 0 || dgvMenuItems.SelectedRows[0].Tag is not MenuItem item)
            {
                ToastForm.Warning("Vui lòng chọn một món trong thực đơn.");
                return;
            }

            try
            {
                int qty = (int)nudQty.Value;
                string note = txtItemNote.Text.Trim();
                _orderRepo.AddItemToTable(_selectedTable.Id, item, qty, _currentUserId, note);
                nudQty.Value = 1;
                txtItemNote.Text = "";
                LoadTables(_selectedTable.Id);
            }
            catch (Exception ex)
            {
                ToastForm.Error("Không thể thêm món: " + ex.Message);
            }
        }

        // ==================== CURRENT ORDER / BILL ====================

        private void LoadCurrentOrder(int? selectOrderItemId = null)
        {
            dgvBill.Rows.Clear();
            _currentOrder = null;
            _currentItems = new List<OrderItem>();

            if (_selectedTable == null)
            {
                lblSelectedTable.Text = "Chưa chọn bàn";
                lblOrderStatus.Text = "Chọn bàn ở cột trái để bắt đầu";
                lblTotalAmount.Text = "0 ₫";
                UpdateBillButtonsState();
                return;
            }

            lblSelectedTable.Text = _selectedTable.TableName;
            _currentOrder = _orderRepo.GetOpenOrderByTable(_selectedTable.Id);

            if (_currentOrder == null)
            {
                lblOrderStatus.Text = "Bàn trống — thêm món để mở đơn";
                lblTotalAmount.Text = "0 ₫";
                UpdateBillButtonsState();
                return;
            }

            _currentItems = _orderRepo.GetOrderItems(_currentOrder.Id);
            lblOrderStatus.Text = $"Đơn #{_currentOrder.Id}  •  Mở lúc {_currentOrder.CreatedAt:HH:mm}";

            int rowToSelect = -1;
            foreach (var item in _currentItems)
            {
                string displayName = string.IsNullOrWhiteSpace(item.Note)
                    ? item.MenuItemName
                    : $"{item.MenuItemName} ({item.Note})";
                int idx = dgvBill.Rows.Add(
                    item.Id,
                    displayName,
                    item.Quantity,
                    $"{item.Subtotal:N0} ₫"
                );
                dgvBill.Rows[idx].Tag = item;
                if (selectOrderItemId.HasValue && item.Id == selectOrderItemId.Value)
                    rowToSelect = idx;
            }

            dgvBill.ClearSelection();
            if (rowToSelect >= 0)
                dgvBill.Rows[rowToSelect].Selected = true;

            long total = _currentItems.Sum(i => i.Subtotal);
            lblTotalAmount.Text = $"{total:N0} ₫";
            UpdateBillButtonsState();
        }

        private void UpdateBillButtonsState()
        {
            bool hasOrder = _currentOrder != null && _currentItems.Count > 0;
            btnQtyMinus.Enabled = hasOrder;
            btnQtyPlus.Enabled = hasOrder;
            btnRemoveItem.Enabled = hasOrder;
            btnTransferTable.Enabled = hasOrder && _tables.Count > 1;
            btnCancelOrder.Enabled = hasOrder;
            btnCheckout.Enabled = hasOrder;
        }

        private OrderItem? GetSelectedBillItem()
        {
            if (dgvBill.SelectedRows.Count == 0) return null;
            return dgvBill.SelectedRows[0].Tag as OrderItem;
        }

        private void btnQtyPlus_Click(object? sender, EventArgs e) => ChangeSelectedItemQty(1);

        private void btnQtyMinus_Click(object? sender, EventArgs e) => ChangeSelectedItemQty(-1);

        private bool ConfirmCancelLastItem()
        {
            if (_selectedTable == null || _currentOrder == null) return false;

            var confirm = MessageBox.Show(
                $"Đây là món cuối cùng trong đơn #{_currentOrder.Id} của {_selectedTable.TableName}.\nBạn có chắc chắn muốn hủy đơn này không?",
                "Xác nhận hủy đơn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );
            return confirm == DialogResult.Yes;
        }

        private void ChangeSelectedItemQty(int delta)
        {
            if (_selectedTable == null || _currentOrder == null) return;
            var item = GetSelectedBillItem();
            if (item == null)
            {
                ToastForm.Warning("Vui lòng chọn một món trong hóa đơn.");
                return;
            }

            int newQty = item.Quantity + delta;
            bool willCancelOrder = newQty <= 0 && _currentItems.Count <= 1;
            if (willCancelOrder && !ConfirmCancelLastItem()) return;

            try
            {
                _orderRepo.UpdateItemQuantity(_currentOrder.Id, _selectedTable.Id, item.Id, newQty);
                if (willCancelOrder)
                    ToastForm.Info($"Đã hủy đơn của {_selectedTable.TableName}.");

                int? keepItemId = newQty > 0 ? item.Id : null;
                LoadTables(_selectedTable.Id, keepItemId);
            }
            catch (Exception ex)
            {
                ToastForm.Error("Lỗi cập nhật số lượng: " + ex.Message);
            }
        }

        private void btnRemoveItem_Click(object? sender, EventArgs e)
        {
            if (_selectedTable == null || _currentOrder == null) return;
            var item = GetSelectedBillItem();
            if (item == null)
            {
                ToastForm.Warning("Vui lòng chọn món cần xóa trong hóa đơn.");
                return;
            }

            bool willCancelOrder = _currentItems.Count <= 1;
            if (willCancelOrder)
            {
                if (!ConfirmCancelLastItem()) return;
            }
            else
            {
                var confirm = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa món {item.MenuItemName} khỏi đơn không?",
                    "Xác nhận xóa món",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );
                if (confirm != DialogResult.Yes) return;
            }

            try
            {
                _orderRepo.UpdateItemQuantity(_currentOrder.Id, _selectedTable.Id, item.Id, 0);
                if (willCancelOrder)
                    ToastForm.Info($"Đã hủy đơn của {_selectedTable.TableName}.");

                LoadTables(_selectedTable.Id);
            }
            catch (Exception ex)
            {
                ToastForm.Error("Lỗi xóa món: " + ex.Message);
            }
        }

        private void btnTransferTable_Click(object? sender, EventArgs e)
        {
            if (_selectedTable == null || _currentOrder == null || _currentItems.Count == 0) return;

            var otherTables = _tables.Where(t => t.Id != _selectedTable.Id).ToList();
            if (otherTables.Count == 0)
            {
                ToastForm.Warning("Không có bàn khác để chuyển hoặc gộp.");
                return;
            }

            using var dlg = new TransferTableDialog(_selectedTable, otherTables);
            if (dlg.ShowDialog(this) != DialogResult.OK || dlg.SelectedTargetTable == null) return;

            var targetTable = dlg.SelectedTargetTable;
            string sourceName = _selectedTable.TableName;

            try
            {
                bool isMerged = _orderRepo.TransferOrMergeOrder(_currentOrder.Id, _selectedTable.Id, targetTable.Id);
                ToastForm.Success(isMerged
                    ? $"Đã gộp đơn {sourceName} vào {targetTable.TableName}!"
                    : $"Đã chuyển đơn {sourceName} sang {targetTable.TableName}!");
                LoadTables(targetTable.Id);
            }
            catch (Exception ex)
            {
                ToastForm.Error("Lỗi chuyển/gộp bàn: " + ex.Message);
            }
        }

        private void btnCancelOrder_Click(object? sender, EventArgs e)
        {
            if (_selectedTable == null || _currentOrder == null) return;

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn hủy đơn #{_currentOrder.Id} của {_selectedTable.TableName}?",
                "Xác nhận hủy đơn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );
            if (confirm != DialogResult.Yes) return;

            try
            {
                _orderRepo.CancelOrder(_currentOrder.Id, _selectedTable.Id);
                ToastForm.Info($"Đã hủy đơn của {_selectedTable.TableName}.");
                LoadTables(_selectedTable.Id);
            }
            catch (Exception ex)
            {
                ToastForm.Error("Lỗi hủy đơn: " + ex.Message);
            }
        }

        private void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_selectedTable == null || _currentOrder == null || _currentItems.Count == 0) return;

            long subtotal = _currentItems.Sum(i => i.Subtotal);
            int paidOrderId = _currentOrder.Id;
            int paidTableId = _selectedTable.Id;
            string paidTableName = _selectedTable.TableName;
            var paidItems = _currentItems.ToList();

            using var dlg = new CheckoutDialog(paidTableName, paidOrderId, paidItems, subtotal, _isAdmin);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            long cashGiven = dlg.CashGiven;
            string paymentMethod = dlg.PaymentMethod;
            int discountPercent = dlg.DiscountPercent;
            long discountAmount = dlg.DiscountAmount;
            long finalTotal = dlg.FinalTotal;
            bool shouldPrint = dlg.PrintReceipt;

            try
            {
                int maxDiscount = _isAdmin ? 100 : 20;
                _orderRepo.CheckoutOrder(paidOrderId, paidTableId, _currentUserId, cashGiven, paymentMethod, discountPercent, maxDiscount);
                ToastForm.Success($"Thanh toán {paidTableName} ({finalTotal:N0} ₫) thành công!");
                LoadTables(paidTableId);

                if (shouldPrint)
                {
                    ReceiptPrinter.ShowPreview(
                        this,
                        paidOrderId,
                        paidTableName,
                        DateTime.Now,
                        paidItems,
                        finalTotal,
                        cashGiven,
                        paymentMethod,
                        _currentUserName,
                        discountPercent,
                        discountAmount);
                }
            }
            catch (Exception ex)
            {
                ToastForm.Error("Lỗi thanh toán: " + ex.Message);
            }
        }
    }
}
