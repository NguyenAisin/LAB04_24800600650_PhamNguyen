using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;

using bai01_tuan04.Models;
namespace bai01_tuan04
{
    public partial class FrmThemKhoa : Form
    {
        public FrmThemKhoa()
        {
            InitializeComponent();
        }

        // Form Load
        private void FrmThemKhoa_Load(object sender, EventArgs e)
        {
            dataGridviewQLKhoa.AutoGenerateColumns = true;
            dataGridviewQLKhoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridviewQLKhoa.MultiSelect = false;
            dataGridviewQLKhoa.ReadOnly = true;

            LoadKhoa();
        }

        // Load danh sách khoa
        private void LoadKhoa()
        {
            using (var db = new QuanLySinhVienDbContext())
            {
                var ds = db.Khoas
                    .Select(k => new
                    {
                        k.Id,
                        k.TenKhoa
                    })
                    .ToList();

                dataGridviewQLKhoa.DataSource = ds;

                dataGridviewQLKhoa.Columns["Id"].Visible = false;
                dataGridviewQLKhoa.Columns["TenKhoa"].HeaderText = "Tên khoa";
            }
        }

        // Chọn khoa trên bảng
        private void dataGridviewQLKhoa_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dataGridviewQLKhoa.Rows[e.RowIndex];

            txtTenKhoa.Text = row.Cells["TenKhoa"].Value?.ToString();
        }

        // Thêm khoa
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenKhoa.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khoa!");
                txtTenKhoa.Focus();
                return;
            }

            string tenKhoa = txtTenKhoa.Text.Trim();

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
            txtTenKhoa.Clear();

            MessageBox.Show("Thêm khoa thành công!");
        }

        // Sửa khoa
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridviewQLKhoa.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn khoa cần sửa!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenKhoa.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khoa!");
                txtTenKhoa.Focus();
                return;
            }

            int id = Convert.ToInt32(
                dataGridviewQLKhoa.CurrentRow.Cells["Id"].Value);

            string tenKhoa = txtTenKhoa.Text.Trim();

            using (var db = new QuanLySinhVienDbContext())
            {
                var khoa = db.Khoas.Find(id);

                if (khoa == null)
                {
                    MessageBox.Show("Không tìm thấy khoa!");
                    return;
                }

                if (db.Khoas.Any(k => k.TenKhoa == tenKhoa && k.Id != id))
                {
                    MessageBox.Show("Tên khoa đã tồn tại!");
                    return;
                }

                khoa.TenKhoa = tenKhoa;

                db.SaveChanges();
            }

            LoadKhoa();

            MessageBox.Show("Cập nhật khoa thành công!");
        }

        // Xóa khoa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridviewQLKhoa.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn khoa cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa khoa này?",
                "Xác nhận", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.No)
                return;

            int id = Convert.ToInt32(
                dataGridviewQLKhoa.CurrentRow.Cells["Id"].Value);

            using (var db = new QuanLySinhVienDbContext())
            {
                var khoa = db.Khoas.Find(id);

                if (khoa != null)
                {
                    db.Khoas.Remove(khoa);
                    db.SaveChanges();
                }
            }

            LoadKhoa();
            txtTenKhoa.Clear();

            MessageBox.Show("Xóa khoa thành công!");
        }

        private void lblThongTinKhoa_Click(object sender, EventArgs e)
        {

        }

        private void lblTenKhoa_Click(object sender, EventArgs e)
        {

        }

        private void lblTuaDeKhoa_Click(object sender, EventArgs e)
        {

        }
    }
}
