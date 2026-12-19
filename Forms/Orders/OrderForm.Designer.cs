using CafeManagement.Helpers;

namespace CafeManagement.Forms.Orders
{
    partial class OrderForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle = null!;
        private Label lblTableSummary = null!;
        private FlowLayoutPanel flpTables = null!;

        private TextBox txtSearchMenu = null!;
        private ComboBox cbbCategory = null!;
        private DataGridView dgvMenuItems = null!;
        private NumericUpDown nudQty = null!;
        private Button btnAddToOrder = null!;

        private Label lblSelectedTable = null!;
        private Label lblOrderStatus = null!;
        private DataGridView dgvBill = null!;
        private Button btnQtyMinus = null!;
        private Button btnQtyPlus = null!;
        private Button btnRemoveItem = null!;
        private Button btnTransferTable = null!;
        private Label lblTotalAmount = null!;
        private Button btnCancelOrder = null!;
        private Button btnCheckout = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Text = "Orders";
            this.BackColor = Theme.Cream;
            this.Padding = new Padding(20, 16, 20, 16);

            lblTitle = new Label
            {
                Text = "Orders",
                Font = Theme.MakeFont(20, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Dock = DockStyle.Top,
                Height = 42,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            var pnlMain = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Cream,
                Padding = new Padding(0, 8, 0, 0),
            };

            // ==================== LEFT: TABLES CARD ====================
            var pnlTablesCard = new Panel
            {
                Dock = DockStyle.Left,
                Width = 262,
                BackColor = Theme.Border,
                Padding = new Padding(1),
            };

            var pnlTablesInner = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
            };

            var pnlTablesHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = Color.White,
                Padding = new Padding(12, 0, 12, 0),
            };

            var lblTablesTitle = new Label
            {
                Text = "Bàn",
                Font = Theme.MakeFont(11, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Dock = DockStyle.Left,
                Width = 70,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            lblTableSummary = new Label
            {
                Text = "0/0 đang dùng",
                Font = Theme.MakeFont(8.5f),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
            };

            pnlTablesHeader.Controls.Add(lblTableSummary);
            pnlTablesHeader.Controls.Add(lblTablesTitle);

            var pnlTablesDivider = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = Theme.Border,
            };

            flpTables = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(10, 10, 4, 8),
            };

            pnlTablesInner.Controls.Add(flpTables);
            pnlTablesInner.Controls.Add(pnlTablesDivider);
            pnlTablesInner.Controls.Add(pnlTablesHeader);
            pnlTablesCard.Controls.Add(pnlTablesInner);

            var spacer1 = new Panel
            {
                Dock = DockStyle.Left,
                Width = 12,
                BackColor = Theme.Cream,
            };

            // ==================== RIGHT: BILL CARD ====================
            var pnlBillCard = new Panel
            {
                Dock = DockStyle.Right,
                Width = 344,
                BackColor = Theme.Border,
                Padding = new Padding(1),
            };

            var pnlBillInner = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
            };

            var pnlBillHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Color.White,
                Padding = new Padding(14, 10, 14, 8),
            };

            lblSelectedTable = new Label
            {
                Text = "Chưa chọn bàn",
                Font = Theme.MakeFont(12, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Dock = DockStyle.Top,
                Height = 28,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            lblOrderStatus = new Label
            {
                Text = "Chọn bàn ở cột trái để bắt đầu",
                Font = Theme.MakeFont(8.5f),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Top,
                Height = 22,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            pnlBillHeader.Controls.Add(lblOrderStatus);
            pnlBillHeader.Controls.Add(lblSelectedTable);

            var pnlBillTopDivider = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = Theme.Border,
            };

            dgvBill = CreateStyledGrid();
            dgvBill.Columns.Add("OrderItemId", "ID");
            dgvBill.Columns.Add("MenuItemName", "Món");
            dgvBill.Columns.Add("Quantity", "SL");
            dgvBill.Columns.Add("Subtotal", "Thành tiền");

            dgvBill.Columns["OrderItemId"].Visible = false;
            dgvBill.Columns["MenuItemName"].FillWeight = 42;
            dgvBill.Columns["Quantity"].FillWeight = 15;
            dgvBill.Columns["Subtotal"].FillWeight = 43;

            dgvBill.Columns["Quantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvBill.Columns["Quantity"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvBill.Columns["Subtotal"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvBill.Columns["Subtotal"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            var pnlItemActionsDivider = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = Theme.Border,
            };

            var pnlItemActions = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 52,
                BackColor = Color.White,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(12, 8, 12, 8),
            };
            pnlItemActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42));
            pnlItemActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42));
            pnlItemActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
            pnlItemActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54));

            btnQtyMinus = new Button
            {
                Text = "−",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 4, 0),
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = Padding.Empty,
            };
            Theme.Outline(btnQtyMinus, Theme.TextDark);
            btnQtyMinus.Click += btnQtyMinus_Click;

            btnQtyPlus = new Button
            {
                Text = "+",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 6, 0),
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = Padding.Empty,
            };
            Theme.Outline(btnQtyPlus, Theme.TextDark);
            btnQtyPlus.Click += btnQtyPlus_Click;

            btnRemoveItem = new Button
            {
                Text = "Xóa món",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 6, 0),
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = Padding.Empty,
            };
            Theme.Outline(btnRemoveItem, Theme.Danger);
            btnRemoveItem.Font = Theme.MakeFont(9, FontStyle.Bold);
            btnRemoveItem.Click += btnRemoveItem_Click;

            btnTransferTable = new Button
            {
                Text = "Chuyển bàn",
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = Padding.Empty,
            };
            Theme.Outline(btnTransferTable, Theme.Caramel);
            btnTransferTable.Font = Theme.MakeFont(9, FontStyle.Bold);
            btnTransferTable.Click += btnTransferTable_Click;

            pnlItemActions.Controls.Add(btnQtyMinus, 0, 0);
            pnlItemActions.Controls.Add(btnQtyPlus, 1, 0);
            pnlItemActions.Controls.Add(btnRemoveItem, 2, 0);
            pnlItemActions.Controls.Add(btnTransferTable, 3, 0);

            var pnlBillFooterDivider = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = Theme.Border,
            };

            var pnlBillFooter = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 110,
                BackColor = Theme.HeaderBack,
                Padding = new Padding(14, 10, 14, 12),
            };

            var pnlTotalRow = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = Theme.HeaderBack,
            };

            var lblTotalLabel = new Label
            {
                Text = "Tổng cộng:",
                Font = Theme.MakeFont(10.5f, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            lblTotalAmount = new Label
            {
                Text = "0 ₫",
                Font = Theme.MakeFont(13, FontStyle.Bold),
                ForeColor = Theme.CaramelDark,
                Dock = DockStyle.Right,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleRight,
            };

            pnlTotalRow.Controls.Add(lblTotalLabel);
            pnlTotalRow.Controls.Add(lblTotalAmount);

            var tlpBillButtons = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Theme.HeaderBack,
            };
            tlpBillButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            tlpBillButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));

            btnCancelOrder = new Button
            {
                Text = "Hủy đơn",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 5, 0),
            };
            Theme.Outline(btnCancelOrder, Theme.Danger);
            btnCancelOrder.Click += btnCancelOrder_Click;

            btnCheckout = new Button
            {
                Text = "Thanh toán",
                Dock = DockStyle.Fill,
                Margin = new Padding(5, 0, 0, 0),
            };
            Theme.Primary(btnCheckout);
            btnCheckout.Click += btnCheckout_Click;

            tlpBillButtons.Controls.Add(btnCancelOrder, 0, 0);
            tlpBillButtons.Controls.Add(btnCheckout, 1, 0);

            pnlBillFooter.Controls.Add(tlpBillButtons);
            pnlBillFooter.Controls.Add(pnlTotalRow);

            pnlBillInner.Controls.Add(dgvBill);
            pnlBillInner.Controls.Add(pnlItemActionsDivider);
            pnlBillInner.Controls.Add(pnlItemActions);
            pnlBillInner.Controls.Add(pnlBillFooterDivider);
            pnlBillInner.Controls.Add(pnlBillFooter);
            pnlBillInner.Controls.Add(pnlBillTopDivider);
            pnlBillInner.Controls.Add(pnlBillHeader);
            pnlBillCard.Controls.Add(pnlBillInner);

            var spacer2 = new Panel
            {
                Dock = DockStyle.Right,
                Width = 12,
                BackColor = Theme.Cream,
            };

            // ==================== CENTER: MENU PICKER CARD ====================
            var pnlMenuCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Border,
                Padding = new Padding(1),
            };

            var pnlMenuInner = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
            };

            var tlpMenuTop = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 48,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.White,
                Padding = new Padding(10, 9, 10, 6),
            };
            tlpMenuTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            tlpMenuTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));

            txtSearchMenu = new TextBox
            {
                Font = Theme.MakeFont(10),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Tìm món...",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 8, 0),
            };
            txtSearchMenu.TextChanged += txtSearchMenu_TextChanged;

            cbbCategory = new ComboBox
            {
                Font = Theme.MakeFont(10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Theme.TextDark,
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
            };
            cbbCategory.SelectedIndexChanged += cbbCategory_SelectedIndexChanged;

            tlpMenuTop.Controls.Add(txtSearchMenu, 0, 0);
            tlpMenuTop.Controls.Add(cbbCategory, 1, 0);

            var pnlMenuTopDivider = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = Theme.Border,
            };

            dgvMenuItems = CreateStyledGrid();
            dgvMenuItems.Columns.Add("MenuId", "ID");
            dgvMenuItems.Columns.Add("MenuName", "Tên món");
            dgvMenuItems.Columns.Add("MenuCategory", "Loại");
            dgvMenuItems.Columns.Add("MenuPrice", "Giá");

            dgvMenuItems.Columns["MenuId"].Visible = false;
            dgvMenuItems.Columns["MenuName"].FillWeight = 48;
            dgvMenuItems.Columns["MenuCategory"].FillWeight = 24;
            dgvMenuItems.Columns["MenuPrice"].FillWeight = 28;

            dgvMenuItems.Columns["MenuPrice"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvMenuItems.Columns["MenuPrice"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvMenuItems.CellDoubleClick += dgvMenuItems_CellDoubleClick;

            var pnlMenuBottomDivider = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = Theme.Border,
            };

            var pnlMenuBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 54,
                BackColor = Color.White,
                Padding = new Padding(12, 9, 12, 9),
            };

            var flpQty = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                Width = 104,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 4, 0, 0),
            };

            var lblQty = new Label
            {
                Text = "SL:",
                Font = Theme.MakeFont(9.5f),
                ForeColor = Theme.TextMuted,
                AutoSize = true,
                Margin = new Padding(0, 4, 6, 0),
            };

            nudQty = new NumericUpDown
            {
                Font = Theme.MakeFont(10),
                Minimum = 1,
                Maximum = 99,
                Value = 1,
                Width = 56,
                TextAlign = HorizontalAlignment.Center,
                Margin = new Padding(0),
            };

            flpQty.Controls.Add(lblQty);
            flpQty.Controls.Add(nudQty);

            btnAddToOrder = new Button
            {
                Text = "+ Thêm món",
                Dock = DockStyle.Right,
                Width = 122,
            };
            Theme.Primary(btnAddToOrder);
            btnAddToOrder.Click += btnAddToOrder_Click;

            pnlMenuBottom.Controls.Add(flpQty);
            pnlMenuBottom.Controls.Add(btnAddToOrder);

            pnlMenuInner.Controls.Add(dgvMenuItems);
            pnlMenuInner.Controls.Add(pnlMenuBottomDivider);
            pnlMenuInner.Controls.Add(pnlMenuBottom);
            pnlMenuInner.Controls.Add(pnlMenuTopDivider);
            pnlMenuInner.Controls.Add(tlpMenuTop);
            pnlMenuCard.Controls.Add(pnlMenuInner);

            // Dock order: Fill added first, then Right, then Left
            pnlMain.Controls.Add(pnlMenuCard);
            pnlMain.Controls.Add(spacer2);
            pnlMain.Controls.Add(pnlBillCard);
            pnlMain.Controls.Add(spacer1);
            pnlMain.Controls.Add(pnlTablesCard);

            this.Controls.Add(pnlMain);
            this.Controls.Add(lblTitle);

            this.Load += OrderForm_Load;
        }

        private static DataGridView CreateStyledGrid()
        {
            var dgv = new DataGridView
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
                ColumnHeadersHeight = 42,
            };
            dgv.RowTemplate.Height = 38;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Theme.HeaderBack;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextMuted;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.HeaderBack;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.TextMuted;
            dgv.ColumnHeadersDefaultCellStyle.Font = Theme.MakeFont(9, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            dgv.DefaultCellStyle.ForeColor = Theme.TextDark;
            dgv.DefaultCellStyle.SelectionBackColor = Theme.SelectedRow;
            dgv.DefaultCellStyle.SelectionForeColor = Theme.TextDark;
            dgv.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            return dgv;
        }
    }
}
