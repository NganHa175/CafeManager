using CafeManagement.Helpers;

namespace CafeManagement.Forms.Tables
{
    partial class TableForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lbTitle = null!;
        private TextBox tbSearch = null!;
        private DataGridView dgvTable = null!;
        private DataGridViewTextBoxColumn Id = null!;
        private DataGridViewTextBoxColumn TableName = null!;
        private DataGridViewTextBoxColumn Status = null!;
        private Label lbTbCount = null!;
        private Panel pnlRight = null!;
        private Label lbTbID = null!;
        private TextBox tbTbID = null!;
        private Label lbTbName = null!;
        private TextBox tbTbName = null!;
        private Label lbStatus = null!;
        private ComboBox cbbStatus = null!;
        private Button btnAddTb = null!;
        private Button btnUpdateTb = null!;
        private Button btnClearTb = null!;
        private Button btnDeleteTb = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Text = "Table Management";
            this.BackColor = Theme.Cream;
            this.Padding = new Padding(28, 20, 28, 20);

            lbTitle = new Label
            {
                Text = "Tables",
                Font = Theme.MakeFont(20, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Dock = DockStyle.Top,
                Height = 44,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Theme.Cream,
            };

            tbSearch = new TextBox
            {
                Font = Theme.MakeFont(10.5f),
                Location = new Point(0, 10),
                Width = 300,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Search by table name...",
            };
            tbSearch.TextChanged += tbSearch_TextChanged;
            pnlTop.Controls.Add(tbSearch);

            var pnlMain = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Cream,
            };

            dgvTable = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = Theme.MakeFont(10),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Theme.Border,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 42,
            };
            dgvTable.RowTemplate.Height = 40;

            Id = new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                DataPropertyName = "Id",
                Visible = false,
                ReadOnly = true,
            };
            TableName = new DataGridViewTextBoxColumn
            {
                Name = "TableName",
                HeaderText = "Table Name",
                DataPropertyName = "TableName",
                FillWeight = 62,
                ReadOnly = true,
            };
            Status = new DataGridViewTextBoxColumn
            {
                Name = "Status",
                HeaderText = "Status",
                DataPropertyName = "Status",
                FillWeight = 38,
                ReadOnly = true,
            };
            dgvTable.Columns.AddRange(new DataGridViewColumn[] { Id, TableName, Status });

            dgvTable.ColumnHeadersDefaultCellStyle.BackColor = Theme.HeaderBack;
            dgvTable.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextMuted;
            dgvTable.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.HeaderBack;
            dgvTable.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.TextMuted;
            dgvTable.ColumnHeadersDefaultCellStyle.Font = Theme.MakeFont(9.5f, FontStyle.Bold);
            dgvTable.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 0, 12, 0);
            dgvTable.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            dgvTable.DefaultCellStyle.ForeColor = Theme.TextDark;
            dgvTable.DefaultCellStyle.SelectionBackColor = Theme.SelectedRow;
            dgvTable.DefaultCellStyle.SelectionForeColor = Theme.TextDark;
            dgvTable.DefaultCellStyle.Padding = new Padding(12, 0, 12, 0);

            dgvTable.CellClick += dgvTable_CellClick;
            dgvTable.CellFormatting += dgvTable_CellFormatting;

            var pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                BackColor = Color.White,
            };

            lbTbCount = new Label
            {
                Text = "0 tables",
                Font = Theme.MakeFont(9),
                ForeColor = Theme.TextMuted,
                Location = new Point(14, 12),
                AutoSize = true,
            };
            pnlBottom.Controls.Add(lbTbCount);

            var pnlLeft = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Border,
                Padding = new Padding(1),
            };
            pnlLeft.Controls.Add(dgvTable);
            pnlLeft.Controls.Add(pnlBottom);

            var spacer = new Panel
            {
                Dock = DockStyle.Right,
                Width = 18,
                BackColor = Theme.Cream,
            };

            pnlRight = new Panel
            {
                Dock = DockStyle.Right,
                Width = 310,
                BackColor = Theme.Border,
                Padding = new Padding(1),
            };

            var pnlForm = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
            };

            var lblForm = new Label
            {
                Text = "Table details",
                Font = Theme.MakeFont(12, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Location = new Point(24, 20),
                AutoSize = true,
            };

            lbTbID = new Label
            {
                Text = "Table ID",
                Font = Theme.MakeFont(9),
                ForeColor = Theme.TextMuted,
                Location = new Point(24, 62),
                AutoSize = true,
            };
            tbTbID = new TextBox
            {
                Font = Theme.MakeFont(10.5f),
                Location = new Point(24, 84),
                Width = 260,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                TabStop = false,
                BackColor = Theme.Cream,
                ForeColor = Theme.TextMuted,
            };

            lbTbName = new Label
            {
                Text = "Table Name (optional)",
                Font = Theme.MakeFont(9),
                ForeColor = Theme.TextMuted,
                Location = new Point(24, 126),
                AutoSize = true,
            };
            tbTbName = new TextBox
            {
                Font = Theme.MakeFont(10.5f),
                Location = new Point(24, 148),
                Width = 260,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Auto (e.g. Table 1)",
            };

            lbStatus = new Label
            {
                Text = "Status",
                Font = Theme.MakeFont(9),
                ForeColor = Theme.TextMuted,
                Location = new Point(24, 190),
                AutoSize = true,
            };
            cbbStatus = new ComboBox
            {
                Font = Theme.MakeFont(10.5f),
                Location = new Point(24, 212),
                Width = 260,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Theme.TextDark,
            };

            btnAddTb = new Button { Text = "Add", Location = new Point(24, 268), Size = new Size(125, 38) };
            Theme.Primary(btnAddTb);
            btnAddTb.Click += btnAddTb_Click;

            btnUpdateTb = new Button { Text = "Update", Location = new Point(159, 268), Size = new Size(125, 38) };
            Theme.Outline(btnUpdateTb, Theme.Caramel);
            btnUpdateTb.Click += btnUpdateTb_Click;

            btnClearTb = new Button { Text = "Clear", Location = new Point(24, 314), Size = new Size(125, 38) };
            Theme.Outline(btnClearTb, Theme.TextMuted);
            btnClearTb.Click += btnClearTb_Click;

            btnDeleteTb = new Button { Text = "Delete", Location = new Point(159, 314), Size = new Size(125, 38) };
            Theme.Outline(btnDeleteTb, Theme.Danger);
            btnDeleteTb.Click += btnDeleteTb_Click;

            pnlForm.Controls.AddRange(new Control[]
            {
                lblForm,
                lbTbID, tbTbID,
                lbTbName, tbTbName,
                lbStatus, cbbStatus,
                btnAddTb, btnUpdateTb, btnClearTb, btnDeleteTb,
            });
            pnlRight.Controls.Add(pnlForm);

            pnlMain.Controls.Add(pnlLeft);
            pnlMain.Controls.Add(spacer);
            pnlMain.Controls.Add(pnlRight);

            this.Controls.Add(pnlMain);
            this.Controls.Add(pnlTop);
            this.Controls.Add(lbTitle);

            this.Load += TableForm_Load;
        }
    }
}
