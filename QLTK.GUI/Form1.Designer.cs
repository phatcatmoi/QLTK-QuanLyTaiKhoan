namespace QLTK.GUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            lblTaiKhoan = new Label();
            cboTaiKhoan = new ComboBox();
            lblLoaiGD = new Label();
            cboLoaiGD = new ComboBox();
            lblSoTien = new Label();
            txtSoTien = new TextBox();
            lblNoiDung = new Label();
            txtNoiDung = new TextBox();
            btnThem = new Button();
            btnLamMoi = new Button();
            dgvGiaoDich = new DataGridView();
            menuStrip1 = new MenuStrip();
            mnuNhanTien = new ToolStripMenuItem();
            mnuSoDu = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(361, 19);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(228, 20);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ GIAO DỊCH TÀI KHOẢN";
            lblTieuDe.Click += lblTieuDe_Click;
            // 
            // lblTaiKhoan
            // 
            lblTaiKhoan.AutoSize = true;
            lblTaiKhoan.Location = new Point(152, 68);
            lblTaiKhoan.Name = "lblTaiKhoan";
            lblTaiKhoan.Size = new Size(71, 20);
            lblTaiKhoan.TabIndex = 1;
            lblTaiKhoan.Text = "Tài khoản";
            // 
            // cboTaiKhoan
            // 
            cboTaiKhoan.FormattingEnabled = true;
            cboTaiKhoan.Location = new Point(152, 109);
            cboTaiKhoan.Name = "cboTaiKhoan";
            cboTaiKhoan.Size = new Size(282, 28);
            cboTaiKhoan.TabIndex = 2;
            cboTaiKhoan.SelectedIndexChanged += cboTaiKhoan_SelectedIndexChanged;
            // 
            // lblLoaiGD
            // 
            lblLoaiGD.AutoSize = true;
            lblLoaiGD.Location = new Point(574, 68);
            lblLoaiGD.Name = "lblLoaiGD";
            lblLoaiGD.Size = new Size(103, 20);
            lblLoaiGD.TabIndex = 3;
            lblLoaiGD.Text = "Loại giao dịch";
            // 
            // cboLoaiGD
            // 
            cboLoaiGD.FormattingEnabled = true;
            cboLoaiGD.Location = new Point(574, 109);
            cboLoaiGD.Name = "cboLoaiGD";
            cboLoaiGD.Size = new Size(314, 28);
            cboLoaiGD.TabIndex = 4;
            // 
            // lblSoTien
            // 
            lblSoTien.AutoSize = true;
            lblSoTien.Location = new Point(152, 161);
            lblSoTien.Name = "lblSoTien";
            lblSoTien.Size = new Size(55, 20);
            lblSoTien.TabIndex = 5;
            lblSoTien.Text = "Số tiền";
            lblSoTien.Click += label1_Click;
            // 
            // txtSoTien
            // 
            txtSoTien.Location = new Point(152, 195);
            txtSoTien.Name = "txtSoTien";
            txtSoTien.Size = new Size(282, 27);
            txtSoTien.TabIndex = 6;
            txtSoTien.TextChanged += txtSoTien_TextChanged;
            // 
            // lblNoiDung
            // 
            lblNoiDung.AutoSize = true;
            lblNoiDung.Location = new Point(574, 161);
            lblNoiDung.Name = "lblNoiDung";
            lblNoiDung.Size = new Size(71, 20);
            lblNoiDung.TabIndex = 7;
            lblNoiDung.Text = "Nội dung";
            lblNoiDung.Click += lblNoiDung_Click;
            // 
            // txtNoiDung
            // 
            txtNoiDung.Location = new Point(574, 195);
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.Size = new Size(314, 27);
            txtNoiDung.TabIndex = 8;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(712, 263);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(148, 29);
            btnThem.TabIndex = 9;
            btnThem.Text = "Thêm giao dịch";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(877, 263);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 29);
            btnLamMoi.TabIndex = 10;
            btnLamMoi.Text = "\tLàm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            // 
            // dgvGiaoDich
            // 
            dgvGiaoDich.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGiaoDich.Location = new Point(81, 341);
            dgvGiaoDich.Name = "dgvGiaoDich";
            dgvGiaoDich.RowHeadersWidth = 51;
            dgvGiaoDich.Size = new Size(901, 239);
            dgvGiaoDich.TabIndex = 11;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuNhanTien });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1082, 28);
            menuStrip1.TabIndex = 12;
            menuStrip1.Text = "menuStrip1";
            menuStrip1.ItemClicked += menuStrip1_ItemClicked;
            // 
            // mnuNhanTien
            // 
            mnuNhanTien.DropDownItems.AddRange(new ToolStripItem[] { mnuSoDu });
            mnuNhanTien.Name = "mnuNhanTien";
            mnuNhanTien.Size = new Size(180, 24);
            mnuNhanTien.Text = "\tF1 - Giao dịch nhận tiền";
            // 
            // mnuSoDu
            // 
            mnuSoDu.Name = "mnuSoDu";
            mnuSoDu.Size = new Size(224, 26);
            mnuSoDu.Text = "F2 - Xem số dư";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1082, 603);
            Controls.Add(dgvGiaoDich);
            Controls.Add(btnLamMoi);
            Controls.Add(btnThem);
            Controls.Add(txtNoiDung);
            Controls.Add(lblNoiDung);
            Controls.Add(txtSoTien);
            Controls.Add(lblSoTien);
            Controls.Add(cboLoaiGD);
            Controls.Add(lblLoaiGD);
            Controls.Add(cboTaiKhoan);
            Controls.Add(lblTaiKhoan);
            Controls.Add(lblTieuDe);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(1000, 650);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý giao dịch tài khoản";
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblTaiKhoan;
        private ComboBox cboTaiKhoan;
        private Label lblLoaiGD;
        private ComboBox cboLoaiGD;
        private Label lblSoTien;
        private TextBox txtSoTien;
        private Label lblNoiDung;
        private TextBox txtNoiDung;
        private Button btnThem;
        private Button btnLamMoi;
        private DataGridView dgvGiaoDich;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuNhanTien;
        private ToolStripMenuItem mnuSoDu;
    }
}
