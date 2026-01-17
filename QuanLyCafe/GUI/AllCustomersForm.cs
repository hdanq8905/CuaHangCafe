using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyCafe.DAO;
using QuanLyCafe.BLL;
using System.Threading;

namespace QuanLyCafe
{
    public partial class AllCustomersForm: UserControl
    {
        AllCustomersBLL allCus = new AllCustomersBLL();
        public AllCustomersForm()
        {
            InitializeComponent();
            displayAllCus();
        }

        #region Method
        void displayAllCus()
        {
            allCustomers_dataTable.DataSource =  allCus.getAllCus();
            allCustomers_dataTable.Columns["Customer_ID"].Visible = false;
        }
        #endregion

       

        private void allCustomers_dataTable_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int id = (int)allCustomers_dataTable.Rows[e.RowIndex].Cells[0].Value;

                string name = allCustomers_dataTable.Rows[e.RowIndex].Cells[1].Value.ToString();
                CustomerOrdersForm orderForm = new CustomerOrdersForm(id,name);
                orderForm.ShowDialog();

            }
        }


        private System.Threading.Timer _searchTimer;
        private string _lastKeyword = string.Empty;
        private void allCustomers_search_TextChanged(object sender, EventArgs e)
        {
            string keyword = allCustomers_search.Text.Trim();

            // Nếu từ khóa trống -> load lại dữ liệu gốc ngay lập tức
            if (string.IsNullOrEmpty(keyword))
            {
                _searchTimer?.Dispose(); // Hủy timer nếu có
                displayAllCus();
                return;
            }

            if (keyword == _lastKeyword) return;

            _lastKeyword = keyword; // Lưu lại từ khóa

            // Hủy timer cũ nếu có
            _searchTimer?.Dispose();

            // Tạo timer mới (sau 300ms không gõ mới thực hiện tìm kiếm)
            _searchTimer = new System.Threading.Timer(_ =>
            {
                this.Invoke((MethodInvoker)delegate
                {
                    allCustomers_dataTable.DataSource = allCus.SearchCustomerFromDB(keyword);
                });
            }, null, 400, Timeout.Infinite); // Chỉ chạy 1 lần sau 400ms
        }
    }
}
