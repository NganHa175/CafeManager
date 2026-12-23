namespace CafeManagement.Forms.Orders
{
    partial class OrderForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle billHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle billCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle billQtyStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle billSubStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle menuHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle menuCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle menuPriceStyle = new DataGridViewCellStyle();
            lblTitle = new Label();
            pnlMain = new Panel();
            pnlTablesCard = new Panel();
            pnlTablesInner = new Panel();
            flpTables = new FlowLayoutPanel();
            pnlTablesDivider = new Panel();
            pnlTablesHeader = new Panel();
            lblTableSummary = new Label();
            lblTablesTitle = new Label();
            pnlSpacer1 = new Panel();
            pnlBillCard = new Panel();
            pnlBillInner = new Panel();
            dgvBill = new DataGridView();
            colOrderItemId = new DataGridViewTextBoxColumn();
            colBillMenuItemName = new DataGridViewTextBoxColumn();
            colBillQuantity = new DataGridViewTextBoxColumn();
            colBillSubtotal = new DataGridViewTextBoxColumn();
            pnlItemActionsDivider = new Panel();
            pnlItemActions = new TableLayoutPanel();
            btnQtyMinus = new Button();
            btnQtyPlus = new Button();
            btnRemoveItem = new Button();
            btnTransferTable = new Button();
            pnlBillFooterDivider = new Panel();
            pnlBillFooter = new Panel();
            tlpBillButtons = new TableLayoutPanel();
            btnCancelOrder = new Button();
            btnCheckout = new Button();
            pnlTotalRow = new Panel();
            lblTotalLabel = new Label();
            lblTotalAmount = new Label();
            pnlBillTopDivider = new Panel();
            pnlBillHeader = new Panel();
            lblOrderStatus = new Label();
            lblSelectedTable = new Label();
            pnlSpacer2 = new Panel();
            pnlMenuCard = new Panel();
            pnlMenuInner = new Panel();
            dgvMenuItems = new DataGridView();
            colMenuId = new DataGridViewTextBoxColumn();
            colMenuName = new DataGridViewTextBoxColumn();
            colMenuCategory = new DataGridViewTextBoxColumn();
            colMenuPrice = new DataGridViewTextBoxColumn();
            pnlMenuBottomDivider = new Panel();
            pnlMenuBottom = new Panel();
            pnlMenuActionRow = new Panel();
            flpQty = new FlowLayoutPanel();
            lblQty = new Label();
            nudQty = new NumericUpDown();
            btnAddToOrder = new Button();
            pnlMenuNoteRow = new Panel();
            pnlNoteInputWrap = new Panel();
            txtItemNote = new TextBox();
            picMenuPreview = new PictureBox();
            pnlMenuTopDivider = new Panel();
            tlpMenuTop = new TableLayoutPanel();
            txtSearchMenu = new TextBox();
            cbbCategory = new ComboBox();
            pnlMain.SuspendLayout();
            pnlTablesCard.SuspendLayout();
            pnlTablesInner.SuspendLayout();
            pnlTablesHeader.SuspendLayout();
            pnlBillCard.SuspendLayout();
            pnlBillInner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBill).BeginInit();
            pnlItemActions.SuspendLayout();
            pnlBillFooter.SuspendLayout();
            tlpBillButtons.SuspendLayout();
            pnlTotalRow.SuspendLayout();
            pnlBillHeader.SuspendLayout();
            pnlMenuCard.SuspendLayout();
            pnlMenuInner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMenuItems).BeginInit();
            pnlMenuBottom.SuspendLayout();
            pnlMenuActionRow.SuspendLayout();
            flpQty.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQty).BeginInit();
            pnlMenuNoteRow.SuspendLayout();
            pnlNoteInputWrap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picMenuPreview).BeginInit();
            tlpMenuTop.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.FromArgb(52, 37, 30);
            lblTitle.Location = new Point(20, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(940, 42);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Đơn hàng";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(250, 246, 240);
            pnlMain.Controls.Add(pnlMenuCard);
            pnlMain.Controls.Add(pnlSpacer2);
            pnlMain.Controls.Add(pnlBillCard);
            pnlMain.Controls.Add(pnlSpacer1);
            pnlMain.Controls.Add(pnlTablesCard);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(20, 58);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(0, 8, 0, 0);
            pnlMain.Size = new Size(940, 566);
            pnlMain.TabIndex = 1;
            // 
            // pnlTablesCard
            // 
            pnlTablesCard.BackColor = Color.FromArgb(232, 223, 212);
            pnlTablesCard.Controls.Add(pnlTablesInner);
            pnlTablesCard.Dock = DockStyle.Left;
            pnlTablesCard.Location = new Point(0, 8);
            pnlTablesCard.Name = "pnlTablesCard";
            pnlTablesCard.Padding = new Padding(1);
            pnlTablesCard.Size = new Size(262, 558);
            pnlTablesCard.TabIndex = 0;
            // 
            // pnlTablesInner
            // 
            pnlTablesInner.BackColor = Color.White;
            pnlTablesInner.Controls.Add(flpTables);
            pnlTablesInner.Controls.Add(pnlTablesDivider);
            pnlTablesInner.Controls.Add(pnlTablesHeader);
            pnlTablesInner.Dock = DockStyle.Fill;
            pnlTablesInner.Location = new Point(1, 1);
            pnlTablesInner.Name = "pnlTablesInner";
            pnlTablesInner.Size = new Size(260, 556);
            pnlTablesInner.TabIndex = 0;
            // 
            // pnlTablesHeader
            // 
            pnlTablesHeader.BackColor = Color.White;
            pnlTablesHeader.Controls.Add(lblTableSummary);
            pnlTablesHeader.Controls.Add(lblTablesTitle);
            pnlTablesHeader.Dock = DockStyle.Top;
            pnlTablesHeader.Location = new Point(0, 0);
            pnlTablesHeader.Name = "pnlTablesHeader";
            pnlTablesHeader.Padding = new Padding(12, 0, 12, 0);
            pnlTablesHeader.Size = new Size(260, 44);
            pnlTablesHeader.TabIndex = 0;
            // 
            // lblTablesTitle
            // 
            lblTablesTitle.Dock = DockStyle.Left;
            lblTablesTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            lblTablesTitle.ForeColor = Color.FromArgb(52, 37, 30);
            lblTablesTitle.Location = new Point(12, 0);
            lblTablesTitle.Name = "lblTablesTitle";
            lblTablesTitle.Size = new Size(70, 44);
            lblTablesTitle.TabIndex = 0;
            lblTablesTitle.Text = "Bàn";
            lblTablesTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTableSummary
            // 
            lblTableSummary.Dock = DockStyle.Fill;
            lblTableSummary.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblTableSummary.ForeColor = Color.FromArgb(125, 108, 96);
            lblTableSummary.Location = new Point(82, 0);
            lblTableSummary.Name = "lblTableSummary";
            lblTableSummary.Size = new Size(166, 44);
            lblTableSummary.TabIndex = 1;
            lblTableSummary.Text = "0/0 đang dùng";
            lblTableSummary.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlTablesDivider
            // 
            pnlTablesDivider.BackColor = Color.FromArgb(232, 223, 212);
            pnlTablesDivider.Dock = DockStyle.Top;
            pnlTablesDivider.Location = new Point(0, 44);
            pnlTablesDivider.Name = "pnlTablesDivider";
            pnlTablesDivider.Size = new Size(260, 1);
            pnlTablesDivider.TabIndex = 1;
            // 
            // flpTables
            // 
            flpTables.AutoScroll = true;
            flpTables.BackColor = Color.White;
            flpTables.Dock = DockStyle.Fill;
            flpTables.Location = new Point(0, 45);
            flpTables.Name = "flpTables";
            flpTables.Padding = new Padding(10, 10, 4, 8);
            flpTables.Size = new Size(260, 511);
            flpTables.TabIndex = 2;
            // 
            // pnlSpacer1
            // 
            pnlSpacer1.BackColor = Color.FromArgb(250, 246, 240);
            pnlSpacer1.Dock = DockStyle.Left;
            pnlSpacer1.Location = new Point(262, 8);
            pnlSpacer1.Name = "pnlSpacer1";
            pnlSpacer1.Size = new Size(12, 558);
            pnlSpacer1.TabIndex = 1;
            // 
            // pnlBillCard
            // 
            pnlBillCard.BackColor = Color.FromArgb(232, 223, 212);
            pnlBillCard.Controls.Add(pnlBillInner);
            pnlBillCard.Dock = DockStyle.Right;
            pnlBillCard.Location = new Point(596, 8);
            pnlBillCard.Name = "pnlBillCard";
            pnlBillCard.Padding = new Padding(1);
            pnlBillCard.Size = new Size(344, 558);
            pnlBillCard.TabIndex = 2;
            // 
            // pnlBillInner
            // 
            pnlBillInner.BackColor = Color.White;
            pnlBillInner.Controls.Add(dgvBill);
            pnlBillInner.Controls.Add(pnlItemActionsDivider);
            pnlBillInner.Controls.Add(pnlItemActions);
            pnlBillInner.Controls.Add(pnlBillFooterDivider);
            pnlBillInner.Controls.Add(pnlBillFooter);
            pnlBillInner.Controls.Add(pnlBillTopDivider);
            pnlBillInner.Controls.Add(pnlBillHeader);
            pnlBillInner.Dock = DockStyle.Fill;
            pnlBillInner.Location = new Point(1, 1);
            pnlBillInner.Name = "pnlBillInner";
            pnlBillInner.Size = new Size(342, 556);
            pnlBillInner.TabIndex = 0;
            // 
            // pnlBillHeader
            // 
            pnlBillHeader.BackColor = Color.White;
            pnlBillHeader.Controls.Add(lblOrderStatus);
            pnlBillHeader.Controls.Add(lblSelectedTable);
            pnlBillHeader.Dock = DockStyle.Top;
            pnlBillHeader.Location = new Point(0, 0);
            pnlBillHeader.Name = "pnlBillHeader";
            pnlBillHeader.Padding = new Padding(14, 10, 14, 8);
            pnlBillHeader.Size = new Size(342, 68);
            pnlBillHeader.TabIndex = 0;
            // 
            // lblSelectedTable
            // 
            lblSelectedTable.Dock = DockStyle.Top;
            lblSelectedTable.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblSelectedTable.ForeColor = Color.FromArgb(52, 37, 30);
            lblSelectedTable.Location = new Point(14, 10);
            lblSelectedTable.Name = "lblSelectedTable";
            lblSelectedTable.Size = new Size(314, 28);
            lblSelectedTable.TabIndex = 0;
            lblSelectedTable.Text = "Chưa chọn bàn";
            lblSelectedTable.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblOrderStatus
            // 
            lblOrderStatus.Dock = DockStyle.Top;
            lblOrderStatus.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblOrderStatus.ForeColor = Color.FromArgb(125, 108, 96);
            lblOrderStatus.Location = new Point(14, 38);
            lblOrderStatus.Name = "lblOrderStatus";
            lblOrderStatus.Size = new Size(314, 22);
            lblOrderStatus.TabIndex = 1;
            lblOrderStatus.Text = "Chọn bàn ở cột trái để bắt đầu";
            lblOrderStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlBillTopDivider
            // 
            pnlBillTopDivider.BackColor = Color.FromArgb(232, 223, 212);
            pnlBillTopDivider.Dock = DockStyle.Top;
            pnlBillTopDivider.Location = new Point(0, 68);
            pnlBillTopDivider.Name = "pnlBillTopDivider";
            pnlBillTopDivider.Size = new Size(342, 1);
            pnlBillTopDivider.TabIndex = 1;
            // 
            // dgvBill
            // 
            dgvBill.AllowUserToAddRows = false;
            dgvBill.AllowUserToDeleteRows = false;
            dgvBill.AllowUserToResizeRows = false;
            dgvBill.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBill.BackgroundColor = Color.White;
            dgvBill.BorderStyle = BorderStyle.None;
            dgvBill.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvBill.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            billHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            billHeaderStyle.BackColor = Color.FromArgb(246, 238, 228);
            billHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            billHeaderStyle.ForeColor = Color.FromArgb(125, 108, 96);
            billHeaderStyle.Padding = new Padding(8, 0, 8, 0);
            billHeaderStyle.SelectionBackColor = Color.FromArgb(246, 238, 228);
            billHeaderStyle.SelectionForeColor = Color.FromArgb(125, 108, 96);
            billHeaderStyle.WrapMode = DataGridViewTriState.False;
            dgvBill.ColumnHeadersDefaultCellStyle = billHeaderStyle;
            dgvBill.ColumnHeadersHeight = 42;
            dgvBill.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBill.Columns.AddRange(new DataGridViewColumn[] { colOrderItemId, colBillMenuItemName, colBillQuantity, colBillSubtotal });
            billCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            billCellStyle.BackColor = Color.White;
            billCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            billCellStyle.ForeColor = Color.FromArgb(52, 37, 30);
            billCellStyle.Padding = new Padding(8, 0, 8, 0);
            billCellStyle.SelectionBackColor = Color.FromArgb(250, 235, 218);
            billCellStyle.SelectionForeColor = Color.FromArgb(52, 37, 30);
            billCellStyle.WrapMode = DataGridViewTriState.False;
            dgvBill.DefaultCellStyle = billCellStyle;
            dgvBill.Dock = DockStyle.Fill;
            dgvBill.EnableHeadersVisualStyles = false;
            dgvBill.GridColor = Color.FromArgb(232, 223, 212);
            dgvBill.Location = new Point(0, 69);
            dgvBill.MultiSelect = false;
            dgvBill.Name = "dgvBill";
            dgvBill.ReadOnly = true;
            dgvBill.RowHeadersVisible = false;
            dgvBill.RowTemplate.Height = 38;
            dgvBill.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBill.Size = new Size(342, 323);
            dgvBill.TabIndex = 2;
            // 
            // colOrderItemId
            // 
            colOrderItemId.HeaderText = "ID";
            colOrderItemId.Name = "colOrderItemId";
            colOrderItemId.ReadOnly = true;
            colOrderItemId.Visible = false;
            // 
            // colBillMenuItemName
            // 
            colBillMenuItemName.FillWeight = 42F;
            colBillMenuItemName.HeaderText = "Món";
            colBillMenuItemName.Name = "colBillMenuItemName";
            colBillMenuItemName.ReadOnly = true;
            // 
            // colBillQuantity
            // 
            billQtyStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colBillQuantity.DefaultCellStyle = billQtyStyle;
            colBillQuantity.FillWeight = 15F;
            colBillQuantity.HeaderText = "SL";
            colBillQuantity.Name = "colBillQuantity";
            colBillQuantity.ReadOnly = true;
            // 
            // colBillSubtotal
            // 
            billSubStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colBillSubtotal.DefaultCellStyle = billSubStyle;
            colBillSubtotal.FillWeight = 43F;
            colBillSubtotal.HeaderText = "Thành tiền";
            colBillSubtotal.Name = "colBillSubtotal";
            colBillSubtotal.ReadOnly = true;
            // 
            // pnlItemActionsDivider
            // 
            pnlItemActionsDivider.BackColor = Color.FromArgb(232, 223, 212);
            pnlItemActionsDivider.Dock = DockStyle.Bottom;
            pnlItemActionsDivider.Location = new Point(0, 392);
            pnlItemActionsDivider.Name = "pnlItemActionsDivider";
            pnlItemActionsDivider.Size = new Size(342, 1);
            pnlItemActionsDivider.TabIndex = 3;
            // 
            // pnlItemActions
            // 
            pnlItemActions.BackColor = Color.White;
            pnlItemActions.ColumnCount = 4;
            pnlItemActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42F));
            pnlItemActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42F));
            pnlItemActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            pnlItemActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            pnlItemActions.Controls.Add(btnQtyMinus, 0, 0);
            pnlItemActions.Controls.Add(btnQtyPlus, 1, 0);
            pnlItemActions.Controls.Add(btnRemoveItem, 2, 0);
            pnlItemActions.Controls.Add(btnTransferTable, 3, 0);
            pnlItemActions.Dock = DockStyle.Bottom;
            pnlItemActions.Location = new Point(0, 393);
            pnlItemActions.Name = "pnlItemActions";
            pnlItemActions.Padding = new Padding(12, 8, 12, 8);
            pnlItemActions.RowCount = 1;
            pnlItemActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlItemActions.Size = new Size(342, 52);
            pnlItemActions.TabIndex = 4;
            // 
            // btnQtyMinus
            // 
            btnQtyMinus.BackColor = Color.White;
            btnQtyMinus.Cursor = Cursors.Hand;
            btnQtyMinus.Dock = DockStyle.Fill;
            btnQtyMinus.FlatAppearance.BorderColor = Color.FromArgb(52, 37, 30);
            btnQtyMinus.FlatAppearance.BorderSize = 1;
            btnQtyMinus.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 243, 236);
            btnQtyMinus.FlatStyle = FlatStyle.Flat;
            btnQtyMinus.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnQtyMinus.ForeColor = Color.FromArgb(52, 37, 30);
            btnQtyMinus.Location = new Point(12, 8);
            btnQtyMinus.Margin = new Padding(0, 0, 4, 0);
            btnQtyMinus.Name = "btnQtyMinus";
            btnQtyMinus.Size = new Size(38, 36);
            btnQtyMinus.TabIndex = 0;
            btnQtyMinus.Text = "−";
            btnQtyMinus.UseVisualStyleBackColor = false;
            btnQtyMinus.Click += btnQtyMinus_Click;
            // 
            // btnQtyPlus
            // 
            btnQtyPlus.BackColor = Color.White;
            btnQtyPlus.Cursor = Cursors.Hand;
            btnQtyPlus.Dock = DockStyle.Fill;
            btnQtyPlus.FlatAppearance.BorderColor = Color.FromArgb(52, 37, 30);
            btnQtyPlus.FlatAppearance.BorderSize = 1;
            btnQtyPlus.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 243, 236);
            btnQtyPlus.FlatStyle = FlatStyle.Flat;
            btnQtyPlus.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnQtyPlus.ForeColor = Color.FromArgb(52, 37, 30);
            btnQtyPlus.Location = new Point(54, 8);
            btnQtyPlus.Margin = new Padding(0, 0, 6, 0);
            btnQtyPlus.Name = "btnQtyPlus";
            btnQtyPlus.Size = new Size(36, 36);
            btnQtyPlus.TabIndex = 1;
            btnQtyPlus.Text = "+";
            btnQtyPlus.UseVisualStyleBackColor = false;
            btnQtyPlus.Click += btnQtyPlus_Click;
            // 
            // btnRemoveItem
            // 
            btnRemoveItem.BackColor = Color.White;
            btnRemoveItem.Cursor = Cursors.Hand;
            btnRemoveItem.Dock = DockStyle.Fill;
            btnRemoveItem.FlatAppearance.BorderColor = Color.FromArgb(192, 57, 43);
            btnRemoveItem.FlatAppearance.BorderSize = 1;
            btnRemoveItem.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 243, 236);
            btnRemoveItem.FlatStyle = FlatStyle.Flat;
            btnRemoveItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnRemoveItem.ForeColor = Color.FromArgb(192, 57, 43);
            btnRemoveItem.Location = new Point(96, 8);
            btnRemoveItem.Margin = new Padding(0, 0, 6, 0);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(101, 36);
            btnRemoveItem.TabIndex = 2;
            btnRemoveItem.Text = "Xóa món";
            btnRemoveItem.UseVisualStyleBackColor = false;
            btnRemoveItem.Click += btnRemoveItem_Click;
            // 
            // btnTransferTable
            // 
            btnTransferTable.BackColor = Color.White;
            btnTransferTable.Cursor = Cursors.Hand;
            btnTransferTable.Dock = DockStyle.Fill;
            btnTransferTable.FlatAppearance.BorderColor = Color.FromArgb(193, 125, 60);
            btnTransferTable.FlatAppearance.BorderSize = 1;
            btnTransferTable.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 243, 236);
            btnTransferTable.FlatStyle = FlatStyle.Flat;
            btnTransferTable.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnTransferTable.ForeColor = Color.FromArgb(193, 125, 60);
            btnTransferTable.Location = new Point(203, 8);
            btnTransferTable.Margin = new Padding(0);
            btnTransferTable.Name = "btnTransferTable";
            btnTransferTable.Size = new Size(127, 36);
            btnTransferTable.TabIndex = 3;
            btnTransferTable.Text = "Chuyển bàn";
            btnTransferTable.UseVisualStyleBackColor = false;
            btnTransferTable.Click += btnTransferTable_Click;
            // 
            // pnlBillFooterDivider
            // 
            pnlBillFooterDivider.BackColor = Color.FromArgb(232, 223, 212);
            pnlBillFooterDivider.Dock = DockStyle.Bottom;
            pnlBillFooterDivider.Location = new Point(0, 445);
            pnlBillFooterDivider.Name = "pnlBillFooterDivider";
            pnlBillFooterDivider.Size = new Size(342, 1);
            pnlBillFooterDivider.TabIndex = 5;
            // 
            // pnlBillFooter
            // 
            pnlBillFooter.BackColor = Color.FromArgb(246, 238, 228);
            pnlBillFooter.Controls.Add(tlpBillButtons);
            pnlBillFooter.Controls.Add(pnlTotalRow);
            pnlBillFooter.Dock = DockStyle.Bottom;
            pnlBillFooter.Location = new Point(0, 446);
            pnlBillFooter.Name = "pnlBillFooter";
            pnlBillFooter.Padding = new Padding(14, 10, 14, 12);
            pnlBillFooter.Size = new Size(342, 110);
            pnlBillFooter.TabIndex = 6;
            // 
            // pnlTotalRow
            // 
            pnlTotalRow.BackColor = Color.FromArgb(246, 238, 228);
            pnlTotalRow.Controls.Add(lblTotalLabel);
            pnlTotalRow.Controls.Add(lblTotalAmount);
            pnlTotalRow.Dock = DockStyle.Top;
            pnlTotalRow.Location = new Point(14, 10);
            pnlTotalRow.Name = "pnlTotalRow";
            pnlTotalRow.Size = new Size(314, 36);
            pnlTotalRow.TabIndex = 0;
            // 
            // lblTotalLabel
            // 
            lblTotalLabel.AutoSize = true;
            lblTotalLabel.Dock = DockStyle.Left;
            lblTotalLabel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblTotalLabel.ForeColor = Color.FromArgb(52, 37, 30);
            lblTotalLabel.Location = new Point(0, 0);
            lblTotalLabel.Name = "lblTotalLabel";
            lblTotalLabel.Size = new Size(88, 19);
            lblTotalLabel.TabIndex = 0;
            lblTotalLabel.Text = "Tổng cộng:";
            lblTotalLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Dock = DockStyle.Right;
            lblTotalAmount.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
            lblTotalAmount.ForeColor = Color.FromArgb(160, 98, 42);
            lblTotalAmount.Location = new Point(275, 0);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(39, 25);
            lblTotalAmount.TabIndex = 1;
            lblTotalAmount.Text = "0 ₫";
            lblTotalAmount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tlpBillButtons
            // 
            tlpBillButtons.BackColor = Color.FromArgb(246, 238, 228);
            tlpBillButtons.ColumnCount = 2;
            tlpBillButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpBillButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlpBillButtons.Controls.Add(btnCancelOrder, 0, 0);
            tlpBillButtons.Controls.Add(btnCheckout, 1, 0);
            tlpBillButtons.Dock = DockStyle.Bottom;
            tlpBillButtons.Location = new Point(14, 58);
            tlpBillButtons.Name = "tlpBillButtons";
            tlpBillButtons.RowCount = 1;
            tlpBillButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBillButtons.Size = new Size(314, 40);
            tlpBillButtons.TabIndex = 1;
            // 
            // btnCancelOrder
            // 
            btnCancelOrder.BackColor = Color.White;
            btnCancelOrder.Cursor = Cursors.Hand;
            btnCancelOrder.Dock = DockStyle.Fill;
            btnCancelOrder.FlatAppearance.BorderColor = Color.FromArgb(192, 57, 43);
            btnCancelOrder.FlatAppearance.BorderSize = 1;
            btnCancelOrder.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 243, 236);
            btnCancelOrder.FlatStyle = FlatStyle.Flat;
            btnCancelOrder.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnCancelOrder.ForeColor = Color.FromArgb(192, 57, 43);
            btnCancelOrder.Location = new Point(0, 0);
            btnCancelOrder.Margin = new Padding(0, 0, 5, 0);
            btnCancelOrder.Name = "btnCancelOrder";
            btnCancelOrder.Size = new Size(126, 40);
            btnCancelOrder.TabIndex = 0;
            btnCancelOrder.Text = "Hủy đơn";
            btnCancelOrder.UseVisualStyleBackColor = false;
            btnCancelOrder.Click += btnCancelOrder_Click;
            // 
            // btnCheckout
            // 
            btnCheckout.BackColor = Color.FromArgb(193, 125, 60);
            btnCheckout.Cursor = Cursors.Hand;
            btnCheckout.Dock = DockStyle.Fill;
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 98, 42);
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Location = new Point(136, 0);
            btnCheckout.Margin = new Padding(5, 0, 0, 0);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(178, 40);
            btnCheckout.TabIndex = 1;
            btnCheckout.Text = "Thanh toán";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;
            // 
            // pnlSpacer2
            // 
            pnlSpacer2.BackColor = Color.FromArgb(250, 246, 240);
            pnlSpacer2.Dock = DockStyle.Right;
            pnlSpacer2.Location = new Point(584, 8);
            pnlSpacer2.Name = "pnlSpacer2";
            pnlSpacer2.Size = new Size(12, 558);
            pnlSpacer2.TabIndex = 3;
            // 
            // pnlMenuCard
            // 
            pnlMenuCard.BackColor = Color.FromArgb(232, 223, 212);
            pnlMenuCard.Controls.Add(pnlMenuInner);
            pnlMenuCard.Dock = DockStyle.Fill;
            pnlMenuCard.Location = new Point(274, 8);
            pnlMenuCard.Name = "pnlMenuCard";
            pnlMenuCard.Padding = new Padding(1);
            pnlMenuCard.Size = new Size(310, 558);
            pnlMenuCard.TabIndex = 4;
            // 
            // pnlMenuInner
            // 
            pnlMenuInner.BackColor = Color.White;
            pnlMenuInner.Controls.Add(dgvMenuItems);
            pnlMenuInner.Controls.Add(pnlMenuBottomDivider);
            pnlMenuInner.Controls.Add(pnlMenuBottom);
            pnlMenuInner.Controls.Add(pnlMenuTopDivider);
            pnlMenuInner.Controls.Add(tlpMenuTop);
            pnlMenuInner.Dock = DockStyle.Fill;
            pnlMenuInner.Location = new Point(1, 1);
            pnlMenuInner.Name = "pnlMenuInner";
            pnlMenuInner.Size = new Size(308, 556);
            pnlMenuInner.TabIndex = 0;
            // 
            // tlpMenuTop
            // 
            tlpMenuTop.BackColor = Color.White;
            tlpMenuTop.ColumnCount = 2;
            tlpMenuTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpMenuTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpMenuTop.Controls.Add(txtSearchMenu, 0, 0);
            tlpMenuTop.Controls.Add(cbbCategory, 1, 0);
            tlpMenuTop.Dock = DockStyle.Top;
            tlpMenuTop.Location = new Point(0, 0);
            tlpMenuTop.Name = "tlpMenuTop";
            tlpMenuTop.Padding = new Padding(10, 9, 10, 6);
            tlpMenuTop.RowCount = 1;
            tlpMenuTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMenuTop.Size = new Size(308, 48);
            tlpMenuTop.TabIndex = 0;
            // 
            // txtSearchMenu
            // 
            txtSearchMenu.BorderStyle = BorderStyle.FixedSingle;
            txtSearchMenu.Dock = DockStyle.Fill;
            txtSearchMenu.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            txtSearchMenu.Location = new Point(10, 9);
            txtSearchMenu.Margin = new Padding(0, 0, 8, 0);
            txtSearchMenu.Name = "txtSearchMenu";
            txtSearchMenu.PlaceholderText = "Tìm món...";
            txtSearchMenu.Size = new Size(164, 25);
            txtSearchMenu.TabIndex = 0;
            txtSearchMenu.TextChanged += txtSearchMenu_TextChanged;
            // 
            // cbbCategory
            // 
            cbbCategory.BackColor = Color.White;
            cbbCategory.Dock = DockStyle.Fill;
            cbbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbCategory.FlatStyle = FlatStyle.Flat;
            cbbCategory.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            cbbCategory.ForeColor = Color.FromArgb(52, 37, 30);
            cbbCategory.FormattingEnabled = true;
            cbbCategory.Location = new Point(182, 9);
            cbbCategory.Margin = new Padding(0);
            cbbCategory.Name = "cbbCategory";
            cbbCategory.Size = new Size(116, 25);
            cbbCategory.TabIndex = 1;
            cbbCategory.SelectedIndexChanged += cbbCategory_SelectedIndexChanged;
            // 
            // pnlMenuTopDivider
            // 
            pnlMenuTopDivider.BackColor = Color.FromArgb(232, 223, 212);
            pnlMenuTopDivider.Dock = DockStyle.Top;
            pnlMenuTopDivider.Location = new Point(0, 48);
            pnlMenuTopDivider.Name = "pnlMenuTopDivider";
            pnlMenuTopDivider.Size = new Size(308, 1);
            pnlMenuTopDivider.TabIndex = 1;
            // 
            // dgvMenuItems
            // 
            dgvMenuItems.AllowUserToAddRows = false;
            dgvMenuItems.AllowUserToDeleteRows = false;
            dgvMenuItems.AllowUserToResizeRows = false;
            dgvMenuItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMenuItems.BackgroundColor = Color.White;
            dgvMenuItems.BorderStyle = BorderStyle.None;
            dgvMenuItems.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvMenuItems.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            menuHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            menuHeaderStyle.BackColor = Color.FromArgb(246, 238, 228);
            menuHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            menuHeaderStyle.ForeColor = Color.FromArgb(125, 108, 96);
            menuHeaderStyle.Padding = new Padding(8, 0, 8, 0);
            menuHeaderStyle.SelectionBackColor = Color.FromArgb(246, 238, 228);
            menuHeaderStyle.SelectionForeColor = Color.FromArgb(125, 108, 96);
            menuHeaderStyle.WrapMode = DataGridViewTriState.False;
            dgvMenuItems.ColumnHeadersDefaultCellStyle = menuHeaderStyle;
            dgvMenuItems.ColumnHeadersHeight = 42;
            dgvMenuItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMenuItems.Columns.AddRange(new DataGridViewColumn[] { colMenuId, colMenuName, colMenuCategory, colMenuPrice });
            menuCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            menuCellStyle.BackColor = Color.White;
            menuCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            menuCellStyle.ForeColor = Color.FromArgb(52, 37, 30);
            menuCellStyle.Padding = new Padding(8, 0, 8, 0);
            menuCellStyle.SelectionBackColor = Color.FromArgb(250, 235, 218);
            menuCellStyle.SelectionForeColor = Color.FromArgb(52, 37, 30);
            menuCellStyle.WrapMode = DataGridViewTriState.False;
            dgvMenuItems.DefaultCellStyle = menuCellStyle;
            dgvMenuItems.Dock = DockStyle.Fill;
            dgvMenuItems.EnableHeadersVisualStyles = false;
            dgvMenuItems.GridColor = Color.FromArgb(232, 223, 212);
            dgvMenuItems.Location = new Point(0, 49);
            dgvMenuItems.MultiSelect = false;
            dgvMenuItems.Name = "dgvMenuItems";
            dgvMenuItems.ReadOnly = true;
            dgvMenuItems.RowHeadersVisible = false;
            dgvMenuItems.RowTemplate.Height = 38;
            dgvMenuItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMenuItems.Size = new Size(308, 404);
            dgvMenuItems.TabIndex = 2;
            dgvMenuItems.CellDoubleClick += dgvMenuItems_CellDoubleClick;
            dgvMenuItems.SelectionChanged += dgvMenuItems_SelectionChanged;
            // 
            // colMenuId
            // 
            colMenuId.HeaderText = "ID";
            colMenuId.Name = "colMenuId";
            colMenuId.ReadOnly = true;
            colMenuId.Visible = false;
            // 
            // colMenuName
            // 
            colMenuName.FillWeight = 48F;
            colMenuName.HeaderText = "Tên món";
            colMenuName.Name = "colMenuName";
            colMenuName.ReadOnly = true;
            // 
            // colMenuCategory
            // 
            colMenuCategory.FillWeight = 24F;
            colMenuCategory.HeaderText = "Loại";
            colMenuCategory.Name = "colMenuCategory";
            colMenuCategory.ReadOnly = true;
            // 
            // colMenuPrice
            // 
            menuPriceStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colMenuPrice.DefaultCellStyle = menuPriceStyle;
            colMenuPrice.FillWeight = 28F;
            colMenuPrice.HeaderText = "Giá";
            colMenuPrice.Name = "colMenuPrice";
            colMenuPrice.ReadOnly = true;
            // 
            // pnlMenuBottomDivider
            // 
            pnlMenuBottomDivider.BackColor = Color.FromArgb(232, 223, 212);
            pnlMenuBottomDivider.Dock = DockStyle.Bottom;
            pnlMenuBottomDivider.Location = new Point(0, 453);
            pnlMenuBottomDivider.Name = "pnlMenuBottomDivider";
            pnlMenuBottomDivider.Size = new Size(308, 1);
            pnlMenuBottomDivider.TabIndex = 3;
            // 
            // pnlMenuBottom
            // 
            pnlMenuBottom.BackColor = Color.White;
            pnlMenuBottom.Controls.Add(pnlMenuActionRow);
            pnlMenuBottom.Controls.Add(pnlMenuNoteRow);
            pnlMenuBottom.Dock = DockStyle.Bottom;
            pnlMenuBottom.Location = new Point(0, 454);
            pnlMenuBottom.Name = "pnlMenuBottom";
            pnlMenuBottom.Padding = new Padding(10, 8, 10, 8);
            pnlMenuBottom.Size = new Size(308, 102);
            pnlMenuBottom.TabIndex = 4;
            // 
            // pnlMenuNoteRow
            // 
            pnlMenuNoteRow.BackColor = Color.White;
            pnlMenuNoteRow.Controls.Add(pnlNoteInputWrap);
            pnlMenuNoteRow.Controls.Add(picMenuPreview);
            pnlMenuNoteRow.Dock = DockStyle.Top;
            pnlMenuNoteRow.Location = new Point(10, 8);
            pnlMenuNoteRow.Name = "pnlMenuNoteRow";
            pnlMenuNoteRow.Padding = new Padding(0, 0, 0, 6);
            pnlMenuNoteRow.Size = new Size(288, 46);
            pnlMenuNoteRow.TabIndex = 0;
            // 
            // picMenuPreview
            // 
            picMenuPreview.BackColor = Color.FromArgb(250, 246, 240);
            picMenuPreview.BorderStyle = BorderStyle.FixedSingle;
            picMenuPreview.Dock = DockStyle.Left;
            picMenuPreview.Location = new Point(0, 0);
            picMenuPreview.Name = "picMenuPreview";
            picMenuPreview.Size = new Size(40, 40);
            picMenuPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picMenuPreview.TabIndex = 0;
            picMenuPreview.TabStop = false;
            // 
            // pnlNoteInputWrap
            // 
            pnlNoteInputWrap.BackColor = Color.White;
            pnlNoteInputWrap.Controls.Add(txtItemNote);
            pnlNoteInputWrap.Dock = DockStyle.Fill;
            pnlNoteInputWrap.Location = new Point(40, 0);
            pnlNoteInputWrap.Name = "pnlNoteInputWrap";
            pnlNoteInputWrap.Padding = new Padding(8, 7, 0, 0);
            pnlNoteInputWrap.Size = new Size(248, 40);
            pnlNoteInputWrap.TabIndex = 1;
            // 
            // txtItemNote
            // 
            txtItemNote.BorderStyle = BorderStyle.FixedSingle;
            txtItemNote.Dock = DockStyle.Top;
            txtItemNote.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtItemNote.Location = new Point(8, 7);
            txtItemNote.Name = "txtItemNote";
            txtItemNote.PlaceholderText = "Ghi chú món (ít đá, ít đường...)";
            txtItemNote.Size = new Size(240, 24);
            txtItemNote.TabIndex = 0;
            // 
            // pnlMenuActionRow
            // 
            pnlMenuActionRow.BackColor = Color.White;
            pnlMenuActionRow.Controls.Add(flpQty);
            pnlMenuActionRow.Controls.Add(btnAddToOrder);
            pnlMenuActionRow.Dock = DockStyle.Bottom;
            pnlMenuActionRow.Location = new Point(10, 56);
            pnlMenuActionRow.Name = "pnlMenuActionRow";
            pnlMenuActionRow.Size = new Size(288, 38);
            pnlMenuActionRow.TabIndex = 1;
            // 
            // flpQty
            // 
            flpQty.Controls.Add(lblQty);
            flpQty.Controls.Add(nudQty);
            flpQty.Dock = DockStyle.Left;
            flpQty.Location = new Point(0, 0);
            flpQty.Name = "flpQty";
            flpQty.Padding = new Padding(0, 5, 0, 0);
            flpQty.Size = new Size(104, 38);
            flpQty.TabIndex = 0;
            flpQty.WrapContents = false;
            // 
            // lblQty
            // 
            lblQty.AutoSize = true;
            lblQty.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblQty.ForeColor = Color.FromArgb(125, 108, 96);
            lblQty.Location = new Point(0, 9);
            lblQty.Margin = new Padding(0, 4, 6, 0);
            lblQty.Name = "lblQty";
            lblQty.Size = new Size(25, 17);
            lblQty.TabIndex = 0;
            lblQty.Text = "SL:";
            // 
            // nudQty
            // 
            nudQty.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            nudQty.Location = new Point(31, 5);
            nudQty.Margin = new Padding(0);
            nudQty.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            nudQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQty.Name = "nudQty";
            nudQty.Size = new Size(56, 25);
            nudQty.TabIndex = 1;
            nudQty.TextAlign = HorizontalAlignment.Center;
            nudQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAddToOrder
            // 
            btnAddToOrder.BackColor = Color.FromArgb(193, 125, 60);
            btnAddToOrder.Cursor = Cursors.Hand;
            btnAddToOrder.Dock = DockStyle.Right;
            btnAddToOrder.FlatAppearance.BorderSize = 0;
            btnAddToOrder.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 98, 42);
            btnAddToOrder.FlatStyle = FlatStyle.Flat;
            btnAddToOrder.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnAddToOrder.ForeColor = Color.White;
            btnAddToOrder.Location = new Point(166, 0);
            btnAddToOrder.Name = "btnAddToOrder";
            btnAddToOrder.Size = new Size(122, 38);
            btnAddToOrder.TabIndex = 1;
            btnAddToOrder.Text = "+ Thêm món";
            btnAddToOrder.UseVisualStyleBackColor = false;
            btnAddToOrder.Click += btnAddToOrder_Click;
            // 
            // OrderForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 240);
            ClientSize = new Size(980, 640);
            Controls.Add(pnlMain);
            Controls.Add(lblTitle);
            Name = "OrderForm";
            Padding = new Padding(20, 16, 20, 16);
            Text = "Đơn hàng";
            Load += OrderForm_Load;
            pnlMain.ResumeLayout(false);
            pnlTablesCard.ResumeLayout(false);
            pnlTablesInner.ResumeLayout(false);
            pnlTablesHeader.ResumeLayout(false);
            pnlBillCard.ResumeLayout(false);
            pnlBillInner.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBill).EndInit();
            pnlItemActions.ResumeLayout(false);
            pnlBillFooter.ResumeLayout(false);
            tlpBillButtons.ResumeLayout(false);
            pnlTotalRow.ResumeLayout(false);
            pnlTotalRow.PerformLayout();
            pnlBillHeader.ResumeLayout(false);
            pnlMenuCard.ResumeLayout(false);
            pnlMenuInner.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMenuItems).EndInit();
            pnlMenuBottom.ResumeLayout(false);
            pnlMenuActionRow.ResumeLayout(false);
            flpQty.ResumeLayout(false);
            flpQty.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQty).EndInit();
            pnlMenuNoteRow.ResumeLayout(false);
            pnlNoteInputWrap.ResumeLayout(false);
            pnlNoteInputWrap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picMenuPreview).EndInit();
            tlpMenuTop.ResumeLayout(false);
            tlpMenuTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Panel pnlMain;
        private Panel pnlTablesCard;
        private Panel pnlTablesInner;
        private Panel pnlTablesHeader;
        private Label lblTablesTitle;
        private Label lblTableSummary;
        private Panel pnlTablesDivider;
        private FlowLayoutPanel flpTables;
        private Panel pnlSpacer1;
        private Panel pnlBillCard;
        private Panel pnlBillInner;
        private Panel pnlBillHeader;
        private Label lblSelectedTable;
        private Label lblOrderStatus;
        private Panel pnlBillTopDivider;
        private DataGridView dgvBill;
        private DataGridViewTextBoxColumn colOrderItemId;
        private DataGridViewTextBoxColumn colBillMenuItemName;
        private DataGridViewTextBoxColumn colBillQuantity;
        private DataGridViewTextBoxColumn colBillSubtotal;
        private Panel pnlItemActionsDivider;
        private TableLayoutPanel pnlItemActions;
        private Button btnQtyMinus;
        private Button btnQtyPlus;
        private Button btnRemoveItem;
        private Button btnTransferTable;
        private Panel pnlBillFooterDivider;
        private Panel pnlBillFooter;
        private Panel pnlTotalRow;
        private Label lblTotalLabel;
        private Label lblTotalAmount;
        private TableLayoutPanel tlpBillButtons;
        private Button btnCancelOrder;
        private Button btnCheckout;
        private Panel pnlSpacer2;
        private Panel pnlMenuCard;
        private Panel pnlMenuInner;
        private TableLayoutPanel tlpMenuTop;
        private TextBox txtSearchMenu;
        private ComboBox cbbCategory;
        private Panel pnlMenuTopDivider;
        private DataGridView dgvMenuItems;
        private DataGridViewTextBoxColumn colMenuId;
        private DataGridViewTextBoxColumn colMenuName;
        private DataGridViewTextBoxColumn colMenuCategory;
        private DataGridViewTextBoxColumn colMenuPrice;
        private Panel pnlMenuBottomDivider;
        private Panel pnlMenuBottom;
        private Panel pnlMenuNoteRow;
        private PictureBox picMenuPreview;
        private Panel pnlNoteInputWrap;
        private TextBox txtItemNote;
        private Panel pnlMenuActionRow;
        private FlowLayoutPanel flpQty;
        private Label lblQty;
        private NumericUpDown nudQty;
        private Button btnAddToOrder;
    }
}
