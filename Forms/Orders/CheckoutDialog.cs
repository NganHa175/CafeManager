using CafeManagement.Helpers;
using CafeManagement.Models;

namespace CafeManagement.Forms.Orders
{
    public class CheckoutDialog : Form
    {
        private readonly long _subtotal;
        private readonly NumericUpDown _nudDiscount;
        private readonly Label _lblDiscountValue;
        private readonly Label _lblFinalTotalValue;
        private readonly ComboBox _cbbPaymentMethod;
        private readonly TextBox _txtCashGiven;
        private readonly FlowLayoutPanel _flpQuickCash;
        private readonly Label _lblChangeValue;
        private readonly CheckBox _chkPrintReceipt;
        private readonly Button _btnConfirm;

        public int DiscountPercent => (int)_nudDiscount.Value;
        public long DiscountAmount => (long)Math.Round(_subtotal * (DiscountPercent / 100.0), MidpointRounding.AwayFromZero);
        public long FinalTotal => Math.Max(0, _subtotal - DiscountAmount);
        public long CashGiven { get; private set; }
        public string PaymentMethod => _cbbPaymentMethod.SelectedIndex == 1 ? "Transfer" : "Cash";
        public bool PrintReceipt => _chkPrintReceipt.Checked;

        public CheckoutDialog(string tableName, int orderId, List<OrderItem> items, long totalAmount, bool isAdmin = false)
        {
            _subtotal = totalAmount;
            CashGiven = totalAmount;
            int maxDiscountPercent = isAdmin ? 100 : 20;

            this.Text = "Xác nhận thanh toán";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new Size(520, 700);
            this.BackColor = Theme.Cream;
            this.Padding = new Padding(22, 18, 22, 18);

            var lblHeader = new Label
            {
                Text = $"Thanh toán — {tableName}",
                Font = Theme.MakeFont(15, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Dock = DockStyle.Top,
                Height = 38,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            var lblSub = new Label
            {
                Text = $"Đơn #{orderId}  •  {items.Sum(i => i.Quantity)} món  •  {DateTime.Now:dd/MM/yyyy HH:mm}",
                Font = Theme.MakeFont(9),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Top,
                Height = 26,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            var dgvSummary = new DataGridView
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
                ColumnHeadersHeight = 36,
            };
            dgvSummary.RowTemplate.Height = 34;

            dgvSummary.Columns.Add("Name", "Món");
            dgvSummary.Columns.Add("Qty", "SL");
            dgvSummary.Columns.Add("Sub", "Thành tiền");
            dgvSummary.Columns["Name"].FillWeight = 54;
            dgvSummary.Columns["Qty"].FillWeight = 14;
            dgvSummary.Columns["Sub"].FillWeight = 32;

            dgvSummary.Columns["Qty"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSummary.Columns["Qty"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSummary.Columns["Sub"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvSummary.Columns["Sub"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            dgvSummary.ColumnHeadersDefaultCellStyle.BackColor = Theme.HeaderBack;
            dgvSummary.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextMuted;
            dgvSummary.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.HeaderBack;
            dgvSummary.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.TextMuted;
            dgvSummary.ColumnHeadersDefaultCellStyle.Font = Theme.MakeFont(9, FontStyle.Bold);
            dgvSummary.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            dgvSummary.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            dgvSummary.DefaultCellStyle.ForeColor = Theme.TextDark;
            dgvSummary.DefaultCellStyle.SelectionBackColor = Color.White;
            dgvSummary.DefaultCellStyle.SelectionForeColor = Theme.TextDark;
            dgvSummary.DefaultCellStyle.Padding = new Padding(10, 0, 10, 0);

            foreach (var item in items)
            {
                string displayName = string.IsNullOrWhiteSpace(item.Note)
                    ? item.MenuItemName
                    : $"{item.MenuItemName} ({item.Note})";
                dgvSummary.Rows.Add(
                    displayName,
                    item.Quantity,
                    $"{item.Subtotal:N0} ₫"
                );
            }

            var pnlGridCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Border,
                Padding = new Padding(1),
            };
            pnlGridCard.Controls.Add(dgvSummary);

            var pnlCalc = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 376,
                BackColor = Theme.Cream,
                Padding = new Padding(0, 10, 0, 0),
            };

            // Tạm tính
            var pnlSubtotalRow = new Panel { Dock = DockStyle.Top, Height = 30 };
            pnlSubtotalRow.Controls.Add(new Label
            {
                Text = "Tạm tính:",
                Font = Theme.MakeFont(9.5f),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
            });
            pnlSubtotalRow.Controls.Add(new Label
            {
                Text = $"{_subtotal:N0} ₫",
                Font = Theme.MakeFont(10f, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Dock = DockStyle.Right,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleRight,
            });

            // Giảm giá (%)
            var pnlDiscountRow = new Panel { Dock = DockStyle.Top, Height = 38, Padding = new Padding(0, 4, 0, 0) };
            pnlDiscountRow.Controls.Add(new Label
            {
                Text = isAdmin ? "Giảm giá (%):" : "Giảm giá (tối đa 20%):",
                Font = Theme.MakeFont(9.5f),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
            });

            var pnlDiscountRight = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
            };
            _nudDiscount = new NumericUpDown
            {
                Minimum = 0,
                Maximum = maxDiscountPercent,
                Value = 0,
                Width = 66,
                Font = Theme.MakeFont(10f),
                TextAlign = HorizontalAlignment.Center,
                Margin = new Padding(0, 2, 10, 0),
            };
            _lblDiscountValue = new Label
            {
                Text = "-0 ₫",
                Font = Theme.MakeFont(9.5f, FontStyle.Bold),
                ForeColor = Theme.Danger,
                AutoSize = true,
                Margin = new Padding(0, 6, 0, 0),
            };
            _nudDiscount.ValueChanged += (_, _) => OnDiscountChanged();
            pnlDiscountRight.Controls.Add(_nudDiscount);
            pnlDiscountRight.Controls.Add(_lblDiscountValue);
            pnlDiscountRow.Controls.Add(pnlDiscountRight);

            // Tổng thanh toán (sau giảm giá)
            var pnlTotalRow = new Panel { Dock = DockStyle.Top, Height = 36, Padding = new Padding(0, 2, 0, 0) };
            pnlTotalRow.Controls.Add(new Label
            {
                Text = "Tổng thanh toán:",
                Font = Theme.MakeFont(11, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
            });
            _lblFinalTotalValue = new Label
            {
                Text = $"{_subtotal:N0} ₫",
                Font = Theme.MakeFont(13, FontStyle.Bold),
                ForeColor = Theme.CaramelDark,
                Dock = DockStyle.Right,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleRight,
            };
            pnlTotalRow.Controls.Add(_lblFinalTotalValue);

            var pnlMethodRow = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(0, 6, 0, 0) };
            pnlMethodRow.Controls.Add(new Label
            {
                Text = "Phương thức:",
                Font = Theme.MakeFont(9.5f),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
            });
            _cbbPaymentMethod = new ComboBox
            {
                Font = Theme.MakeFont(10f),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Theme.TextDark,
                Dock = DockStyle.Right,
                Width = 185,
            };
            _cbbPaymentMethod.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản" });
            _cbbPaymentMethod.SelectedIndex = 0;
            _cbbPaymentMethod.SelectedIndexChanged += (_, _) => UpdatePaymentMethodUI();
            pnlMethodRow.Controls.Add(_cbbPaymentMethod);

            var pnlCashRow = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(0, 6, 0, 0) };
            pnlCashRow.Controls.Add(new Label
            {
                Text = "Tiền khách đưa (₫):",
                Font = Theme.MakeFont(9.5f),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
            });
            _txtCashGiven = new TextBox
            {
                Font = Theme.MakeFont(10.5f),
                BorderStyle = BorderStyle.FixedSingle,
                Dock = DockStyle.Right,
                Width = 185,
                TextAlign = HorizontalAlignment.Right,
                Text = _subtotal.ToString(),
            };
            _txtCashGiven.TextChanged += (_, _) => UpdateChange();
            pnlCashRow.Controls.Add(_txtCashGiven);

            _flpQuickCash = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 42,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 6, 0, 0),
            };

            void AddQuickBtn(string label, Func<long> getAmount)
            {
                var b = new Button
                {
                    Text = label,
                    Size = new Size(82, 32),
                    Margin = new Padding(6, 0, 0, 0),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Padding = Padding.Empty,
                };
                Theme.Outline(b, Theme.TextMuted);
                b.Font = Theme.MakeFont(8.5f, FontStyle.Bold);
                b.Click += (_, _) => _txtCashGiven.Text = getAmount().ToString();
                _flpQuickCash.Controls.Add(b);
            }

            AddQuickBtn("500k", () => 500_000);
            AddQuickBtn("200k", () => 200_000);
            AddQuickBtn("100k", () => 100_000);
            AddQuickBtn("50k", () => 50_000);
            AddQuickBtn("Vừa đủ", () => FinalTotal);

            var pnlChangeRow = new Panel { Dock = DockStyle.Top, Height = 36, Padding = new Padding(0, 4, 0, 0) };
            pnlChangeRow.Controls.Add(new Label
            {
                Text = "Tiền thối lại:",
                Font = Theme.MakeFont(10),
                ForeColor = Theme.TextMuted,
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
            });
            _lblChangeValue = new Label
            {
                Text = "0 ₫",
                Font = Theme.MakeFont(11, FontStyle.Bold),
                ForeColor = Theme.Success,
                Dock = DockStyle.Right,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleRight,
            };
            pnlChangeRow.Controls.Add(_lblChangeValue);

            var pnlPrintRow = new Panel { Dock = DockStyle.Top, Height = 32, Padding = new Padding(0, 4, 0, 0) };
            _chkPrintReceipt = new CheckBox
            {
                Text = "Xem / In hóa đơn sau khi thanh toán",
                Font = Theme.MakeFont(9.5f),
                ForeColor = Theme.TextDark,
                Dock = DockStyle.Left,
                AutoSize = true,
                Checked = true,
            };
            pnlPrintRow.Controls.Add(_chkPrintReceipt);

            var pnlButtons = new Panel { Dock = DockStyle.Bottom, Height = 44 };
            var btnCancel = new Button
            {
                Text = "Hủy",
                Dock = DockStyle.Left,
                Width = 120,
                DialogResult = DialogResult.Cancel,
            };
            Theme.Outline(btnCancel, Theme.TextMuted);

            _btnConfirm = new Button
            {
                Text = "Xác nhận thanh toán",
                Dock = DockStyle.Right,
                Width = 220,
            };
            Theme.Primary(_btnConfirm);
            _btnConfirm.Click += BtnConfirm_Click;

            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Controls.Add(_btnConfirm);

            pnlCalc.Controls.Add(pnlButtons);
            pnlCalc.Controls.Add(pnlPrintRow);
            pnlCalc.Controls.Add(pnlChangeRow);
            pnlCalc.Controls.Add(_flpQuickCash);
            pnlCalc.Controls.Add(pnlCashRow);
            pnlCalc.Controls.Add(pnlMethodRow);
            pnlCalc.Controls.Add(pnlTotalRow);
            pnlCalc.Controls.Add(pnlDiscountRow);
            pnlCalc.Controls.Add(pnlSubtotalRow);

            var pnlTopSpacer = new Panel { Dock = DockStyle.Top, Height = 8 };

            this.Controls.Add(pnlGridCard);
            this.Controls.Add(pnlTopSpacer);
            this.Controls.Add(lblSub);
            this.Controls.Add(lblHeader);
            this.Controls.Add(pnlCalc);

            this.AcceptButton = _btnConfirm;
            this.CancelButton = btnCancel;
            this.Load += (_, _) =>
            {
                dgvSummary.ClearSelection();
                _txtCashGiven.SelectAll();
                _txtCashGiven.Focus();
            };

            UpdateChange();
        }

        private void OnDiscountChanged()
        {
            _lblDiscountValue.Text = $"-{DiscountAmount:N0} ₫";
            _lblFinalTotalValue.Text = $"{FinalTotal:N0} ₫";
            _txtCashGiven.Text = FinalTotal.ToString();
            UpdateChange();
        }

        private void UpdatePaymentMethodUI()
        {
            bool isTransfer = PaymentMethod == "Transfer";
            _txtCashGiven.Enabled = !isTransfer;
            _flpQuickCash.Enabled = !isTransfer;
            if (isTransfer)
            {
                _txtCashGiven.Text = FinalTotal.ToString();
                _lblChangeValue.Text = "0 ₫ (Chuyển khoản)";
                _lblChangeValue.ForeColor = Theme.Success;
            }
            else
            {
                UpdateChange();
            }
        }

        private bool TryParseCash(out long cash)
        {
            if (PaymentMethod == "Transfer")
            {
                cash = FinalTotal;
                return true;
            }
            string raw = _txtCashGiven.Text.Replace(",", "").Replace(".", "").Replace(" ", "").Trim();
            if (string.IsNullOrEmpty(raw))
            {
                cash = FinalTotal;
                return true;
            }
            return long.TryParse(raw, out cash) && cash >= 0;
        }

        private void UpdateChange()
        {
            if (PaymentMethod == "Transfer")
            {
                _lblChangeValue.Text = "0 ₫ (Chuyển khoản)";
                _lblChangeValue.ForeColor = Theme.Success;
                return;
            }
            if (!TryParseCash(out long cash))
            {
                _lblChangeValue.Text = "Số tiền không hợp lệ";
                _lblChangeValue.ForeColor = Theme.Danger;
                return;
            }

            long diff = cash - FinalTotal;
            if (diff >= 0)
            {
                _lblChangeValue.Text = $"{diff:N0} ₫";
                _lblChangeValue.ForeColor = Theme.Success;
            }
            else
            {
                _lblChangeValue.Text = $"Thiếu {Math.Abs(diff):N0} ₫";
                _lblChangeValue.ForeColor = Theme.Danger;
            }
        }

        private void BtnConfirm_Click(object? sender, EventArgs e)
        {
            if (!TryParseCash(out long cash))
            {
                ToastForm.Warning("Vui lòng nhập số tiền khách đưa hợp lệ.");
                _txtCashGiven.Focus();
                return;
            }

            if (cash < FinalTotal)
            {
                ToastForm.Warning("Tiền khách đưa chưa đủ để thanh toán.");
                _txtCashGiven.Focus();
                return;
            }

            CashGiven = cash;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
