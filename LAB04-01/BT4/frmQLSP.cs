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
using LAB04_01.BT4.Models_BT4; // Thêm using directive cho namespace của Models

namespace LAB04_01.BT4
{
    public partial class frmQLSP : Form
    {
        // Sửa tên lớp Context thành "ContextBT4"
        private ContextBT4 context = new ContextBT4();
        // Biến cờ để kiểm soát việc kích hoạt sự kiện
        private bool isDateChangingByCode = false;

        public frmQLSP()
        {
            InitializeComponent();
        }

        private void frmQLSP_Load(object sender, EventArgs e)
        {
            // **SỬA LỖI:** Thiết lập thời gian mặc định là khoảng thời gian có dữ liệu trong database để kiểm tra.
            // Sau khi xác nhận chương trình chạy đúng, bạn có thể đổi các giá trị này lại thành DateTime.Now.
            dtpStartDate.Value = new DateTime(2019, 10, 1);
            dtpEndDate.Value = new DateTime(2019, 10, 4);

            // Tải dữ liệu ban đầu
            LoadInvoices();
        }

        private void LoadInvoices()
        {
            try
            {
                // Lấy ngày bắt đầu và kết thúc từ DateTimePicker
                DateTime startDate = dtpStartDate.Value.Date; // Lấy phần ngày, bỏ qua giờ
                DateTime endDate = dtpEndDate.Value.Date.AddDays(1).AddTicks(-1); // Lấy đến cuối ngày

                // Sử dụng LINQ để truy vấn dữ liệu từ CSDL
                var invoices = context.Invoice // Sửa tên DbSet thành Invoice (như trong ContextBT4.cs)
                    .Where(i => i.DeliveryDate >= startDate && i.DeliveryDate <= endDate)
                    .Select(i => new
                    {
                        InvoiceNo = i.InvoiceNo,
                        OrderDate = i.OrderDate,
                        DeliveryDate = i.DeliveryDate,
                        // Tính tổng tiền cho mỗi hóa đơn bằng cách nhân giá với số lượng
                        TotalAmount = i.Order.Sum(o => o.Price * o.Quantity) // Sửa tên collection thành Order (như trong Invoice.cs)
                    }).ToList();

                // Xóa dữ liệu cũ trong DataGridView
                dgvInvoices.Rows.Clear();

                // Nạp dữ liệu mới vào DataGridView
                int stt = 1; // Biến cho số thứ tự
                decimal grandTotal = 0; // Biến tính tổng cộng

                foreach (var invoice in invoices)
                {
                    int index = dgvInvoices.Rows.Add();
                    dgvInvoices.Rows[index].Cells["STT"].Value = stt++;
                    dgvInvoices.Rows[index].Cells["SoHD"].Value = invoice.InvoiceNo;
                    dgvInvoices.Rows[index].Cells["NgayDatHang"].Value = invoice.OrderDate.ToString("dd/MM/yyyy");
                    dgvInvoices.Rows[index].Cells["NgayGiaoHang"].Value = invoice.DeliveryDate.ToString("dd/MM/yyyy");
                    dgvInvoices.Rows[index].Cells["ThanhTien"].Value = invoice.TotalAmount;

                    grandTotal += invoice.TotalAmount; // TotalAmount không phải là nullable decimal
                }

                // Hiển thị tổng cộng
                txtTotalAmount.Text = grandTotal.ToString("N0"); // Định dạng số
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }

        // Sự kiện này được kích hoạt khi người dùng thay đổi ngày
        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            // Nếu sự thay đổi là do code (từ checkbox), thì bỏ qua
            if (isDateChangingByCode) return;

            // Nếu người dùng thay đổi ngày theo cách thủ công, bỏ dấu tích của checkbox
            if (chkViewAllInMonth.Checked)
            {
                chkViewAllInMonth.Checked = false;
            }

            // Đảm bảo ngày bắt đầu không lớn hơn ngày kết thúc
            if (dtpStartDate.Value > dtpEndDate.Value)
            {
                dtpEndDate.Value = dtpStartDate.Value;
            }

            LoadInvoices();
        }

        private void chkViewAllInMonth_CheckedChanged(object sender, EventArgs e)
        {
            // Chỉ xử lý logic khi người dùng check vào ô
            if (chkViewAllInMonth.Checked)
            {
                // Đặt cờ để dtpDate_ValueChanged biết rằng sự thay đổi này là do code
                isDateChangingByCode = true;

                DateTime selectedDate = dtpStartDate.Value;
                DateTime firstDayOfMonth = new DateTime(selectedDate.Year, selectedDate.Month, 1);
                DateTime lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);

                // Cập nhật giá trị. Thao tác này sẽ KHÔNG kích hoạt logic trong dtpDate_ValueChanged
                dtpStartDate.Value = firstDayOfMonth;
                dtpEndDate.Value = lastDayOfMonth;

                // Tắt cờ
                isDateChangingByCode = false;

                // Tải lại dữ liệu theo tháng đã chọn
                LoadInvoices();
            }
        }
    }
}

