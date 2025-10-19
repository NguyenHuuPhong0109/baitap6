using LAB04_01.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAB04_01
{

    public partial class Form1 : Form
    {
        ContextDB context = new ContextDB();
        public Form1()
        {
            InitializeComponent();
        }

        private void FillFalcultyCombobox(List<Faculty> listFacultys)
        {
            this.cmbKhoa.DataSource = listFacultys;
            this.cmbKhoa.DisplayMember = "FacultyName";
            this.cmbKhoa.ValueMember = "FacultyID";
        }

        private void BindGrid(List<Student> listStudent)
        {
            dgvStudent.Rows.Clear();
            foreach (var item in listStudent)
            {
                int index = dgvStudent.Rows.Add();
                dgvStudent.Rows[index].Cells[0].Value = item.StudentID;
                dgvStudent.Rows[index].Cells[1].Value = item.FullName;
                dgvStudent.Rows[index].Cells[2].Value = item.Faculty.FacultyName;
                dgvStudent.Rows[index].Cells[3].Value = item.AverageScore;
            }
        }

        private void ResetControls()
        {
            txtMaSoSV.Text = "";
            txtHoTen.Text = "";
            txtDiemTB.Text = "";
            if (cmbKhoa.Items.Count > 0)
            {
                cmbKhoa.SelectedIndex = 0;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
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

        private void dgvStudent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Logic has been moved to dgvStudent_SelectionChanged
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra thông tin nhập liệu [cite: 14]
                if (txtMaSoSV.Text == "" || txtHoTen.Text == "" || txtDiemTB.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                // Kiểm tra độ dài mã số sinh viên [cite: 16]
                if (txtMaSoSV.Text.Length != 10)
                {
                    MessageBox.Show("Mã số sinh viên phải có 10 kí tự!");
                    return;
                }

                // Kiểm tra sinh viên đã tồn tại chưa
                Student existingStudent = context.Student.FirstOrDefault(s => s.StudentID == txtMaSoSV.Text);
                if (existingStudent != null)
                {
                    MessageBox.Show("Mã số sinh viên đã tồn tại!");
                    return;
                }

                // Thêm sinh viên mới [cite: 18]
                Student newStudent = new Student()
                {
                    StudentID = txtMaSoSV.Text,
                    FullName = txtHoTen.Text,
                    AverageScore = double.Parse(txtDiemTB.Text),
                    FacultyID = (int)cmbKhoa.SelectedValue
                };

                context.Student.Add(newStudent);
                context.SaveChanges();

                // Tải lại danh sách và thông báo [cite: 18]
                BindGrid(context.Student.ToList());
                ResetControls();
                MessageBox.Show("Thêm mới dữ liệu thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra thông tin nhập liệu [cite: 14]
                if (txtMaSoSV.Text == "" || txtHoTen.Text == "" || txtDiemTB.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                // Tìm sinh viên cần sửa trong CSDL
                Student dbUpdate = context.Student.FirstOrDefault(p => p.StudentID == txtMaSoSV.Text);
                if (dbUpdate != null)
                {
                    // Cập nhật thông tin [cite: 19]
                    dbUpdate.FullName = txtHoTen.Text;
                    dbUpdate.AverageScore = double.Parse(txtDiemTB.Text);
                    dbUpdate.FacultyID = (int)cmbKhoa.SelectedValue;

                    context.SaveChanges();

                    // Tải lại danh sách và thông báo [cite: 19]
                    BindGrid(context.Student.ToList());
                    ResetControls();
                    MessageBox.Show("Cập nhật dữ liệu thành công!");
                }
                else
                {
                    MessageBox.Show("Không tìm thấy MSSV cần sửa!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                // Tìm sinh viên cần xóa
                Student dbDelete = context.Student.FirstOrDefault(p => p.StudentID == txtMaSoSV.Text);
                if (dbDelete != null)
                {
                    // Hiển thị cảnh báo xác nhận [cite: 24]
                    DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        context.Student.Remove(dbDelete);
                        context.SaveChanges();

                        // Tải lại danh sách và thông báo [cite: 24]
                        BindGrid(context.Student.ToList());
                        ResetControls();
                        MessageBox.Show("Xóa sinh viên thành công!");
                    }
                }
                else
                {
                    MessageBox.Show("Không tìm thấy MSSV cần xóa!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void quảnLýKhoaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //show form quản lý khoa
            frmFalculty formFacultys = new frmFalculty(this);

            formFacultys.ShowDialog();

        }

        private void tìmKiếmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmTimKiem TK = new FrmTimKiem(this);

            TK.Show();
        }

        private void btnQLK_Click(object sender, EventArgs e)
        {
            frmFalculty formFacultys = new frmFalculty(this);

            formFacultys.ShowDialog();
        }

        private void btnTK_Click(object sender, EventArgs e)
        {
            FrmTimKiem TK = new FrmTimKiem(this);

            TK.Show();
        }

        private void dgvStudent_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvStudent.SelectedRows.Count > 0)
                {
                    DataGridViewRow selectedRow = dgvStudent.SelectedRows[0];
                    if (selectedRow.Cells[0].Value != null)
                        txtMaSoSV.Text = selectedRow.Cells[0].Value.ToString();
                    if (selectedRow.Cells[1].Value != null)
                        txtHoTen.Text = selectedRow.Cells[1].Value.ToString();
                    if (selectedRow.Cells[2].Value != null)
                        cmbKhoa.Text = selectedRow.Cells[2].Value.ToString();
                    if (selectedRow.Cells[3].Value != null)
                        txtDiemTB.Text = selectedRow.Cells[3].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
