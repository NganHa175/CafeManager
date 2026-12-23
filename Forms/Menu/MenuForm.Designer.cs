namespace CafeManagement.Forms.Menu
{
    partial class MenuForm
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
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle priceStyle = new DataGridViewCellStyle();
            lblTitle = new Label();
            pnlTop = new Panel();
            txtSearch = new TextBox();
            pnlMain = new Panel();
            pnlLeft = new Panel();
            dgvMenu = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colImage = new DataGridViewImageColumn();
            colName = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colAvailable = new DataGridViewTextBoxColumn();
            pnlBottom = new Panel();
            lblCount = new Label();
            pnlSpacer = new Panel();
            pnlRight = new Panel();
            pnlForm = new Panel();
            lblForm = new Label();
            picItemImage = new PictureBox();
            lblImageTitle = new Label();
            btnChooseImage = new Button();
            btnRemoveImage = new Button();
            lblName = new Label();
            txtName = new TextBox();
            lblCategory = new Label();
            cbbCategory = new ComboBox();
            lblPrice = new Label();
            txtPrice = new TextBox();
            chkAvailable = new CheckBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnClear = new Button();
            btnDelete = new Button();
            pnlTop.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMenu).BeginInit();
            pnlBottom.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picItemImage).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.FromArgb(52, 37, 30);
            lblTitle.Location = new Point(28, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(884, 44);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Thực đơn";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(250, 246, 240);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(28, 64);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(884, 52);
            pnlTop.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtSearch.Location = new Point(0, 10);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tìm theo tên hoặc danh mục...";
            txtSearch.Size = new Size(320, 26);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(250, 246, 240);
            pnlMain.Controls.Add(pnlLeft);
            pnlMain.Controls.Add(pnlSpacer);
            pnlMain.Controls.Add(pnlRight);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(28, 116);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(884, 484);
            pnlMain.TabIndex = 2;
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(232, 223, 212);
            pnlLeft.Controls.Add(dgvMenu);
            pnlLeft.Controls.Add(pnlBottom);
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(1);
            pnlLeft.Size = new Size(540, 484);
            pnlLeft.TabIndex = 0;
            // 
            // dgvMenu
            // 
            dgvMenu.AllowUserToAddRows = false;
            dgvMenu.AllowUserToDeleteRows = false;
            dgvMenu.AllowUserToResizeRows = false;
            dgvMenu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMenu.BackgroundColor = Color.White;
            dgvMenu.BorderStyle = BorderStyle.None;
            dgvMenu.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvMenu.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(246, 238, 228);
            headerStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            headerStyle.ForeColor = Color.FromArgb(125, 108, 96);
            headerStyle.Padding = new Padding(10, 0, 10, 0);
            headerStyle.SelectionBackColor = Color.FromArgb(246, 238, 228);
            headerStyle.SelectionForeColor = Color.FromArgb(125, 108, 96);
            headerStyle.WrapMode = DataGridViewTriState.False;
            dgvMenu.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvMenu.ColumnHeadersHeight = 42;
            dgvMenu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMenu.Columns.AddRange(new DataGridViewColumn[] { colId, colImage, colName, colPrice, colCategory, colAvailable });
            cellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = Color.White;
            cellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            cellStyle.ForeColor = Color.FromArgb(52, 37, 30);
            cellStyle.Padding = new Padding(10, 0, 10, 0);
            cellStyle.SelectionBackColor = Color.FromArgb(250, 235, 218);
            cellStyle.SelectionForeColor = Color.FromArgb(52, 37, 30);
            cellStyle.WrapMode = DataGridViewTriState.False;
            dgvMenu.DefaultCellStyle = cellStyle;
            dgvMenu.Dock = DockStyle.Fill;
            dgvMenu.EnableHeadersVisualStyles = false;
            dgvMenu.GridColor = Color.FromArgb(232, 223, 212);
            dgvMenu.Location = new Point(1, 1);
            dgvMenu.MultiSelect = false;
            dgvMenu.Name = "dgvMenu";
            dgvMenu.ReadOnly = true;
            dgvMenu.RowHeadersVisible = false;
            dgvMenu.RowTemplate.Height = 48;
            dgvMenu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMenu.Size = new Size(538, 442);
            dgvMenu.TabIndex = 0;
            dgvMenu.CellClick += dgvMenu_CellClick;
            // 
            // colId
            // 
            colId.HeaderText = "ID";
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Visible = false;
            // 
            // colImage
            // 
            colImage.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colImage.HeaderText = "Ảnh";
            colImage.ImageLayout = DataGridViewImageCellLayout.Zoom;
            colImage.Name = "colImage";
            colImage.ReadOnly = true;
            colImage.Width = 56;
            // 
            // colName
            // 
            colName.FillWeight = 38F;
            colName.HeaderText = "Tên món";
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colPrice
            // 
            priceStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colPrice.DefaultCellStyle = priceStyle;
            colPrice.FillWeight = 22F;
            colPrice.HeaderText = "Giá";
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            // 
            // colCategory
            // 
            colCategory.FillWeight = 22F;
            colCategory.HeaderText = "Danh mục";
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            // 
            // colAvailable
            // 
            colAvailable.FillWeight = 18F;
            colAvailable.HeaderText = "Trạng thái";
            colAvailable.Name = "colAvailable";
            colAvailable.ReadOnly = true;
            // 
            // pnlBottom
            // 
            pnlBottom.BackColor = Color.White;
            pnlBottom.Controls.Add(lblCount);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(1, 443);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(538, 40);
            pnlBottom.TabIndex = 1;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblCount.ForeColor = Color.FromArgb(125, 108, 96);
            lblCount.Location = new Point(14, 12);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(46, 15);
            lblCount.TabIndex = 0;
            lblCount.Text = "0 món";
            // 
            // pnlSpacer
            // 
            pnlSpacer.BackColor = Color.FromArgb(250, 246, 240);
            pnlSpacer.Dock = DockStyle.Right;
            pnlSpacer.Location = new Point(540, 0);
            pnlSpacer.Name = "pnlSpacer";
            pnlSpacer.Size = new Size(18, 484);
            pnlSpacer.TabIndex = 1;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.FromArgb(232, 223, 212);
            pnlRight.Controls.Add(pnlForm);
            pnlRight.Dock = DockStyle.Right;
            pnlRight.Location = new Point(558, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(1);
            pnlRight.Size = new Size(326, 484);
            pnlRight.TabIndex = 2;
            // 
            // pnlForm
            // 
            pnlForm.AutoScroll = true;
            pnlForm.BackColor = Color.White;
            pnlForm.Controls.Add(btnDelete);
            pnlForm.Controls.Add(btnClear);
            pnlForm.Controls.Add(btnUpdate);
            pnlForm.Controls.Add(btnAdd);
            pnlForm.Controls.Add(chkAvailable);
            pnlForm.Controls.Add(txtPrice);
            pnlForm.Controls.Add(lblPrice);
            pnlForm.Controls.Add(cbbCategory);
            pnlForm.Controls.Add(lblCategory);
            pnlForm.Controls.Add(txtName);
            pnlForm.Controls.Add(lblName);
            pnlForm.Controls.Add(btnRemoveImage);
            pnlForm.Controls.Add(btnChooseImage);
            pnlForm.Controls.Add(lblImageTitle);
            pnlForm.Controls.Add(picItemImage);
            pnlForm.Controls.Add(lblForm);
            pnlForm.Dock = DockStyle.Fill;
            pnlForm.Location = new Point(1, 1);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(324, 482);
            pnlForm.TabIndex = 0;
            // 
            // lblForm
            // 
            lblForm.AutoSize = true;
            lblForm.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblForm.ForeColor = Color.FromArgb(52, 37, 30);
            lblForm.Location = new Point(20, 14);
            lblForm.Name = "lblForm";
            lblForm.Size = new Size(106, 21);
            lblForm.TabIndex = 0;
            lblForm.Text = "Chi tiết món";
            // 
            // picItemImage
            // 
            picItemImage.BackColor = Color.FromArgb(250, 246, 240);
            picItemImage.BorderStyle = BorderStyle.FixedSingle;
            picItemImage.Location = new Point(20, 46);
            picItemImage.Name = "picItemImage";
            picItemImage.Size = new Size(116, 88);
            picItemImage.SizeMode = PictureBoxSizeMode.Zoom;
            picItemImage.TabIndex = 1;
            picItemImage.TabStop = false;
            // 
            // lblImageTitle
            // 
            lblImageTitle.AutoSize = true;
            lblImageTitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblImageTitle.ForeColor = Color.FromArgb(125, 108, 96);
            lblImageTitle.Location = new Point(148, 46);
            lblImageTitle.Name = "lblImageTitle";
            lblImageTitle.Size = new Size(84, 15);
            lblImageTitle.TabIndex = 2;
            lblImageTitle.Text = "Ảnh minh họa";
            // 
            // btnChooseImage
            // 
            btnChooseImage.BackColor = Color.White;
            btnChooseImage.Cursor = Cursors.Hand;
            btnChooseImage.FlatAppearance.BorderColor = Color.FromArgb(193, 125, 60);
            btnChooseImage.FlatAppearance.BorderSize = 1;
            btnChooseImage.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 243, 236);
            btnChooseImage.FlatStyle = FlatStyle.Flat;
            btnChooseImage.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnChooseImage.ForeColor = Color.FromArgb(193, 125, 60);
            btnChooseImage.Location = new Point(148, 70);
            btnChooseImage.Name = "btnChooseImage";
            btnChooseImage.Size = new Size(152, 28);
            btnChooseImage.TabIndex = 3;
            btnChooseImage.Text = "Chọn ảnh...";
            btnChooseImage.UseVisualStyleBackColor = false;
            btnChooseImage.Click += btnChooseImage_Click;
            // 
            // btnRemoveImage
            // 
            btnRemoveImage.BackColor = Color.White;
            btnRemoveImage.Cursor = Cursors.Hand;
            btnRemoveImage.FlatAppearance.BorderColor = Color.FromArgb(125, 108, 96);
            btnRemoveImage.FlatAppearance.BorderSize = 1;
            btnRemoveImage.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 243, 236);
            btnRemoveImage.FlatStyle = FlatStyle.Flat;
            btnRemoveImage.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnRemoveImage.ForeColor = Color.FromArgb(125, 108, 96);
            btnRemoveImage.Location = new Point(148, 106);
            btnRemoveImage.Name = "btnRemoveImage";
            btnRemoveImage.Size = new Size(152, 28);
            btnRemoveImage.TabIndex = 4;
            btnRemoveImage.Text = "Bỏ ảnh";
            btnRemoveImage.UseVisualStyleBackColor = false;
            btnRemoveImage.Click += btnRemoveImage_Click;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblName.ForeColor = Color.FromArgb(125, 108, 96);
            lblName.Location = new Point(20, 146);
            lblName.Name = "lblName";
            lblName.Size = new Size(56, 15);
            lblName.TabIndex = 5;
            lblName.Text = "Tên món";
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtName.Location = new Point(20, 166);
            txtName.Name = "txtName";
            txtName.Size = new Size(280, 26);
            txtName.TabIndex = 6;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblCategory.ForeColor = Color.FromArgb(125, 108, 96);
            lblCategory.Location = new Point(20, 202);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(64, 15);
            lblCategory.TabIndex = 7;
            lblCategory.Text = "Danh mục";
            // 
            // cbbCategory
            // 
            cbbCategory.BackColor = Color.White;
            cbbCategory.DropDownStyle = ComboBoxStyle.DropDown;
            cbbCategory.FlatStyle = FlatStyle.Flat;
            cbbCategory.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            cbbCategory.ForeColor = Color.FromArgb(52, 37, 30);
            cbbCategory.FormattingEnabled = true;
            cbbCategory.Location = new Point(20, 222);
            cbbCategory.Name = "cbbCategory";
            cbbCategory.Size = new Size(280, 27);
            cbbCategory.TabIndex = 8;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblPrice.ForeColor = Color.FromArgb(125, 108, 96);
            lblPrice.Location = new Point(20, 260);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(46, 15);
            lblPrice.TabIndex = 9;
            lblPrice.Text = "Giá (₫)";
            // 
            // txtPrice
            // 
            txtPrice.BorderStyle = BorderStyle.FixedSingle;
            txtPrice.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtPrice.Location = new Point(20, 280);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(280, 26);
            txtPrice.TabIndex = 10;
            // 
            // chkAvailable
            // 
            chkAvailable.AutoSize = true;
            chkAvailable.Checked = true;
            chkAvailable.CheckState = CheckState.Checked;
            chkAvailable.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            chkAvailable.ForeColor = Color.FromArgb(52, 37, 30);
            chkAvailable.Location = new Point(20, 316);
            chkAvailable.Name = "chkAvailable";
            chkAvailable.Size = new Size(92, 23);
            chkAvailable.TabIndex = 11;
            chkAvailable.Text = "Đang bán";
            chkAvailable.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(193, 125, 60);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 98, 42);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(20, 352);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(134, 38);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.White;
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderColor = Color.FromArgb(193, 125, 60);
            btnUpdate.FlatAppearance.BorderSize = 1;
            btnUpdate.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 243, 236);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnUpdate.ForeColor = Color.FromArgb(193, 125, 60);
            btnUpdate.Location = new Point(166, 352);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(134, 38);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.White;
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(125, 108, 96);
            btnClear.FlatAppearance.BorderSize = 1;
            btnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 243, 236);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnClear.ForeColor = Color.FromArgb(125, 108, 96);
            btnClear.Location = new Point(20, 398);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(134, 38);
            btnClear.TabIndex = 14;
            btnClear.Text = "Làm mới";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.White;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderColor = Color.FromArgb(192, 57, 43);
            btnDelete.FlatAppearance.BorderSize = 1;
            btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 243, 236);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnDelete.ForeColor = Color.FromArgb(192, 57, 43);
            btnDelete.Location = new Point(166, 398);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(134, 38);
            btnDelete.TabIndex = 15;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // MenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 240);
            ClientSize = new Size(940, 620);
            Controls.Add(pnlMain);
            Controls.Add(pnlTop);
            Controls.Add(lblTitle);
            Name = "MenuForm";
            Padding = new Padding(28, 20, 28, 20);
            Text = "Quản lý thực đơn";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMenu).EndInit();
            pnlBottom.ResumeLayout(false);
            pnlBottom.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picItemImage).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Panel pnlTop;
        private TextBox txtSearch;
        private Panel pnlMain;
        private Panel pnlLeft;
        private DataGridView dgvMenu;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewImageColumn colImage;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colAvailable;
        private Panel pnlBottom;
        private Label lblCount;
        private Panel pnlSpacer;
        private Panel pnlRight;
        private Panel pnlForm;
        private Label lblForm;
        private PictureBox picItemImage;
        private Label lblImageTitle;
        private Button btnChooseImage;
        private Button btnRemoveImage;
        private Label lblName;
        private TextBox txtName;
        private Label lblCategory;
        private ComboBox cbbCategory;
        private Label lblPrice;
        private TextBox txtPrice;
        private CheckBox chkAvailable;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnClear;
        private Button btnDelete;
    }
}
