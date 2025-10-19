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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace LAB04_01
{
    public partial class frmFalculty : Form
    {
        ContextDB context = new ContextDB();
        private Form parentForm;
        public frmFalculty(Form parent)
        {
            InitializeComponent();
            this.parentForm = parent;
        }

        private void dgvFaculty_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Code trong này không còn cần thiết vì đã có dgvFaculty_SelectionChanged xử lý
        }

        private void btnThemSua_Click(object sender, EventArgs e)
        {
            //thêm hoặc sửa khoa
            using (var context = new Models.ContextDB())
            {
                try
                {
                    int facultyID;
                    if (!int.TryParse(txtMaKhoa.Text, out facultyID))
                    {
                        MessageBox.Show("Mã khoa phải là số nguyên!");
                        return;
                    }
                    // Kiểm tra nếu mã khoa đã tồn tại trong cơ sở dữ liệu
                    var existingFaculty = context.Faculty.FirstOrDefault(f => f.FacultyID == facultyID);
                    if (existingFaculty != null)
                    {
                        // Cập nhật thông tin khoa
                        existingFaculty.FacultyName = txtTenKhoa.Text;
                        existingFaculty.TotalProfessor = int.Parse(txtTongSoGS.Text);
                        context.SaveChanges();
                        MessageBox.Show("Cập nhật thông tin khoa thành công!");
                    }
                    else
                    {
                        // Thêm mới khoa
                        var newFaculty = new Models.Faculty
                        {
                            FacultyID = facultyID,
                            FacultyName = txtTenKhoa.Text,
                            TotalProfessor = int.Parse(txtTongSoGS.Text)
                        };
                        context.Faculty.Add(newFaculty);
                        context.SaveChanges();
                        MessageBox.Show("Thêm mới khoa thành công!");
                    }
                    // Tải lại danh sách khoa và xóa trắng các textbox
                    BindGrid(context.Faculty.ToList());
                    ResetControls();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
        //private void FillFalcultyCombobox(List<Faculty> listFacultys)
        //{
        //    this..DataSource = listFacultys;
        //    this.cmbFaculty.DisplayMember = "FacultyName";
        //    this.cmbFaculty.ValueMember = "FacultyID";
        //}

        private void BindGrid(List<Faculty> listFacultys)
        {
            // đổ dữ liệu lên dataGridview
            dgvFaculty.Rows.Clear();
            foreach (var item in listFacultys)
            {
                int index = dgvFaculty.Rows.Add();
                dgvFaculty.Rows[index].Cells[0].Value = item.FacultyID;
                dgvFaculty.Rows[index].Cells[1].Value = item.FacultyName;
                dgvFaculty.Rows[index].Cells[2].Value = item.TotalProfessor;

            }


        }

        private void ResetControls()
        {
            txtMaKhoa.Text = "";
            txtTenKhoa.Text = "";
            txtTongSoGS.Text = "";

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            //xóa khoa
            using (var context = new Models.ContextDB())
            {
                try
                {
                    int facultyID;
                    if (!int.TryParse(txtMaKhoa.Text, out facultyID))
                    {
                        MessageBox.Show("Mã khoa phải là số nguyên!");
                        return;
                    }
                    // Tìm khoa cần xóa
                    var dbDelete = context.Faculty.FirstOrDefault(f => f.FacultyID == facultyID);
                    if (dbDelete != null)
                    {
                        // Hiển thị cảnh báo xác nhận
                        DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa khoa này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (result == DialogResult.Yes)
                        {
                            context.Faculty.Remove(dbDelete);
                            context.SaveChanges();
                            // Tải lại danh sách khoa và xóa trắng các textbox
                            BindGrid(context.Faculty.ToList());
                            ResetControls();
                            MessageBox.Show("Xóa khoa thành công!");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy mã khoa cần xóa!");
                    }
                }
                catch (Exception ex)
                {
                    // Lấy lỗi gốc (inner exception) để có thông báo chi tiết hơn
                    var innerException = ex.InnerException;
                    var errorMessage = ex.Message;
                    if (innerException != null)
                    {
                        errorMessage = innerException.Message;
                    }

                    // Kiểm tra xem có phải lỗi khóa ngoại không và đưa ra thông báo thân thiện
                    if (errorMessage.Contains("The DELETE statement conflicted with the REFERENCE constraint"))
                    {
                        MessageBox.Show("Lỗi: Không thể xóa khoa này vì vẫn còn dữ liệu liên quan (ví dụ: sinh viên, chuyên ngành).", "Lỗi Ràng buộc Dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("Lỗi: " + errorMessage);
                    }
                }
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            // Hiển thị lại Form cha
            if (this.parentForm != null)
            {
                this.parentForm.Show();
            }

            // Đóng form hiện tại (frmFalculty)
            this.Close();
        }

        private void frmFalculty_Load(object sender, EventArgs e)
        {
            try
            {
                //lấy ds khoa từ db
                var listFacultys = context.Faculty.ToList();
                //đổ dữ liệu lên datagridview
                BindGrid(listFacultys);

                //xóa trắng các textbox
                ResetControls();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void frmFalculty_Leave(object sender, EventArgs e)
        {
            // Hiển thị lại Form cha
            if (this.parentForm != null)
            {
                this.parentForm.Show();
            }

            // Đóng form hiện tại (frmFalculty)
            this.Close();
        }

        private void dgvFaculty_SelectionChanged(object sender, EventArgs e)
        {
            // Khi lựa chọn dòng thay đổi, hiển thị thông tin lên các textbox
            if (dgvFaculty.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvFaculty.SelectedRows[0];
                // Sử dụng toán tử ?. để tránh lỗi khi giá trị của ô là null
                txtMaKhoa.Text = selectedRow.Cells[0].Value?.ToString();
                txtTenKhoa.Text = selectedRow.Cells[1].Value?.ToString();
                txtTongSoGS.Text = selectedRow.Cells[2].Value?.ToString();
            }
        }
    }
}

