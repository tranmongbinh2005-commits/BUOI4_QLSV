using System;
using System.Windows.Forms;

namespace QLSV
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.Load += Form1_Load;
            this.btnThem.Click += btnThem_Click;
            this.btnXoa.Click += btnXoa_Click;
            this.dgvSinhVien.CellClick += dgvSinhVien_CellClick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvSinhVien.AllowUserToAddRows = false;

            if (cboChuyenNganh.Items.Count > 0)
                cboChuyenNganh.SelectedIndex = 0;
            rdbNu.Checked = true;

            txtNam.Text = "0";
            txtNu.Text = "0";

            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.MultiSelect = false;
        }

        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }

        private int GetSelectedRow(string mssv)
        {
            for (int i = 0; i < dgvSinhVien.Rows.Count; i++)
            {
                if (dgvSinhVien.Rows[i].Cells[0].Value != null &&
                    dgvSinhVien.Rows[i].Cells[0].Value.ToString() == mssv)
                {
                    return i;
                }
            }
            return -1;
        }

        private void InsertUpdate(int rowIndex)
        {
            dgvSinhVien.Rows[rowIndex].Cells[0].Value = txtMSSV.Text.Trim();
            dgvSinhVien.Rows[rowIndex].Cells[1].Value = textBox2.Text.Trim();   
            dgvSinhVien.Rows[rowIndex].Cells[2].Value = rdbNam.Checked ? "Nam" : "Nữ";
            dgvSinhVien.Rows[rowIndex].Cells[3].Value = textBox4.Text.Trim();   
            dgvSinhVien.Rows[rowIndex].Cells[4].Value = cboChuyenNganh.Text;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMSSV.Text) ||
                    string.IsNullOrWhiteSpace(textBox2.Text) ||
                    string.IsNullOrWhiteSpace(textBox4.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!float.TryParse(textBox4.Text.Trim(), out float dtb))
                {
                    MessageBox.Show("Điểm trung bình phải là số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int row = GetSelectedRow(txtMSSV.Text.Trim());
                if (row == -1) 
                {
                    int newRow = dgvSinhVien.Rows.Add();
                    InsertUpdate(newRow);
                    MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else 
                {
                    InsertUpdate(row);
                    MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                UpdateCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string mssv = txtMSSV.Text.Trim();
                if (mssv == "")
                {
                    MessageBox.Show("Vui lòng nhập MSSV cần xóa vào ô Mã Sinh Viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int row = GetSelectedRow(mssv);
                if (row == -1)
                {
                    MessageBox.Show("Không tìm thấy MSSV cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    dgvSinhVien.Rows.RemoveAt(row);
                    MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UpdateCount();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvSinhVien.Rows.Count)
            {
                var row = dgvSinhVien.Rows[e.RowIndex];
                txtMSSV.Text = row.Cells[0].Value?.ToString();
                textBox2.Text = row.Cells[1].Value?.ToString();
                string gt = row.Cells[2].Value?.ToString();
                if (gt == "Nam") rdbNam.Checked = true;
                else rdbNu.Checked = true;
                textBox4.Text = row.Cells[3].Value?.ToString();
                cboChuyenNganh.Text = row.Cells[4].Value?.ToString();
            }
        }

        private void UpdateCount()
        {
            int nam = 0, nu = 0;
            foreach (DataGridViewRow row in dgvSinhVien.Rows)
            {
                if (row.Cells[2].Value != null)
                {
                    if (row.Cells[2].Value.ToString() == "Nam") nam++;
                    else nu++;
                }
            }
            txtNam.Text = nam.ToString();
            txtNu.Text = nu.ToString();
        }
    }
}
