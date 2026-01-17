using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using QuanLyCafe.DAO;
using QuanLyCafe.DTO;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using System.IO;
using QuanLyCafe.BLL;
using System.Drawing.Drawing2D;
using System.Threading;

namespace QuanLyCafe
{
    public partial class AddProductForm : UserControl
    {
        AddProductBLL addProduct = new AddProductBLL();
        public AddProductForm()
        {
            InitializeComponent();
            loadType();
            displayListProduct();
        }

        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }
            displayListProduct();
        }
        #region Method

        public bool emptyFields()
        {
            if (string.IsNullOrWhiteSpace(adminAddProducts_name.Text) || string.IsNullOrWhiteSpace(adminAddProducts_type.Text)
                || string.IsNullOrWhiteSpace(adminAddProducts_stock.Text) || string.IsNullOrWhiteSpace(adminAddProducts_status.Text)
                || string.IsNullOrWhiteSpace(adminAddProducts_price.Text) || adminAddProducts_imgView.Image == null)
            {
                return true;
            }
            return false;
        }

        public void displayListProduct()
        {
            dataGridView1.DataSource = addProduct.getListProduct();
            dataGridView1.Columns["Category_id"].Visible = false;
            dataGridView1.Columns["Product_id"].Visible = false;
            dataGridView1.Columns["Name_Category"].HeaderText = "Type";
        }

        void clear()
        {
            adminAddProducts_name.Text = "";
            adminAddProducts_stock.Text = "";
            adminAddProducts_price.Text = "";
            adminAddProducts_Description.Text = "";
            adminAddProducts_status.SelectedIndex = -1;
            adminAddProducts_type.SelectedIndex = -1;
            adminAddProducts_imgView.Image = null;
           
        }

        public void loadType()
        {
            List<CategoriesDTO> list = addProduct.getCategories();
            //adminAddProducts_type.Items.Clear();
            //list.Insert(list.Count, new CategoriesDTO { Category_ID = -1, Category_Name = "Other" });
            adminAddProducts_type.DataSource = null;
            adminAddProducts_type.DataSource = list;
            adminAddProducts_type.DisplayMember = "Category_Name";
            adminAddProducts_type.ValueMember = "Category_ID";
            adminAddProducts_type.SelectedIndex = -1;

        }
        #endregion


        #region Events


        private void adminAddProducts_importBtn_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Filter = "Files Image (*.png;*.jpg)|*.png;*.jpg";
                string path = "";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    path = dialog.FileName;
                    adminAddProducts_imgView.ImageLocation = path;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void adminAddProducts_addBtn_Click(object sender, EventArgs e)
        {
            if (emptyFields())
            {
                MessageBox.Show("All fields are required to be filled.", "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                string name = adminAddProducts_name.Text.Trim();
                int stock = Convert.ToInt32(adminAddProducts_stock.Text);
                float price = (float)Convert.ToDouble(adminAddProducts_price.Text);
                int type = (int)adminAddProducts_type.SelectedValue;
                string des = adminAddProducts_Description.Text;
                string status = adminAddProducts_status.SelectedItem.ToString();
                string Products_Image = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Assets", "Products_Image");
                string path = Path.Combine(Products_Image, name + ".jpg");
                string fileImgView = Path.GetFileName(adminAddProducts_imgView.ImageLocation);
                string fileImgProfile = Path.GetFileName(path);
                if (!Directory.Exists(Products_Image))
                {
                    Directory.CreateDirectory(Products_Image);
                }


                ProductsDTO productsDTO = new ProductsDTO
                {
                    ProductName = name,
                    Stock = stock,
                    Price = price,
                    Category_id = type,
                    Image = fileImgProfile,
                    Status = status,
                    DesCription = des
                };
                if (addProduct.insertProduct(productsDTO))
                {
                    if (fileImgView != fileImgProfile)
                    {
                        File.Copy(adminAddProducts_imgView.ImageLocation, path, true);
                    }
                    MessageBox.Show("Added successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    clear();
                    displayListProduct();
                }
                else
                {
                    MessageBox.Show("Add failed", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }


        }

       


        private int id = 0;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                string name = row.Cells[0].Value.ToString();
                adminAddProducts_name.Text = row.Cells[1].Value.ToString();
                adminAddProducts_stock.Text = row.Cells[2].Value.ToString();
                adminAddProducts_price.Text = row.Cells[3].Value.ToString();
                adminAddProducts_type.Text = row.Cells[4].Value.ToString();
                adminAddProducts_Description.Text = row.Cells[5].Value.ToString();
                adminAddProducts_status.Text = row.Cells[6].Value.ToString();




                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Assets", "Products_Image", row.Cells[7].Value.ToString());
                if (File.Exists(path))
                {
                    adminAddProducts_imgView.ImageLocation = path;
                }
                else
                {
                    adminAddProducts_imgView.ImageLocation = null;

                }

                id = (int)row.Cells[0].Value;

            }
        }

        private void adminAddProducts_updateBtn_Click(object sender, EventArgs e)
        {
            if (emptyFields())
            {
                MessageBox.Show("All fields are required to be filled.", "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {

                string name = adminAddProducts_name.Text;
                DialogResult result = MessageBox.Show("Are you sure you want to Update Username: " + name + "?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    

                    
                    string status = adminAddProducts_status.SelectedItem.ToString();
                    int stock = Convert.ToInt32(adminAddProducts_stock.Text);
                    int type = (int)adminAddProducts_type.SelectedValue;
                    string des = adminAddProducts_Description.Text;
                    float price = (float)Convert.ToDouble(adminAddProducts_price.Text);
                    string Products_Image = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Assets", "Products_Image");
                    string path = Path.Combine(Products_Image, name + ".jpg");
                    string fileImgView = Path.GetFileName(adminAddProducts_imgView.ImageLocation);
                    string fileImgProfile = Path.GetFileName(path);
                    if (!Directory.Exists(Products_Image))
                    {
                        Directory.CreateDirectory(Products_Image);
                    }

                    ProductsDTO productsDTO = new ProductsDTO
                    {
                        Product_ID = id,
                        ProductName = name,
                        Stock = stock,
                        Price = price,
                        Category_id = type,
                        Image = fileImgProfile,
                        Status = status,
                        DesCription = des

                    };
                    if (addProduct.updateProduct(productsDTO))
                    {
                        if (fileImgView != fileImgProfile)
                        {
                            File.Copy(adminAddProducts_imgView.ImageLocation, path, true);
                        }
                        MessageBox.Show("Updated successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        clear();
                        displayListProduct();
                    }
                    else
                    {
                        MessageBox.Show("Update failed!", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void adminAddProducts_deleteBtn_Click(object sender, EventArgs e)
        {
            if (emptyFields())
            {
                MessageBox.Show("All fields are required to be filled.", "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {

                string name = adminAddProducts_name.Text;
                DialogResult result = MessageBox.Show("Are you sure you want to Delete Username: " + name + "?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    if (addProduct.deleteProduct(id))
                    {

                        MessageBox.Show("Deleted successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        clear();
                        displayListProduct();
                    }
                    else
                    {
                        MessageBox.Show("Delete failed!", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void adminAddProducts_clearBtn_Click(object sender, EventArgs e)
        {
            clear();
        }



        #endregion
        private System.Threading.Timer _searchTimer;
        private string _lastKeyword = string.Empty;
        private void AddUsers_search_TextChanged(object sender, EventArgs e)
        {
            
       
            string keyword = adminAddProducts_search.Text.Trim();

            // Nếu từ khóa trống -> load lại dữ liệu gốc ngay lập tức
            if (string.IsNullOrEmpty(keyword))
            {
                _searchTimer?.Dispose(); // Hủy timer nếu có
                displayListProduct();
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
                    dataGridView1.DataSource = addProduct.SearchProductsFromDB(keyword);
                });
            }, null, 400, Timeout.Infinite); // Chỉ chạy 1 lần sau 400ms
        }
    }
}
