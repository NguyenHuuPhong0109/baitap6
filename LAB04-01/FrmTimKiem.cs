using LAB04_01.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAB04_01
{
    public partial class FrmTimKiem : Form
    {
        ContextDB context = new ContextDB();
        private Form parentForm;
        public FrmTimKiem(Form parent)
        {
            InitializeComponent();
            this.parentForm = parent;
        }

        private void BindGrid(List<Student> listStudent)
        {
            dgvKetQua.Rows.Clear();
            foreach (var item in listStudent)
            {
                int index = dgvKetQua.Rows.Add();
                dgvKetQua.Rows[index].Cells[0].Value = item.StudentID;
                dgvKetQua.Rows[index].Cells[1].Value = item.FullName;
                dgvKetQua.Rows[index].Cells[2].Value = item.Faculty.FacultyName;
                dgvKetQua.Rows[index].Cells[3].Value = item.AverageScore;
            }
        }

        private void FillFalcultyCombobox(List<Faculty> listFacultys)
        {
            this.cmbKhoa.DataSource = listFacultys;
            this.cmbKhoa.DisplayMember = "FacultyName";
            this.cmbKhoa.ValueMember = "FacultyID";
        }
        private void ResetControls()
        {
            txtMaSoSV.Text = "";
            txtHoTen.Text = "";

            if (cmbKhoa.Items.Count > 0)
            {
                cmbKhoa.SelectedIndex = 0;
            }
        }
        private void FrmTimKiem_Load(object sender, EventArgs e)
        {
            //load dữ liệu vào datagridview
            try
            {
                List<Faculty> listFacultys = context.Faculty.ToList();
                List<Student> listStudent = context.Student.ToList();
                FillFalcultyCombobox(listFacultys);
                BindGrid(listStudent);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            //Khi người dùng click vào button tìm kiếm sẽ tìm kiếm thông tin sinh viên thỏa các điều kiện tìm kiếm(không nhập có nghĩa là bỏ qua điều kiện tìm kiếm đó)
            try
            {
                string studentID = txtMaSoSV.Text.Trim();
                string fullName = txtHoTen.Text.Trim();
                string facultyName = cmbKhoa.Text;
                var query = context.Student.AsQueryable();
                if (!string.IsNullOrEmpty(studentID))
                {
                    query = query.Where(s => s.StudentID.Contains(studentID));
                }
                if (!string.IsNullOrEmpty(fullName))
                {
                    query = query.Where(s => s.FullName.Contains(fullName));
                }
                if (!string.IsNullOrEmpty(facultyName) && facultyName != "All")
                {
                    query = query.Where(s => s.Faculty.FacultyName == facultyName);
                }
                List<Student> result = query.ToList();
                BindGrid(result);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnXoa_Click(object sender, EventArgs e)
        {
            //Khi người dùng click vào button xóa: Trả lại giá trị mặc định như khi load formtìm kiếm.
            ResetControls();
            List<Student> listStudent = context.Student.ToList();
            BindGrid(listStudent);

        }

        private void btnTroVe_Click(object sender, EventArgs e)
        {
            // Hiển thị lại Form cha
            if (this.parentForm != null)
            {
                this.parentForm.Show();
            }


            this.Close();
        }

        private void dgvKetQua_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvKetQua.SelectedRows.Count > 0)
                {
                    DataGridViewRow selectedRow = dgvKetQua.SelectedRows[0];
                    if (selectedRow.Cells[0].Value != null)
                        txtMaSoSV.Text = selectedRow.Cells[0].Value.ToString();
                    if (selectedRow.Cells[1].Value != null)
                        txtHoTen.Text = selectedRow.Cells[1].Value.ToString();
                    if (selectedRow.Cells[2].Value != null)
                        cmbKhoa.Text = selectedRow.Cells[2].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
