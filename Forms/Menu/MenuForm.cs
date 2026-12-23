using CafeManagement.Helpers;
using CafeManagement.Models;
using CafeManagement.Repositories;

namespace CafeManagement.Forms.Menu
{
    public partial class MenuForm : Form
    {
        private static readonly string[] DefaultCategories =
        {
            "Cà phê",
            "Trà",
            "Đá xay",
            "Sinh tố",
            "Nước ép",
            "Bánh",
            "Khác",
        };

        private readonly MenuRepository _repo = new MenuRepository();
        private readonly List<Image> _rowThumbnails = new();
        private readonly bool _isAdmin;
        private Bitmap? _placeholderThumb;
        private int _selectedId = -1;
        private string _currentImagePath = "";

        public MenuForm(bool isAdmin = false)
        {
            InitializeComponent();
            _isAdmin = isAdmin;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            colPrice.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            colImage.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            _placeholderThumb = ImageHelper.CreatePlaceholderImage(44, 44);
            ShowPreviewImage("");
            LoadCategories();
            LoadData();
            ApplyPermissions();
        }

        private void ApplyPermissions()
        {
            if (_isAdmin) return;

            btnAdd.Enabled = false;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnChooseImage.Enabled = false;
            btnRemoveImage.Enabled = false;
            txtName.Enabled = false;
            txtPrice.Enabled = false;
            cbbCategory.Enabled = false;
            chkAvailable.Enabled = false;
            btnClear.Enabled = true;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            dgvMenu.Rows.Clear();
            ClearRowThumbnails();
            ImageHelper.SetPictureBoxImage(picItemImage, null);
            _placeholderThumb?.Dispose();
            _placeholderThumb = null;
            base.OnFormClosed(e);
        }

        private void ClearRowThumbnails()
        {
            foreach (var img in _rowThumbnails)
                img.Dispose();
            _rowThumbnails.Clear();
        }

        private void LoadCategories(string? preserveText = null)
        {
            string current = preserveText ?? cbbCategory.Text;
            var merged = new List<string>(DefaultCategories);
            foreach (var cat in _repo.GetCategories())
            {
                if (!merged.Any(c => string.Equals(c, cat, StringComparison.OrdinalIgnoreCase)))
                    merged.Add(cat);
            }

            cbbCategory.Items.Clear();
            foreach (var cat in merged)
                cbbCategory.Items.Add(cat);

            if (!string.IsNullOrWhiteSpace(current))
                cbbCategory.Text = current;
            else if (cbbCategory.Items.Count > 0)
                cbbCategory.SelectedIndex = 0;
        }

        private void ShowPreviewImage(string imagePath)
        {
            Image? loaded = ImageHelper.LoadImageSafe(imagePath);
            ImageHelper.SetPictureBoxImage(
                picItemImage,
                loaded ?? ImageHelper.CreatePlaceholderImage(116, 88));
        }

        private void LoadData(string keyword = "")
        {
            var list = string.IsNullOrEmpty(keyword)
                ? _repo.GetAll()
                : _repo.Search(keyword);

            dgvMenu.Rows.Clear();
            ClearRowThumbnails();

            foreach (var item in list)
            {
                Image? thumb = ImageHelper.LoadImageSafe(item.ImagePath);
                if (thumb != null)
                    _rowThumbnails.Add(thumb);

                int idx = dgvMenu.Rows.Add(
                    item.Id,
                    thumb ?? _placeholderThumb,
                    item.Name,
                    item.Price.ToString("N0") + " ₫",
                    item.Category,
                    item.IsAvailable ? "Đang bán" : "Hết hàng"
                );
                var row = dgvMenu.Rows[idx];
                row.Tag = item;
                if (!item.IsAvailable)
                    row.DefaultCellStyle.ForeColor = Theme.TextMuted;
            }
            dgvMenu.ClearSelection();
            lblCount.Text = $"{list.Count} món";
        }

        private void dgvMenu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvMenu.Rows[e.RowIndex].Tag is not MenuItem item) return;

            _selectedId = item.Id;
            _currentImagePath = item.ImagePath;
            txtName.Text = item.Name;
            txtPrice.Text = item.Price.ToString();
            cbbCategory.Text = item.Category;
            chkAvailable.Checked = item.IsAvailable;
            ShowPreviewImage(_currentImagePath);
        }

        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            if (!_isAdmin) return;

            using var ofd = new OpenFileDialog
            {
                Title = "Chọn ảnh minh họa món ăn",
                Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.bmp;*.webp)|*.jpg;*.jpeg;*.png;*.bmp;*.webp",
                Multiselect = false,
            };

            if (ofd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                _currentImagePath = ImageHelper.SaveMenuImage(ofd.FileName);
                ShowPreviewImage(_currentImagePath);
            }
            catch (Exception ex)
            {
                ToastForm.Error("Không thể lưu ảnh: " + ex.Message);
            }
        }

        private void btnRemoveImage_Click(object sender, EventArgs e)
        {
            if (!_isAdmin) return;

            _currentImagePath = "";
            ShowPreviewImage("");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!_isAdmin) return;
            if (!ValidateInput()) return;
            if (_repo.ExistsByName(txtName.Text.Trim()))
            {
                ToastForm.Warning("Tên món này đã tồn tại trong thực đơn.");
                return;
            }

            _repo.Add(new MenuItem
            {
                Name = txtName.Text.Trim(),
                Price = long.Parse(txtPrice.Text.Trim()),
                Category = cbbCategory.Text.Trim(),
                IsAvailable = chkAvailable.Checked,
                ImagePath = _currentImagePath,
            });
            ToastForm.Success("Thêm món thành công!");
            LoadCategories();
            LoadData(txtSearch.Text.Trim());
            ClearForm();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!_isAdmin) return;
            if (_selectedId == -1)
            {
                ToastForm.Warning("Vui lòng chọn một món để cập nhật.");
                return;
            }
            if (!ValidateInput()) return;
            if (_repo.ExistsByName(txtName.Text.Trim(), _selectedId))
            {
                ToastForm.Warning("Tên món này đã tồn tại trong thực đơn.");
                return;
            }

            string oldSavedImagePath = _repo.GetAll().FirstOrDefault(m => m.Id == _selectedId)?.ImagePath ?? "";
            string newImagePath = _currentImagePath;

            _repo.Update(new MenuItem
            {
                Id = _selectedId,
                Name = txtName.Text.Trim(),
                Price = long.Parse(txtPrice.Text.Trim()),
                Category = cbbCategory.Text.Trim(),
                IsAvailable = chkAvailable.Checked,
                ImagePath = newImagePath,
            });

            if (!string.IsNullOrWhiteSpace(oldSavedImagePath)
                && !string.Equals(oldSavedImagePath, newImagePath, StringComparison.OrdinalIgnoreCase)
                && !_repo.GetAll().Any(m => string.Equals(m.ImagePath, oldSavedImagePath, StringComparison.OrdinalIgnoreCase)))
            {
                ImageHelper.DeleteMenuImageSafe(oldSavedImagePath);
            }

            ToastForm.Success("Cập nhật món thành công!");
            LoadCategories();
            LoadData(txtSearch.Text.Trim());
            ClearForm();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!_isAdmin) return;
            if (_selectedId == -1)
            {
                ToastForm.Warning("Vui lòng chọn một món để xóa.");
                return;
            }
            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa món \"{txtName.Text.Trim()}\"?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );
            if (confirm == DialogResult.Yes)
            {
                string oldSavedImagePath = _repo.GetAll().FirstOrDefault(m => m.Id == _selectedId)?.ImagePath ?? "";

                _repo.Delete(_selectedId);

                if (!string.IsNullOrWhiteSpace(oldSavedImagePath)
                    && !_repo.GetAll().Any(m => string.Equals(m.ImagePath, oldSavedImagePath, StringComparison.OrdinalIgnoreCase)))
                {
                    ImageHelper.DeleteMenuImageSafe(oldSavedImagePath);
                }

                ToastForm.Success("Xóa món thành công!");
                LoadCategories();
                LoadData(txtSearch.Text.Trim());
                ClearForm();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            dgvMenu.ClearSelection();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ClearForm();
            LoadData(txtSearch.Text.Trim());
        }

        private void ClearForm()
        {
            _selectedId = -1;
            _currentImagePath = "";
            txtName.Text = "";
            txtPrice.Text = "";
            if (cbbCategory.Items.Count > 0)
                cbbCategory.SelectedIndex = 0;
            else
                cbbCategory.Text = "";
            chkAvailable.Checked = true;
            ShowPreviewImage("");
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrEmpty(txtName.Text.Trim()))
            {
                ToastForm.Warning("Vui lòng nhập tên món.");
                return false;
            }
            if (!long.TryParse(txtPrice.Text.Trim(), out var price) || price <= 0 || price > 100_000_000)
            {
                ToastForm.Warning("Giá món phải nằm trong khoảng từ 1 đến 100.000.000 ₫.");
                return false;
            }
            if (string.IsNullOrEmpty(cbbCategory.Text.Trim()))
            {
                ToastForm.Warning("Vui lòng chọn hoặc nhập danh mục.");
                return false;
            }
            return true;
        }
    }
}
