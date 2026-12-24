namespace frm_bai01_tuan04
{
    partial class frm_Bai01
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Bai01));
            lblTieuDeQLThongTinSV = new Label();
            lblThongTinSV = new Label();
            lblHoTen = new Label();
            lblNgaySinh = new Label();
            lblGioiTinh = new Label();
            lblKhoa = new Label();
            btnThem = new Button();
            btnSua = new Button();
            rdBtnNam = new RadioButton();
            rdBtnNu = new RadioButton();
            btnXoa = new Button();
            btnRefresh = new Button();
            btnThemKhoa = new Button();
            txtMSSV = new TextBox();
            txtHoTen = new TextBox();
            menuStrip1 = new MenuStrip();
            tệpToolStripMenuItem = new ToolStripMenuItem();
            dữLiệuToolStripMenuItem = new ToolStripMenuItem();
            lblDTB = new Label();
            txtDTB = new TextBox();
            dataGridViewQLSV = new DataGridView();
            dateNgaySinh = new DateTimePicker();
            comboBoxKhoa = new ComboBox();
            lblTrangThai = new Label();
            lblTongSoSinhVien = new Label();
            lblMSSV = new Label();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewQLSV).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDeQLThongTinSV
            // 
            lblTieuDeQLThongTinSV.AutoSize = true;
            lblTieuDeQLThongTinSV.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDeQLThongTinSV.ForeColor = Color.MediumBlue;
            lblTieuDeQLThongTinSV.Location = new Point(209, 24);
            lblTieuDeQLThongTinSV.Name = "lblTieuDeQLThongTinSV";
            lblTieuDeQLThongTinSV.Size = new Size(387, 32);
            lblTieuDeQLThongTinSV.TabIndex = 0;
            lblTieuDeQLThongTinSV.Text = "QUẢN LÝ THÔNG TIN SINH VIÊN";
            lblTieuDeQLThongTinSV.Click += lblTieuDeQLThongTinSV_Click;
            // 
            // lblThongTinSV
            // 
            lblThongTinSV.AutoSize = true;
            lblThongTinSV.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThongTinSV.Location = new Point(12, 56);
            lblThongTinSV.Name = "lblThongTinSV";
            lblThongTinSV.Size = new Size(149, 20);
            lblThongTinSV.TabIndex = 1;
            lblThongTinSV.Text = "Thông Tin Sinh Viên";
            lblThongTinSV.Click += lblThongTinSV_Click;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(12, 137);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(60, 15);
            lblHoTen.TabIndex = 2;
            lblHoTen.Text = "Họ và Tên";
            lblHoTen.Click += lblHoTen_Click;
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(12, 193);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(61, 15);
            lblNgaySinh.TabIndex = 3;
            lblNgaySinh.Text = "Ngày Sinh";
            lblNgaySinh.Click += lblNgaySinh_Click;
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Location = new Point(12, 255);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(55, 15);
            lblGioiTinh.TabIndex = 4;
            lblGioiTinh.Text = "Giới Tính";
            lblGioiTinh.Click += lblGioiTinh_Click;
            // 
            // lblKhoa
            // 
            lblKhoa.AutoSize = true;
            lblKhoa.Location = new Point(12, 308);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(34, 15);
            lblKhoa.TabIndex = 5;
            lblKhoa.Text = "Khoa";
            lblKhoa.Click += lblKhoa_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.Green;
            btnThem.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnThem.ForeColor = SystemColors.Control;
            btnThem.Location = new Point(12, 415);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(98, 44);
            btnThem.TabIndex = 6;
            btnThem.Text = "+ Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.Blue;
            btnSua.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnSua.ForeColor = SystemColors.Control;
            btnSua.Location = new Point(116, 415);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(98, 44);
            btnSua.TabIndex = 7;
            btnSua.Text = "✎ Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // rdBtnNam
            // 
            rdBtnNam.AutoSize = true;
            rdBtnNam.Location = new Point(12, 273);
            rdBtnNam.Name = "rdBtnNam";
            rdBtnNam.Size = new Size(51, 19);
            rdBtnNam.TabIndex = 8;
            rdBtnNam.TabStop = true;
            rdBtnNam.Text = "Nam";
            rdBtnNam.UseVisualStyleBackColor = true;
            rdBtnNam.CheckedChanged += rdBtnNam_CheckedChanged;
            // 
            // rdBtnNu
            // 
            rdBtnNu.AutoSize = true;
            rdBtnNu.Location = new Point(93, 273);
            rdBtnNu.Name = "rdBtnNu";
            rdBtnNu.Size = new Size(41, 19);
            rdBtnNu.TabIndex = 9;
            rdBtnNu.TabStop = true;
            rdBtnNu.Text = "Nữ";
            rdBtnNu.UseVisualStyleBackColor = true;
            rdBtnNu.CheckedChanged += rdBtnNu_CheckedChanged;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Crimson;
            btnXoa.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnXoa.ForeColor = SystemColors.Control;
            btnXoa.Location = new Point(12, 465);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(98, 44);
            btnXoa.TabIndex = 10;
            btnXoa.Text = "🗙 Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.DarkGray;
            btnRefresh.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnRefresh.ForeColor = SystemColors.Control;
            btnRefresh.Location = new Point(116, 465);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(98, 44);
            btnRefresh.TabIndex = 11;
            btnRefresh.Text = "⟳ Làm Mới";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnThemKhoa
            // 
            btnThemKhoa.BackColor = Color.DarkOrange;
            btnThemKhoa.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThemKhoa.Location = new Point(148, 308);
            btnThemKhoa.Name = "btnThemKhoa";
            btnThemKhoa.Size = new Size(64, 53);
            btnThemKhoa.TabIndex = 12;
            btnThemKhoa.Text = "+";
            btnThemKhoa.UseVisualStyleBackColor = false;
            btnThemKhoa.Click += btnThemKhoa_Click;
            // 
            // txtMSSV
            // 
            txtMSSV.Location = new Point(12, 111);
            txtMSSV.Name = "txtMSSV";
            txtMSSV.Size = new Size(100, 23);
            txtMSSV.TabIndex = 13;
            txtMSSV.TextChanged += txtMSSV_TextChanged;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(12, 155);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(100, 23);
            txtHoTen.TabIndex = 14;
            txtHoTen.TextChanged += txtHoTen_TextChanged;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { tệpToolStripMenuItem, dữLiệuToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 15;
            menuStrip1.Text = "menuStrip1";
            // 
            // tệpToolStripMenuItem
            // 
            tệpToolStripMenuItem.Name = "tệpToolStripMenuItem";
            tệpToolStripMenuItem.Size = new Size(39, 20);
            tệpToolStripMenuItem.Text = "Tệp";
            tệpToolStripMenuItem.Click += tệpToolStripMenuItem_Click;
            // 
            // dữLiệuToolStripMenuItem
            // 
            dữLiệuToolStripMenuItem.Name = "dữLiệuToolStripMenuItem";
            dữLiệuToolStripMenuItem.Size = new Size(59, 20);
            dữLiệuToolStripMenuItem.Text = "Dữ Liệu";
            dữLiệuToolStripMenuItem.Click += dữLiệuToolStripMenuItem_Click;
            // 
            // lblDTB
            // 
            lblDTB.AutoSize = true;
            lblDTB.Location = new Point(12, 368);
            lblDTB.Name = "lblDTB";
            lblDTB.Size = new Size(96, 15);
            lblDTB.TabIndex = 16;
            lblDTB.Text = "Điểm Trung Bình";
            lblDTB.Click += lblDTB_Click;
            // 
            // txtDTB
            // 
            txtDTB.Location = new Point(12, 386);
            txtDTB.Name = "txtDTB";
            txtDTB.Size = new Size(100, 23);
            txtDTB.TabIndex = 17;
            txtDTB.TextChanged += txtDTB_TextChanged;
            // 
            // dataGridViewQLSV
            // 
            dataGridViewQLSV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewQLSV.Location = new Point(242, 86);
            dataGridViewQLSV.Name = "dataGridViewQLSV";
            dataGridViewQLSV.Size = new Size(546, 435);
            dataGridViewQLSV.TabIndex = 18;
            dataGridViewQLSV.CellContentClick += dataGridViewQLSV_CellContentClick;
            // 
            // dateNgaySinh
            // 
            dateNgaySinh.Location = new Point(12, 211);
            dateNgaySinh.Name = "dateNgaySinh";
            dateNgaySinh.Size = new Size(200, 23);
            dateNgaySinh.TabIndex = 19;
            dateNgaySinh.ValueChanged += dateNgaySinh_ValueChanged;
            // 
            // comboBoxKhoa
            // 
            comboBoxKhoa.FormattingEnabled = true;
            comboBoxKhoa.Location = new Point(12, 326);
            comboBoxKhoa.Name = "comboBoxKhoa";
            comboBoxKhoa.Size = new Size(121, 23);
            comboBoxKhoa.TabIndex = 20;
            comboBoxKhoa.SelectedIndexChanged += comboBoxKhoa_SelectedIndexChanged;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(12, 536);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(55, 15);
            lblTrangThai.TabIndex = 21;
            lblTrangThai.Text = "Sẵn Sàng";
            lblTrangThai.Click += lblTrangThai_Click;
            // 
            // lblTongSoSinhVien
            // 
            lblTongSoSinhVien.AutoSize = true;
            lblTongSoSinhVien.Location = new Point(682, 536);
            lblTongSoSinhVien.Name = "lblTongSoSinhVien";
            lblTongSoSinhVien.Size = new Size(106, 15);
            lblTongSoSinhVien.TabIndex = 22;
            lblTongSoSinhVien.Text = "Tổng Số Sinh Viên:";
            lblTongSoSinhVien.Click += lblTongSoSinhVien_Click;
            // 
            // lblMSSV
            // 
            lblMSSV.AutoSize = true;
            lblMSSV.Location = new Point(12, 86);
            lblMSSV.Name = "lblMSSV";
            lblMSSV.Size = new Size(92, 15);
            lblMSSV.TabIndex = 23;
            lblMSSV.Text = "Mã Số Sinh Viên";
            lblMSSV.Click += lblMSSV_Click;
            // 
            // frm_Bai01
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 560);
            Controls.Add(lblMSSV);
            Controls.Add(lblTongSoSinhVien);
            Controls.Add(lblTrangThai);
            Controls.Add(comboBoxKhoa);
            Controls.Add(dateNgaySinh);
            Controls.Add(dataGridViewQLSV);
            Controls.Add(txtDTB);
            Controls.Add(lblDTB);
            Controls.Add(txtHoTen);
            Controls.Add(txtMSSV);
            Controls.Add(btnThemKhoa);
            Controls.Add(btnRefresh);
            Controls.Add(btnXoa);
            Controls.Add(rdBtnNu);
            Controls.Add(rdBtnNam);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(lblKhoa);
            Controls.Add(lblGioiTinh);
            Controls.Add(lblNgaySinh);
            Controls.Add(lblHoTen);
            Controls.Add(lblThongTinSV);
            Controls.Add(lblTieuDeQLThongTinSV);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Name = "frm_Bai01";
            Text = "Quản Lý Sinh Viên";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewQLSV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label2;
        private Label label3;
        private Label lblTieuDeQLThongTinSV;
        private Label lblThongTinSV;
        private Label lblHoTen;
        private Label lblNgaySinh;
        private Label label5;
        private Label lblKhoa;
        private Button button1;
        private Button button2;
        private RadioButton radioButton1;
        private RadioButton rdBtnNu;
        private RadioButton rdBtnNam;
        private Button button3;
        private Button button4;
        private Button btnThemKhoa;
        private TextBox txtMSSV;
        private TextBox txtHoTen;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem tệpToolStripMenuItem;
        private ToolStripMenuItem dữLiệuToolStripMenuItem;
        private Label label7;
        private TextBox textBox3;
        private TextBox txtDTB;
        private DataGridView dataGridView1;
        private DateTimePicker dateNgaySinh;
        private ComboBox comboBoxKhoa;
        private Label lblTrangThai;
        private Label lblTongSoSinhVien;
        private Label lblMSSV;
        private Label lblGioiTinh;
        private Label lblDTB;
        private DataGridView dataGridViewQLSV;

        private Button btnXoa;
        private Button btnThem;
        private Button btnSua;
        private Button btnRefresh;

        private void lblTieuDeQLThongTinSV_Click(object sender, EventArgs e)
        {

        }

        private void tệpToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void dữLiệuToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
