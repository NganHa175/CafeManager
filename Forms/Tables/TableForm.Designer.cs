using CafeManagement.Helpers;

namespace CafeManagement.Forms.Tables
{
    partial class TableForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlMain = new Panel();
            dgvTable = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            TableName = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            pnlLeft = new Panel();
            btnClearTb = new Button();
            btnUpdateTb = new Button();
            btnDeleteTb = new Button();
            btnAddTb = new Button();
            lbStatus = new Label();
            cbbStatus = new ComboBox();
            lbTbName = new Label();
            tbTbName = new TextBox();
            lbTbID = new Label();
            tbTbID = new TextBox();
            pnlBottom = new Panel();
            lbTbCount = new Label();
            lbTitle = new Label();
            pnlTop = new Panel();
            tbSearch = new TextBox();
            lbSearch = new Label();
            pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTable).BeginInit();
            pnlLeft.SuspendLayout();
            pnlBottom.SuspendLayout();
            pnlTop.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMain
            // 
            pnlMain.Controls.Add(dgvTable);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 110);
            pnlMain.Margin = new Padding(4);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(20, 5, 10, 5);
            pnlMain.Size = new Size(675, 402);
            pnlMain.TabIndex = 3;
            // 
            // dgvTable
            // 
            dgvTable.AllowUserToAddRows = false;
            dgvTable.AllowUserToDeleteRows = false;
            dgvTable.AllowUserToResizeRows = false;
            dgvTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTable.BackgroundColor = Color.White;
            dgvTable.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(246, 238, 228);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(125, 108, 96);
            dataGridViewCellStyle1.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(246, 238, 228);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(125, 108, 96);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvTable.ColumnHeadersHeight = 40;
            dgvTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTable.Columns.AddRange(new DataGridViewColumn[] { Id, TableName, Status });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(52, 37, 30);
            dataGridViewCellStyle2.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(250, 235, 218);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(52, 37, 30);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvTable.DefaultCellStyle = dataGridViewCellStyle2;
            dgvTable.Dock = DockStyle.Fill;
            dgvTable.EnableHeadersVisualStyles = false;
            dgvTable.GridColor = Color.FromArgb(232, 223, 212);
            dgvTable.Location = new Point(20, 5);
            dgvTable.Margin = new Padding(4);
            dgvTable.MultiSelect = false;
            dgvTable.Name = "dgvTable";
            dgvTable.ReadOnly = true;
            dgvTable.RowHeadersVisible = false;
            dgvTable.RowHeadersWidth = 62;
            dgvTable.RowTemplate.Height = 36;
            dgvTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTable.Size = new Size(645, 392);
            dgvTable.TabIndex = 1;
            dgvTable.CellClick += dgvTable_CellClick;
            dgvTable.CellDoubleClick += dgvTable_CellDoubleClick;
            dgvTable.CellFormatting += dgvTable_CellFormatting;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.FillWeight = 20F;
            Id.HeaderText = "Mã bàn";
            Id.MinimumWidth = 70;
            Id.Name = "Id";
            Id.ReadOnly = true;
            // 
            // TableName
            // 
            TableName.DataPropertyName = "TableName";
            TableName.FillWeight = 58.3876038F;
            TableName.HeaderText = "Tên bàn";
            TableName.MinimumWidth = 150;
            TableName.Name = "TableName";
            TableName.ReadOnly = true;
            // 
            // Status
            // 
            Status.DataPropertyName = "Status";
            Status.FillWeight = 35.78595F;
            Status.HeaderText = "Trạng thái";
            Status.MinimumWidth = 110;
            Status.Name = "Status";
            Status.ReadOnly = true;
            // 
            // pnlLeft
            // 
            pnlLeft.Controls.Add(btnClearTb);
            pnlLeft.Controls.Add(btnUpdateTb);
            pnlLeft.Controls.Add(btnDeleteTb);
            pnlLeft.Controls.Add(btnAddTb);
            pnlLeft.Controls.Add(lbStatus);
            pnlLeft.Controls.Add(cbbStatus);
            pnlLeft.Controls.Add(lbTbName);
            pnlLeft.Controls.Add(tbTbName);
            pnlLeft.Controls.Add(lbTbID);
            pnlLeft.Controls.Add(tbTbID);
            pnlLeft.Dock = DockStyle.Right;
            pnlLeft.Location = new Point(675, 110);
            pnlLeft.Margin = new Padding(4);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(325, 452);
            pnlLeft.TabIndex = 4;
            // 
            // btnClearTb
            // 
            btnClearTb.BackColor = Color.White;
            btnClearTb.Cursor = Cursors.Hand;
            btnClearTb.FlatAppearance.BorderColor = Color.FromArgb(140, 120, 105);
            btnClearTb.FlatStyle = FlatStyle.Flat;
            btnClearTb.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClearTb.ForeColor = Color.FromArgb(101, 67, 33);
            btnClearTb.Location = new Point(20, 348);
            btnClearTb.Margin = new Padding(4);
            btnClearTb.Name = "btnClearTb";
            btnClearTb.Size = new Size(135, 45);
            btnClearTb.TabIndex = 17;
            btnClearTb.Text = "Làm mới";
            btnClearTb.UseVisualStyleBackColor = false;
            btnClearTb.Click += btnClearTb_Click;
            // 
            // btnUpdateTb
            // 
            btnUpdateTb.BackColor = Color.FromArgb(193, 125, 60);
            btnUpdateTb.Cursor = Cursors.Hand;
            btnUpdateTb.FlatAppearance.BorderSize = 0;
            btnUpdateTb.FlatStyle = FlatStyle.Flat;
            btnUpdateTb.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdateTb.ForeColor = Color.White;
            btnUpdateTb.Location = new Point(168, 290);
            btnUpdateTb.Margin = new Padding(4);
            btnUpdateTb.Name = "btnUpdateTb";
            btnUpdateTb.Size = new Size(135, 45);
            btnUpdateTb.TabIndex = 16;
            btnUpdateTb.Text = "Cập nhật";
            btnUpdateTb.UseVisualStyleBackColor = false;
            btnUpdateTb.Click += btnUpdateTb_Click;
            // 
            // btnDeleteTb
            // 
            btnDeleteTb.BackColor = Color.FromArgb(192, 57, 43);
            btnDeleteTb.Cursor = Cursors.Hand;
            btnDeleteTb.FlatAppearance.BorderSize = 0;
            btnDeleteTb.FlatStyle = FlatStyle.Flat;
            btnDeleteTb.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteTb.ForeColor = Color.White;
            btnDeleteTb.Location = new Point(168, 348);
            btnDeleteTb.Margin = new Padding(4);
            btnDeleteTb.Name = "btnDeleteTb";
            btnDeleteTb.Size = new Size(135, 45);
            btnDeleteTb.TabIndex = 15;
            btnDeleteTb.Text = "Xóa";
            btnDeleteTb.UseVisualStyleBackColor = false;
            btnDeleteTb.Click += btnDeleteTb_Click;
            // 
            // btnAddTb
            // 
            btnAddTb.BackColor = Color.FromArgb(193, 125, 60);
            btnAddTb.Cursor = Cursors.Hand;
            btnAddTb.FlatAppearance.BorderSize = 0;
            btnAddTb.FlatStyle = FlatStyle.Flat;
            btnAddTb.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddTb.ForeColor = Color.White;
            btnAddTb.Location = new Point(20, 290);
            btnAddTb.Margin = new Padding(4);
            btnAddTb.Name = "btnAddTb";
            btnAddTb.Size = new Size(135, 45);
            btnAddTb.TabIndex = 14;
            btnAddTb.Text = "Thêm";
            btnAddTb.UseVisualStyleBackColor = false;
            btnAddTb.Click += btnAddTb_Click;
            // 
            // lbStatus
            // 
            lbStatus.AutoSize = true;
            lbStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbStatus.ForeColor = Color.FromArgb(80, 50, 20);
            lbStatus.Location = new Point(20, 190);
            lbStatus.Margin = new Padding(4, 0, 4, 0);
            lbStatus.Name = "lbStatus";
            lbStatus.Size = new Size(96, 25);
            lbStatus.TabIndex = 13;
            lbStatus.Text = "Trạng thái";
            // 
            // cbbStatus
            // 
            cbbStatus.BackColor = Color.White;
            cbbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbStatus.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbbStatus.FormattingEnabled = true;
            cbbStatus.Location = new Point(20, 220);
            cbbStatus.Margin = new Padding(4);
            cbbStatus.Name = "cbbStatus";
            cbbStatus.Size = new Size(282, 36);
            cbbStatus.TabIndex = 11;
            // 
            // lbTbName
            // 
            lbTbName.AutoSize = true;
            lbTbName.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbTbName.ForeColor = Color.FromArgb(80, 50, 20);
            lbTbName.Location = new Point(20, 100);
            lbTbName.Margin = new Padding(4, 0, 4, 0);
            lbTbName.Name = "lbTbName";
            lbTbName.Size = new Size(168, 25);
            lbTbName.TabIndex = 10;
            lbTbName.Text = "Tên bàn (tùy chọn)";
            // 
            // tbTbName
            // 
            tbTbName.BackColor = Color.White;
            tbTbName.BorderStyle = BorderStyle.FixedSingle;
            tbTbName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbTbName.Location = new Point(20, 130);
            tbTbName.Margin = new Padding(4);
            tbTbName.Name = "tbTbName";
            tbTbName.PlaceholderText = "Tự động (vd: Bàn 1)";
            tbTbName.Size = new Size(282, 34);
            tbTbName.TabIndex = 9;
            // 
            // lbTbID
            // 
            lbTbID.AutoSize = true;
            lbTbID.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbTbID.ForeColor = Color.FromArgb(80, 50, 20);
            lbTbID.Location = new Point(20, 12);
            lbTbID.Margin = new Padding(4, 0, 4, 0);
            lbTbID.Name = "lbTbID";
            lbTbID.Size = new Size(76, 25);
            lbTbID.TabIndex = 8;
            lbTbID.Text = "Mã bàn";
            // 
            // tbTbID
            // 
            tbTbID.BackColor = Color.FromArgb(245, 240, 235);
            tbTbID.BorderStyle = BorderStyle.FixedSingle;
            tbTbID.Enabled = false;
            tbTbID.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbTbID.Location = new Point(20, 42);
            tbTbID.Margin = new Padding(4);
            tbTbID.Name = "tbTbID";
            tbTbID.ReadOnly = true;
            tbTbID.Size = new Size(282, 34);
            tbTbID.TabIndex = 7;
            // 
            // pnlBottom
            // 
            pnlBottom.Controls.Add(lbTbCount);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 512);
            pnlBottom.Margin = new Padding(4);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(675, 50);
            pnlBottom.TabIndex = 5;
            // 
            // lbTbCount
            // 
            lbTbCount.AutoSize = true;
            lbTbCount.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbTbCount.ForeColor = Color.FromArgb(101, 67, 33);
            lbTbCount.Location = new Point(20, 12);
            lbTbCount.Margin = new Padding(4, 0, 4, 0);
            lbTbCount.Name = "lbTbCount";
            lbTbCount.Size = new Size(107, 25);
            lbTbCount.TabIndex = 0;
            lbTbCount.Text = "Tổng: 0 bàn";
            // 
            // lbTitle
            // 
            lbTitle.Dock = DockStyle.Top;
            lbTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbTitle.ForeColor = Color.FromArgb(125, 108, 96);
            lbTitle.Location = new Point(0, 0);
            lbTitle.Margin = new Padding(4, 0, 4, 0);
            lbTitle.Name = "lbTitle";
            lbTitle.Padding = new Padding(20, 10, 0, 0);
            lbTitle.Size = new Size(1000, 52);
            lbTitle.TabIndex = 3;
            lbTitle.Text = "\U0001fa91 Quản lý bàn";
            lbTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(tbSearch);
            pnlTop.Controls.Add(lbSearch);
            pnlTop.Controls.Add(lbTitle);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Margin = new Padding(4);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1000, 110);
            pnlTop.TabIndex = 2;
            // 
            // tbSearch
            // 
            tbSearch.BackColor = Color.White;
            tbSearch.BorderStyle = BorderStyle.FixedSingle;
            tbSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbSearch.Location = new Point(115, 58);
            tbSearch.Margin = new Padding(4);
            tbSearch.Name = "tbSearch";
            tbSearch.PlaceholderText = "Tìm theo tên bàn...";
            tbSearch.Size = new Size(300, 34);
            tbSearch.TabIndex = 5;
            tbSearch.TextChanged += tbSearch_TextChanged;
            // 
            // lbSearch
            // 
            lbSearch.AutoSize = true;
            lbSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbSearch.ForeColor = Color.FromArgb(80, 50, 20);
            lbSearch.Location = new Point(20, 61);
            lbSearch.Margin = new Padding(4, 0, 4, 0);
            lbSearch.Name = "lbSearch";
            lbSearch.Size = new Size(95, 28);
            lbSearch.TabIndex = 4;
            lbSearch.Text = "Tìm kiếm:";
            // 
            // TableForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 240);
            ClientSize = new Size(1000, 562);
            Controls.Add(pnlMain);
            Controls.Add(pnlBottom);
            Controls.Add(pnlLeft);
            Controls.Add(pnlTop);
            Margin = new Padding(4);
            Name = "TableForm";
            Text = "Quản lý bàn";
            Load += TableForm_Load;
            pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTable).EndInit();
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            pnlBottom.ResumeLayout(false);
            pnlBottom.PerformLayout();
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel pnlMain;
        private Panel pnlLeft;
        private Panel pnlBottom;
        private Label lbTitle;
        private Panel pnlTop;
        private Label lbSearch;
        private TextBox tbSearch;
        private TextBox tbTbID;
        private Label lbTbID;
        private Label lbStatus;
        private ComboBox cbbStatus;
        private Label lbTbName;
        private TextBox tbTbName;
        private Button btnAddTb;
        private Button btnUpdateTb;
        private Button btnClearTb;
        private Button btnDeleteTb;
        private Label lbTbCount;
        private DataGridView dgvTable;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn TableName;
        private DataGridViewTextBoxColumn Status;
    }
}
