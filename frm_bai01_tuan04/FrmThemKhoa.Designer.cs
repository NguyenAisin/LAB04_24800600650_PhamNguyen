namespace bai01_tuan04
{
    partial class FrmThemKhoa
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmThemKhoa));
            lblTenKhoa = new Label();
            txtTenKhoa = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            lblThongTinKhoa = new Label();
            lblTuaDeKhoa = new Label();
            dataGridviewQLKhoa = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridviewQLKhoa).BeginInit();
            SuspendLayout();
            // 
            // lblTenKhoa
            // 
            lblTenKhoa.AutoSize = true;
            lblTenKhoa.Location = new Point(31, 124);
            lblTenKhoa.Name = "lblTenKhoa";
            lblTenKhoa.Size = new Size(59, 15);
            lblTenKhoa.TabIndex = 0;
            lblTenKhoa.Text = "Tên Khoa:";
            lblTenKhoa.Click += lblTenKhoa_Click;
            // 
            // txtKhoa
            // 
            txtTenKhoa.Location = new Point(97, 121);
            txtTenKhoa.Name = "txtKhoa";
            txtTenKhoa.Size = new Size(257, 23);
            txtTenKhoa.TabIndex = 1;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.DarkGreen;
            btnThem.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnThem.ForeColor = SystemColors.ButtonFace;
            btnThem.Location = new Point(24, 177);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(95, 49);
            btnThem.TabIndex = 2;
            btnThem.Text = "+ Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.DodgerBlue;
            btnSua.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnSua.ForeColor = SystemColors.ButtonFace;
            btnSua.Location = new Point(155, 177);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(95, 49);
            btnSua.TabIndex = 3;
            btnSua.Text = "✎ Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.DarkRed;
            btnXoa.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnXoa.ForeColor = SystemColors.ButtonFace;
            btnXoa.Location = new Point(285, 177);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(95, 49);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "🗙 Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // lblThongTinKhoa
            // 
            lblThongTinKhoa.AutoSize = true;
            lblThongTinKhoa.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThongTinKhoa.Location = new Point(31, 84);
            lblThongTinKhoa.Name = "lblThongTinKhoa";
            lblThongTinKhoa.Size = new Size(130, 21);
            lblThongTinKhoa.TabIndex = 5;
            lblThongTinKhoa.Text = "Thông Tin Khoa";
            lblThongTinKhoa.Click += lblThongTinKhoa_Click;
            // 
            // lblTuaDeKhoa
            // 
            lblTuaDeKhoa.AutoSize = true;
            lblTuaDeKhoa.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTuaDeKhoa.ForeColor = Color.MediumBlue;
            lblTuaDeKhoa.Location = new Point(127, 38);
            lblTuaDeKhoa.Name = "lblTuaDeKhoa";
            lblTuaDeKhoa.Size = new Size(171, 32);
            lblTuaDeKhoa.TabIndex = 6;
            lblTuaDeKhoa.Text = "Quản Lý Khoa";
            lblTuaDeKhoa.Click += lblTuaDeKhoa_Click;
            // 
            // dataGridviewQLKhoa
            // 
            dataGridviewQLKhoa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridviewQLKhoa.Location = new Point(24, 245);
            dataGridviewQLKhoa.Name = "dataGridviewQLKhoa";
            dataGridviewQLKhoa.Size = new Size(356, 160);
            dataGridviewQLKhoa.TabIndex = 7;
            dataGridviewQLKhoa.CellContentClick += dataGridviewQLKhoa_CellContentClick;
            // 
            // FrmThemKhoa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(427, 450);
            Controls.Add(dataGridviewQLKhoa);
            Controls.Add(lblTuaDeKhoa);
            Controls.Add(lblThongTinKhoa);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(txtTenKhoa);
            Controls.Add(lblTenKhoa);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmThemKhoa";
            Text = "FrmThemKhoa";
            ((System.ComponentModel.ISupportInitialize)dataGridviewQLKhoa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTenKhoa;
        private TextBox txtTenKhoa;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Label lblThongTinKhoa;
        private Label lblTuaDeKhoa;
        private DataGridView dataGridviewQLKhoa;
    }
}