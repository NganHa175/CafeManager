namespace CafeManagement.Forms.Dashboard
{
    partial class MainForm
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
            pnlSidebar = new Panel();
            btnUsers = new Button();
            btnStatistics = new Button();
            btnOrders = new Button();
            btnTables = new Button();
            btnMenu = new Button();
            pnlSidebarSpacer = new Panel();
            pnlSidebarDivider = new Panel();
            lblCurrentUser = new Label();
            lblAppTitle = new Label();
            btnLogout = new Button();
            pnlContent = new Panel();
            pnlSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(44, 30, 24);
            pnlSidebar.Controls.Add(btnUsers);
            pnlSidebar.Controls.Add(btnStatistics);
            pnlSidebar.Controls.Add(btnOrders);
            pnlSidebar.Controls.Add(btnTables);
            pnlSidebar.Controls.Add(btnMenu);
            pnlSidebar.Controls.Add(pnlSidebarSpacer);
            pnlSidebar.Controls.Add(pnlSidebarDivider);
            pnlSidebar.Controls.Add(lblCurrentUser);
            pnlSidebar.Controls.Add(lblAppTitle);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(230, 700);
            pnlSidebar.TabIndex = 0;
            // 
            // lblAppTitle
            // 
            lblAppTitle.Dock = DockStyle.Top;
            lblAppTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
            lblAppTitle.ForeColor = Color.White;
            lblAppTitle.Location = new Point(0, 0);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Padding = new Padding(22, 0, 0, 0);
            lblAppTitle.Size = new Size(230, 84);
            lblAppTitle.TabIndex = 0;
            lblAppTitle.Text = "☕  Cafe Manager";
            lblAppTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCurrentUser
            // 
            lblCurrentUser.Dock = DockStyle.Top;
            lblCurrentUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblCurrentUser.ForeColor = Color.FromArgb(200, 180, 165);
            lblCurrentUser.Location = new Point(0, 84);
            lblCurrentUser.Name = "lblCurrentUser";
            lblCurrentUser.Padding = new Padding(22, 0, 0, 0);
            lblCurrentUser.Size = new Size(230, 56);
            lblCurrentUser.TabIndex = 1;
            lblCurrentUser.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlSidebarDivider
            // 
            pnlSidebarDivider.BackColor = Color.FromArgb(72, 50, 40);
            pnlSidebarDivider.Dock = DockStyle.Top;
            pnlSidebarDivider.Location = new Point(0, 140);
            pnlSidebarDivider.Name = "pnlSidebarDivider";
            pnlSidebarDivider.Size = new Size(230, 1);
            pnlSidebarDivider.TabIndex = 2;
            // 
            // pnlSidebarSpacer
            // 
            pnlSidebarSpacer.BackColor = Color.FromArgb(44, 30, 24);
            pnlSidebarSpacer.Dock = DockStyle.Top;
            pnlSidebarSpacer.Location = new Point(0, 141);
            pnlSidebarSpacer.Name = "pnlSidebarSpacer";
            pnlSidebarSpacer.Size = new Size(230, 12);
            pnlSidebarSpacer.TabIndex = 3;
            // 
            // btnMenu
            // 
            btnMenu.BackColor = Color.FromArgb(44, 30, 24);
            btnMenu.Cursor = Cursors.Hand;
            btnMenu.Dock = DockStyle.Top;
            btnMenu.FlatAppearance.BorderSize = 0;
            btnMenu.FlatAppearance.MouseOverBackColor = Color.FromArgb(72, 50, 40);
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            btnMenu.ForeColor = Color.FromArgb(225, 210, 198);
            btnMenu.Location = new Point(0, 153);
            btnMenu.Name = "btnMenu";
            btnMenu.Padding = new Padding(24, 0, 0, 0);
            btnMenu.Size = new Size(230, 50);
            btnMenu.TabIndex = 4;
            btnMenu.Text = "🍽   Thực đơn";
            btnMenu.TextAlign = ContentAlignment.MiddleLeft;
            btnMenu.UseVisualStyleBackColor = false;
            btnMenu.Click += btnMenu_Click;
            btnMenu.Paint += SidebarButton_Paint;
            // 
            // btnTables
            // 
            btnTables.BackColor = Color.FromArgb(44, 30, 24);
            btnTables.Cursor = Cursors.Hand;
            btnTables.Dock = DockStyle.Top;
            btnTables.FlatAppearance.BorderSize = 0;
            btnTables.FlatAppearance.MouseOverBackColor = Color.FromArgb(72, 50, 40);
            btnTables.FlatStyle = FlatStyle.Flat;
            btnTables.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            btnTables.ForeColor = Color.FromArgb(225, 210, 198);
            btnTables.Location = new Point(0, 203);
            btnTables.Name = "btnTables";
            btnTables.Padding = new Padding(24, 0, 0, 0);
            btnTables.Size = new Size(230, 50);
            btnTables.TabIndex = 5;
            btnTables.Text = "🪑   Bàn";
            btnTables.TextAlign = ContentAlignment.MiddleLeft;
            btnTables.UseVisualStyleBackColor = false;
            btnTables.Click += btnTables_Click;
            btnTables.Paint += SidebarButton_Paint;
            // 
            // btnOrders
            // 
            btnOrders.BackColor = Color.FromArgb(44, 30, 24);
            btnOrders.Cursor = Cursors.Hand;
            btnOrders.Dock = DockStyle.Top;
            btnOrders.FlatAppearance.BorderSize = 0;
            btnOrders.FlatAppearance.MouseOverBackColor = Color.FromArgb(72, 50, 40);
            btnOrders.FlatStyle = FlatStyle.Flat;
            btnOrders.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            btnOrders.ForeColor = Color.FromArgb(225, 210, 198);
            btnOrders.Location = new Point(0, 253);
            btnOrders.Name = "btnOrders";
            btnOrders.Padding = new Padding(24, 0, 0, 0);
            btnOrders.Size = new Size(230, 50);
            btnOrders.TabIndex = 6;
            btnOrders.Text = "📋   Đơn hàng";
            btnOrders.TextAlign = ContentAlignment.MiddleLeft;
            btnOrders.UseVisualStyleBackColor = false;
            btnOrders.Click += btnOrders_Click;
            btnOrders.Paint += SidebarButton_Paint;
            // 
            // btnStatistics
            // 
            btnStatistics.BackColor = Color.FromArgb(44, 30, 24);
            btnStatistics.Cursor = Cursors.Hand;
            btnStatistics.Dock = DockStyle.Top;
            btnStatistics.FlatAppearance.BorderSize = 0;
            btnStatistics.FlatAppearance.MouseOverBackColor = Color.FromArgb(72, 50, 40);
            btnStatistics.FlatStyle = FlatStyle.Flat;
            btnStatistics.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            btnStatistics.ForeColor = Color.FromArgb(225, 210, 198);
            btnStatistics.Location = new Point(0, 303);
            btnStatistics.Name = "btnStatistics";
            btnStatistics.Padding = new Padding(24, 0, 0, 0);
            btnStatistics.Size = new Size(230, 50);
            btnStatistics.TabIndex = 7;
            btnStatistics.Text = "📊   Thống kê";
            btnStatistics.TextAlign = ContentAlignment.MiddleLeft;
            btnStatistics.UseVisualStyleBackColor = false;
            btnStatistics.Click += btnStatistics_Click;
            btnStatistics.Paint += SidebarButton_Paint;
            // 
            // btnUsers
            // 
            btnUsers.BackColor = Color.FromArgb(44, 30, 24);
            btnUsers.Cursor = Cursors.Hand;
            btnUsers.Dock = DockStyle.Top;
            btnUsers.FlatAppearance.BorderSize = 0;
            btnUsers.FlatAppearance.MouseOverBackColor = Color.FromArgb(72, 50, 40);
            btnUsers.FlatStyle = FlatStyle.Flat;
            btnUsers.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            btnUsers.ForeColor = Color.FromArgb(225, 210, 198);
            btnUsers.Location = new Point(0, 353);
            btnUsers.Name = "btnUsers";
            btnUsers.Padding = new Padding(24, 0, 0, 0);
            btnUsers.Size = new Size(230, 50);
            btnUsers.TabIndex = 8;
            btnUsers.Text = "👤   Tài khoản";
            btnUsers.TextAlign = ContentAlignment.MiddleLeft;
            btnUsers.UseVisualStyleBackColor = false;
            btnUsers.Click += btnUsers_Click;
            btnUsers.Paint += SidebarButton_Paint;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(44, 30, 24);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(72, 50, 40);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            btnLogout.ForeColor = Color.FromArgb(220, 180, 160);
            btnLogout.Location = new Point(0, 646);
            btnLogout.Name = "btnLogout";
            btnLogout.Padding = new Padding(22, 0, 0, 0);
            btnLogout.Size = new Size(230, 54);
            btnLogout.TabIndex = 9;
            btnLogout.Text = "←   Đăng xuất";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(250, 246, 240);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(230, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(990, 700);
            pnlContent.TabIndex = 1;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 240);
            ClientSize = new Size(1220, 700);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(1060, 620);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cafe Manager";
            pnlSidebar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Label lblAppTitle;
        private Label lblCurrentUser;
        private Panel pnlSidebarDivider;
        private Panel pnlSidebarSpacer;
        private Button btnMenu;
        private Button btnTables;
        private Button btnOrders;
        private Button btnStatistics;
        private Button btnUsers;
        private Button btnLogout;
        private Panel pnlContent;
    }
}
