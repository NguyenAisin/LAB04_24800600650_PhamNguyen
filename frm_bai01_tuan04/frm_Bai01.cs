
using bai01_tuan04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System;
using System.Linq;
using System.Windows.Forms;

namespace frm_bai01_tuan04
{
    public partial class frm_Bai01 : Form
    {
        public frm_Bai01()
        {
            InitializeComponent();
        }

        // Cấu hình ngày sinh
        private void CauHinhNgaySinh()
        {
            dateNgaySinh.MinDate = new DateTime(2000, 1, 1);
            dateNgaySinh.MaxDate = DateTime.Today.AddYears(-18);
            dateNgaySinh.Value = dateNgaySinh.MaxDate;
            dateNgaySinh.Format = DateTimePickerFormat.Short;
        }

        // Form Load
        private void Form1_Load(object sender, EventArgs e)
        {
            CauHinhNgaySinh();

            dataGridViewQLSV.AutoGenerateColumns = true;
            dataGridViewQLSV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewQLSV.MultiSelect = false;
            dataGridViewQLSV.ReadOnly = true;
            dataGridViewQLSV.CellClick += dataGridViewQLSV_CellClick;

            LoadKhoa();
            LoadSinhVien();

            lblTrangThai.Text = "Sẵn sàng";
        }

        // Load danh sách khoa
        private void LoadKhoa()
        {
            using (var db = new QuanLySinhVienDbContext())
            {
                comboBoxKhoa.DataSource = db.Khoas.ToList();
                comboBoxKhoa.DisplayMember = "TenKhoa";
                comboBoxKhoa.ValueMember = "Id";
                comboBoxKhoa.SelectedIndex = -1;
            }
        }

        // Load danh sách sinh viên
        private void LoadSinhVien()
        {
            using (var db = new QuanLySinhVienDbContext())
            {
                var ds = db.SinhViens
                    .Include(sv => sv.Khoa)
                    .Select(sv => new
                    {
                        sv.Id,
                        sv.MaSV,
                        sv.HoTen,
                        sv.NgaySinh,
                        sv.GioiTinh,
                        TenKhoa = sv.Khoa!.TenKhoa,
                        sv.DiemTB
                    })
                    .ToList();

                dataGridViewQLSV.DataSource = ds;

                dataGridViewQLSV.Columns["Id"].Visible = false;
                dataGridViewQLSV.Columns["MaSV"].HeaderText = "Mã SV";
                dataGridViewQLSV.Columns["HoTen"].HeaderText = "Họ Tên";
                dataGridViewQLSV.Columns["NgaySinh"].HeaderText = "Ngày sinh";
                dataGridViewQLSV.Columns["GioiTinh"].HeaderText = "Giới tính";
                dataGridViewQLSV.Columns["TenKhoa"].HeaderText = "Khoa";
                dataGridViewQLSV.Columns["DiemTB"].HeaderText = "Điểm TB";

                lblTongSoSinhVien.Text = "Tổng số sinh viên: " + ds.Count;
            }
        }

        // Kiểm tra dữ liệu
        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtMSSV.Text))
            {
                MessageBox.Show("Vui lòng nhập mã sinh viên!");
                txtMSSV.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                txtHoTen.Focus();
                return false;
            }

            if (dateNgaySinh.Value.Date < new DateTime(2000, 1, 1) ||
                dateNgaySinh.Value.Date > DateTime.Today.AddYears(-18))
            {
                MessageBox.Show("Ngày sinh phải từ 01/01/2000 và đủ 18 tuổi trở lên!");
                return false;
            }

            if (!rdBtnNam.Checked && !rdBtnNu.Checked)
            {
                MessageBox.Show("Vui lòng chọn giới tính!");
                return false;
            }

            if (comboBoxKhoa.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn khoa!");
                return false;
            }

            if (!double.TryParse(txtDTB.Text, out double diem))
            {
                MessageBox.Show("Điểm trung bình không hợp lệ!");
                txtDTB.Focus();
                return false;
            }

            if (diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm trung bình phải từ 0 đến 10!");
                txtDTB.Focus();
                return false;
            }

            return true;
        }

        // Lấy giới tính
        private string LayGioiTinh()
        {
            return rdBtnNam.Checked ? "Nam" : "Nữ";
        }

        // Chọn sinh viên trên bảng
        private void dataGridViewQLSV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dataGridViewQLSV.Rows[e.RowIndex];

            txtMSSV.Text = row.Cells["MaSV"].Value?.ToString();
            txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();
            dateNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);

            string gioiTinh = row.Cells["GioiTinh"].Value?.ToString();

            rdBtnNam.Checked = gioiTinh == "Nam";
            rdBtnNu.Checked = gioiTinh == "Nữ";

            comboBoxKhoa.Text = row.Cells["TenKhoa"].Value?.ToString();
            txtDTB.Text = row.Cells["DiemTB"].Value?.ToString();

            lblTrangThai.Text = "Đã chọn sinh viên";
        }

        // Thêm sinh viên
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            using (var db = new QuanLySinhVienDbContext())
            {
                string maSV = txtMSSV.Text.Trim();

                if (db.SinhViens.Any(sv => sv.MaSV == maSV))
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại!");
                    return;
                }

                SinhVien sv = new SinhVien
                {
                    MaSV = maSV,
                    HoTen = txtHoTen.Text.Trim(),
                    NgaySinh = dateNgaySinh.Value,
                    GioiTinh = LayGioiTinh(),
                    DiemTB = double.Parse(txtDTB.Text),
                    KhoaId = Convert.ToInt32(comboBoxKhoa.SelectedValue)
                };

                db.SinhViens.Add(sv);
                db.SaveChanges();
            }

            LoadSinhVien();
            lblTrangThai.Text = "Thêm sinh viên thành công!";
            MessageBox.Show("Thêm sinh viên thành công!");
        }

        // Thêm khoa
        private void btnThemKhoa_Click(object sender, EventArgs e)
        {
            string tenKhoa = Interaction.InputBox(
                "Nhập tên khoa mới:", "Thêm khoa", "");

            if (string.IsNullOrWhiteSpace(tenKhoa)) return;

            tenKhoa = tenKhoa.Trim();

            using (var db = new QuanLySinhVienDbContext())
            {
                if (db.Khoas.Any(k => k.TenKhoa == tenKhoa))
                {
                    MessageBox.Show("Khoa đã tồn tại!");
                    return;
                }

                db.Khoas.Add(new Khoa
                {
                    TenKhoa = tenKhoa
                });

                db.SaveChanges();
            }

            LoadKhoa();
            comboBoxKhoa.Text = tenKhoa;

            lblTrangThai.Text = "Thêm khoa thành công!";
            MessageBox.Show("Thêm khoa thành công!");
        }

        // Sửa sinh viên
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridViewQLSV.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!");
                return;
            }

            if (!KiemTraDuLieu()) return;

            int id = Convert.ToInt32(
                dataGridViewQLSV.CurrentRow.Cells["Id"].Value);

            using (var db = new QuanLySinhVienDbContext())
            {
                var sv = db.SinhViens.Find(id);

                if (sv == null)
                {
                    MessageBox.Show("Không tìm thấy sinh viên!");
                    return;
                }

                string maSV = txtMSSV.Text.Trim();

                if (db.SinhViens.Any(s => s.MaSV == maSV && s.Id != id))
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại!");
                    return;
                }

                sv.MaSV = maSV;
                sv.HoTen = txtHoTen.Text.Trim();
                sv.NgaySinh = dateNgaySinh.Value;
                sv.GioiTinh = LayGioiTinh();
                sv.DiemTB = double.Parse(txtDTB.Text);
                sv.KhoaId = Convert.ToInt32(comboBoxKhoa.SelectedValue);

                db.SaveChanges();
            }

            LoadSinhVien();
            lblTrangThai.Text = "Cập nhật thành công!";
            MessageBox.Show("Cập nhật sinh viên thành công!");
        }

        // Xóa sinh viên
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridViewQLSV.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa?",
                "Xác nhận", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.No)
                return;

            int id = Convert.ToInt32(
                dataGridViewQLSV.CurrentRow.Cells["Id"].Value);

            using (var db = new QuanLySinhVienDbContext())
            {
                var sv = db.SinhViens.Find(id);

                if (sv != null)
                {
                    db.SinhViens.Remove(sv);
                    db.SaveChanges();
                }
            }

            LoadSinhVien();
            XoaTrang();

            lblTrangThai.Text = "Đã xóa sinh viên!";
            MessageBox.Show("Xóa sinh viên thành công!");
        }

        // Xóa trắng
        private void XoaTrang()
        {
            txtMSSV.Clear();
            txtHoTen.Clear();
            txtDTB.Clear();

            rdBtnNam.Checked = false;
            rdBtnNu.Checked = false;

            comboBoxKhoa.SelectedIndex = -1;
            dateNgaySinh.Value = dateNgaySinh.MaxDate;

            dataGridViewQLSV.ClearSelection();
        }

        // Làm mới
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            XoaTrang();
            LoadKhoa();
            LoadSinhVien();

            lblTrangThai.Text = "Đã làm mới dữ liệu";
        }

        // Các sự kiện Label
        private void lblThongTinSV_Click(object sender, EventArgs e) { }
        private void lblMSSV_Click(object sender, EventArgs e) { }
        private void lblHoTen_Click(object sender, EventArgs e) { }
        private void lblNgaySinh_Click(object sender, EventArgs e) { }
        private void lblGioiTinh_Click(object sender, EventArgs e) { }
        private void lblKhoa_Click(object sender, EventArgs e) { }
        private void lblDTB_Click(object sender, EventArgs e) { }
        private void lblTrangThai_Click(object sender, EventArgs e) { }
        private void lblTongSoSinhVien_Click(object sender, EventArgs e) { }

        // Các sự kiện TextBox và ComboBox
        private void txtMSSV_TextChanged(object sender, EventArgs e) { }
        private void txtHoTen_TextChanged(object sender, EventArgs e) { }
        private void comboBoxKhoa_SelectedIndexChanged(object sender, EventArgs e) { }
        private void txtDTB_TextChanged(object sender, EventArgs e) { }
        private void dateNgaySinh_ValueChanged(object sender, EventArgs e) { }

        // RadioButton
        private void rdBtnNam_CheckedChanged(object sender, EventArgs e) { }
        private void rdBtnNu_CheckedChanged(object sender, EventArgs e) { }

        // Sự kiện DataGridView
        private void dataGridViewQLSV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
