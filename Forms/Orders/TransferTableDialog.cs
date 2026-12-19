using CafeManagement.Helpers;
using CafeManagement.Models;

namespace CafeManagement.Forms.Orders
{
    public class TransferTableDialog : Form
    {
        private sealed class TableChoice
        {
            public CafeTable Table { get; }
            public bool IsOccupied { get; }

            public TableChoice(CafeTable table)
            {
                Table = table;
                IsOccupied = string.Equals(table.Status, "Occupied", StringComparison.OrdinalIgnoreCase);
            }

            public override string ToString()
                => $"{Table.TableName} ({(IsOccupied ? "Đang dùng — Gộp đơn" : "Trống — Chuyển bàn")})";
        }

        private readonly ComboBox _cbbTarget;
        private readonly Label _lblHint;
        private readonly Button _btnConfirm;

        public CafeTable? SelectedTargetTable => (_cbbTarget.SelectedItem as TableChoice)?.Table;

        public TransferTableDialog(CafeTable sourceTable, List<CafeTable> otherTables)
        {
            this.Text = "Chuyển / Gộp bàn";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new Size(440, 260);
            this.BackColor = Theme.Cream;
            this.Padding = new Padding(22, 18, 22, 18);

            var lblHeader = new Label
            {
                Text = $"Chuyển / Gộp đơn — {sourceTable.TableName}",
                Font = Theme.MakeFont(13.5f, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Dock = DockStyle.Top,
                Height = 36,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            var lblPrompt = new Label
            {
                Text = "Chọn bàn đích:",
                Font = Theme.MakeFont(9.5f),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Top,
                Height = 28,
                TextAlign = ContentAlignment.BottomLeft,
            };

            var pnlComboWrap = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                Padding = new Padding(0, 6, 0, 0),
            };

            _cbbTarget = new ComboBox
            {
                Dock = DockStyle.Top,
                Font = Theme.MakeFont(10.5f),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Theme.TextDark,
            };
            foreach (var table in otherTables)
                _cbbTarget.Items.Add(new TableChoice(table));
            _cbbTarget.SelectedIndexChanged += (_, _) => UpdateModeHint();
            pnlComboWrap.Controls.Add(_cbbTarget);

            _lblHint = new Label
            {
                Text = "",
                Font = Theme.MakeFont(9),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            var pnlButtons = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 44,
            };

            var btnCancel = new Button
            {
                Text = "Hủy",
                Dock = DockStyle.Left,
                Width = 115,
                DialogResult = DialogResult.Cancel,
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = Padding.Empty,
            };
            Theme.Outline(btnCancel, Theme.TextMuted);

            _btnConfirm = new Button
            {
                Text = "Chuyển bàn",
                Dock = DockStyle.Right,
                Width = 180,
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = Padding.Empty,
            };
            Theme.Primary(_btnConfirm);
            _btnConfirm.Click += (_, _) =>
            {
                if (SelectedTargetTable == null) return;
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Controls.Add(_btnConfirm);

            this.Controls.Add(_lblHint);
            this.Controls.Add(pnlComboWrap);
            this.Controls.Add(lblPrompt);
            this.Controls.Add(lblHeader);
            this.Controls.Add(pnlButtons);

            this.AcceptButton = _btnConfirm;
            this.CancelButton = btnCancel;

            if (_cbbTarget.Items.Count > 0)
                _cbbTarget.SelectedIndex = 0;
            UpdateModeHint();
        }

        private void UpdateModeHint()
        {
            if (_cbbTarget.SelectedItem is not TableChoice choice)
            {
                _lblHint.Text = "Không có bàn khác khả dụng.";
                _lblHint.ForeColor = Theme.Danger;
                _btnConfirm.Enabled = false;
                return;
            }

            _btnConfirm.Enabled = true;
            if (choice.IsOccupied)
            {
                _lblHint.Text = $"Toàn bộ món sẽ được gộp vào đơn đang mở của {choice.Table.TableName}.";
                _lblHint.ForeColor = Theme.Warning;
                _btnConfirm.Text = "Gộp đơn";
            }
            else
            {
                _lblHint.Text = $"Đơn hiện tại sẽ chuyển sang {choice.Table.TableName} và trả bàn cũ về trống.";
                _lblHint.ForeColor = Theme.Success;
                _btnConfirm.Text = "Chuyển bàn";
            }
        }
    }
}
