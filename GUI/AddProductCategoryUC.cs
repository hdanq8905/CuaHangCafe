using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyCafe.BLL;
using System.Threading;

namespace QuanLyCafe.GUI
{
    public partial class AddProductCategoryUC: UserControl
    {
        AddProductCategoryBLL addProductCategoryBLL = new AddProductCategoryBLL();
        public AddProductCategoryUC()
        {
            InitializeComponent();
            displayListCategory();

        }
        public bool emptyFields()
        {
            if (String.IsNullOrWhiteSpace(addProductCategory_name.Text))
            {
                return true;
            }
            return false;
        }

        public void displayListCategory()
        {
            dataGridView1.DataSource =   addProductCategoryBLL.getAllCategory();
            dataGridView1.Columns["Category_ID"].Visible = false;
        }

        public void clear()
        {
            addProductCategory_name.Text = "";
        }
        public event EventHandler CategoryAdded;
        private void addProductCategory_addBtn_Click(object sender, EventArgs e)
        {
            if (emptyFields())
            {
                MessageBox.Show("All fields are required to be filled", "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                string name = addProductCategory_name.Text.Trim();
                if (addProductCategoryBLL.insertCategory(name))
                {
                    MessageBox.Show("Added successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    displayListCategory();
                    clear();
                    CategoryAdded?.Invoke(this, EventArgs.Empty);
                }
                else
                {
                    MessageBox.Show("Add failed", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        int id = 0;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           if(e.RowIndex >= 0)
           {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                id = (int)row.Cells[0].Value;
                addProductCategory_name.Text = row.Cells[1].Value.ToString();
           }
        }
        private void addProductCategory_updateBtn_Click(object sender, EventArgs e)
        {
            if (emptyFields())
            {
                MessageBox.Show("All fields are required to be filled", "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                string name = addProductCategory_name.Text;
                DialogResult result = MessageBox.Show("Are you sure you want to Update Product Category: " + name + "?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    CategoriesDTO categoriesDTO = new CategoriesDTO
                    {
                        Category_ID = id,
                        Category_Name = name
                    };
                    if (addProductCategoryBLL.updateCategory(categoriesDTO))
                    {
                        MessageBox.Show("Updated successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        clear();
                        displayListCategory();

                        CategoryAdded?.Invoke(this, EventArgs.Empty);

                    }
                    else
                    {
                        MessageBox.Show("Update failed!", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void addProductCategory_deleteBtn_Click(object sender, EventArgs e)
        {
            if (emptyFields())
            {
                MessageBox.Show("All fields are required to be filled", "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                string name = addProductCategory_name.Text;
                DialogResult result = MessageBox.Show("Are you sure you want to Delete Product Category: " + name + "?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    if(addProductCategoryBLL.checkProductExist(id))
                    {
                        MessageBox.Show("This category already contains products and cannot be deleted!", "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        if (addProductCategoryBLL.deleteCategory(id))
                        {
                            MessageBox.Show("Deleted successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            clear();
                            displayListCategory();
                            CategoryAdded?.Invoke(this, EventArgs.Empty);

                        }
                        else
                        {
                            MessageBox.Show("Delete failed!", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void addProductCategory_clearBtn_Click(object sender, EventArgs e)
        {
            clear();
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
                displayListCategory();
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
                    dataGridView1.DataSource = addProductCategoryBLL.SearchCategoryFromDB(keyword);
                });
            }, null, 400, Timeout.Infinite); // Chỉ chạy 1 lần sau 400ms
        }
    }
}
