
using QLTK.BLL.Services;
using QLTK.DAL.Models;

namespace QLTK.GUI
{
    public partial class Form1 : Form
    {
        private readonly TaiKhoanService? _taiKhoanService;
        private readonly GiaoDichService? _giaoDichService;

        // Constructor dành cho Visual Studio Designer
        public Form1()
        {
            InitializeComponent();
        }

        // Constructor được Dependency Injection sử dụng
        public Form1(
            TaiKhoanService taiKhoanService,
            GiaoDichService giaoDichService)
        {
            InitializeComponent();

            _taiKhoanService = taiKhoanService;
            _giaoDichService = giaoDichService;

            this.Load += Form1_Load;
            btnThem.Click += btnThem_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            dgvGiaoDich.CellClick += dgvGiaoDich_CellClick;

            mnuNhanTien.Click += mnuNhanTien_Click;
            mnuSoDu.Click += mnuSoDu_Click;

            mnuNhanTien.ShortcutKeys = Keys.F1;
            mnuSoDu.ShortcutKeys = Keys.F2;
        }

        // Các sự kiện được Visual Studio Designer đăng ký
        private void menuStrip1_ItemClicked(
            object sender, ToolStripItemClickedEventArgs e)
        {
        }

        private void lblTieuDe_Click(object sender, EventArgs e)
        {
        }

        private void cboTaiKhoan_SelectedIndexChanged(
            object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void txtSoTien_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblNoiDung_Click(object sender, EventArgs e)
        {
        }

        // Khởi tạo form
        private void Form1_Load(object? sender, EventArgs e)
        {
            if (_taiKhoanService == null || _giaoDichService == null)
                return;

            cboLoaiGD.Items.Clear();
            cboLoaiGD.Items.Add("Nhận tiền");
            cboLoaiGD.Items.Add("Rút tiền");
            cboLoaiGD.SelectedIndex = 0;

            LoadTaiKhoan();
            CauHinhDataGridView();
            LoadGiaoDich();
        }

        // Nạp tài khoản
        private void LoadTaiKhoan()
        {
            var taiKhoans = _taiKhoanService!.GetAll();

            var danhSach = taiKhoans.Select(t => new
            {
                STK = t.STK,
                TenHienThi = t.TenNH + " - " + t.STK
            }).ToList();

            cboTaiKhoan.DataSource = null;
            cboTaiKhoan.DataSource = danhSach;
            cboTaiKhoan.DisplayMember = "TenHienThi";
            cboTaiKhoan.ValueMember = "STK";

            if (cboTaiKhoan.Items.Count > 0)
                cboTaiKhoan.SelectedIndex = 0;
        }

        // Cấu hình bảng giao dịch

        private void CauHinhDataGridView()
        {
            dgvGiaoDich.AutoGenerateColumns = false;
            dgvGiaoDich.Columns.Clear();

            // Thiết lập chung
            dgvGiaoDich.AllowUserToAddRows = false;
            dgvGiaoDich.ReadOnly = true;
            dgvGiaoDich.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvGiaoDich.MultiSelect = false;
            dgvGiaoDich.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvGiaoDich.RowHeadersVisible = false;
            dgvGiaoDich.BackgroundColor = Color.White;
            dgvGiaoDich.BorderStyle = BorderStyle.None;
            dgvGiaoDich.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;
            dgvGiaoDich.GridColor = Color.LightGray;

            // Tiêu đề bảng
            dgvGiaoDich.EnableHeadersVisualStyles = false;
            dgvGiaoDich.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 80, 150);
            dgvGiaoDich.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;
            dgvGiaoDich.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);
            dgvGiaoDich.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            dgvGiaoDich.ColumnHeadersHeight = 40;

            // Dòng dữ liệu
            dgvGiaoDich.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);
            dgvGiaoDich.DefaultCellStyle.ForeColor =
                Color.FromArgb(40, 40, 40);
            dgvGiaoDich.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(210, 230, 255);
            dgvGiaoDich.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            dgvGiaoDich.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 248, 252);

            dgvGiaoDich.RowTemplate.Height = 35;

            // Cột mã giao dịch
            dgvGiaoDich.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colId",
                HeaderText = "Mã GD",
                DataPropertyName = "Id",
                FillWeight = 15
            });

            // Cột loại giao dịch
            dgvGiaoDich.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colLoaiGD",
                HeaderText = "Loại giao dịch",
                DataPropertyName = "LoaiGD",
                FillWeight = 25
            });

            // Cột số tiền
            dgvGiaoDich.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colSoTien",
                HeaderText = "Số tiền (VNĐ)",
                DataPropertyName = "SoTien",
                FillWeight = 25,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            // Cột nội dung
            dgvGiaoDich.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colNoiDung",
                HeaderText = "Nội dung",
                DataPropertyName = "NoiDung",
                FillWeight = 35
            });

            // Cột tài khoản ẩn để xử lý khi chọn dòng
            dgvGiaoDich.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colSTK",
                DataPropertyName = "STK",
                Visible = false
            });
        }


        // Tải toàn bộ giao dịch
        private void LoadGiaoDich()
        {
            var giaoDiches = _giaoDichService!.GetAll();
            HienThiGiaoDich(giaoDiches);
        }

        // Hiển thị dữ liệu lên bảng
        private void HienThiGiaoDich(List<GiaoDich> giaoDiches)
        {
            var danhSach = giaoDiches.Select(g => new
            {
                g.Id,
                LoaiGD = g.SoTien > 0 ? "Nhận tiền" : "Rút tiền",
                SoTien = Math.Abs((long)g.SoTien),
                NoiDung = g.NoiDung,
                g.STK
            }).ToList();

            dgvGiaoDich.DataSource = null;
            dgvGiaoDich.DataSource = danhSach;
        }

        // Thêm giao dịch
        private void btnThem_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cboTaiKhoan.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn tài khoản.");
                    return;
                }

                if (cboLoaiGD.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn loại giao dịch.");
                    return;
                }

                if (!int.TryParse(txtSoTien.Text.Trim(), out int soTien))
                {
                    MessageBox.Show("Số tiền phải là số nguyên hợp lệ.");
                    txtSoTien.Focus();
                    return;
                }

                string stk = cboTaiKhoan.SelectedValue.ToString()!;
                bool laRutTien =
                    cboLoaiGD.SelectedItem.ToString() == "Rút tiền";

                _giaoDichService!.AddGiaoDich(
                    stk,
                    soTien,
                    txtNoiDung.Text,
                    laRutTien
                );

                MessageBox.Show(
                    "Thêm giao dịch thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadGiaoDich();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        // Làm mới
        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            LamMoiForm();
            LoadGiaoDich();
        }

        private void LamMoiForm()
        {
            txtSoTien.Clear();
            txtNoiDung.Clear();

            if (cboTaiKhoan.Items.Count > 0)
                cboTaiKhoan.SelectedIndex = 0;

            if (cboLoaiGD.Items.Count > 0)
                cboLoaiGD.SelectedIndex = 0;

            dgvGiaoDich.ClearSelection();
            txtSoTien.Focus();
        }

        // Chọn dòng giao dịch
        private void dgvGiaoDich_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvGiaoDich.Rows[e.RowIndex];

            string stk = row.Cells["colSTK"].Value?.ToString() ?? "";

            if (!string.IsNullOrEmpty(stk))
                cboTaiKhoan.SelectedValue = stk;

            string loaiGD =
                row.Cells["colLoaiGD"].Value?.ToString() ?? "";

            cboLoaiGD.SelectedItem = loaiGD;

            txtSoTien.Text =
                row.Cells["colSoTien"].Value?.ToString() ?? "";

            txtNoiDung.Text =
                row.Cells["colNoiDung"].Value?.ToString() ?? "";
        }

        // F1: Chỉ hiển thị giao dịch nhận tiền
        private void mnuNhanTien_Click(object? sender, EventArgs e)
        {
            var giaoDiches = _giaoDichService!.GetGiaoDichNhanTien();
            HienThiGiaoDich(giaoDiches);
        }

        // F2: Hiển thị số dư tài khoản
        private void mnuSoDu_Click(object? sender, EventArgs e)
        {
            var danhSach = _taiKhoanService!.GetAllSoDu();

            string noiDung = "SỐ DƯ CÁC TÀI KHOẢN\n\n";

            foreach (var tk in danhSach)
            {
                noiDung +=
                    "Số tài khoản: " + tk.STK + "\n" +
                    "Ngân hàng: " + tk.TenNH + "\n" +
                    "Số dư: " + tk.SoDu.ToString("N0") + "\n\n";
            }

            MessageBox.Show(
                noiDung,
                "Thông tin số dư",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
