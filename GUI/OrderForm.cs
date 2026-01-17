using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyCafe.DTO;
using QuanLyCafe.BLL;
using QuanLyCafe.DAO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.IO;
using QuanLyCafe.GUI;
using DrawingAlignment = System.Drawing.ContentAlignment;
using VisualStylesAlignment = System.Windows.Forms.VisualStyles.ContentAlignment;
using System.Xml.Linq;
using System.Threading;

namespace QuanLyCafe
{
    public  partial class OrderForm: UserControl
    {
        public OrderFormBLL orderBLL=new OrderFormBLL();
        //Dung quan ly panle anh xa den product
        private Dictionary<Panel, ProductsDTO> pr = new Dictionary<Panel, ProductsDTO>();
        public Panel clickPanel;
        //gia trong oder
        public Label labelGia;
        //public NumericUpDown numericUpDown;
        //gia duoc su dung nhieu nen khai bao dung cho tien
        private float  gia = 0;
        private int? IDCategory = null;
        //CategoryBLL
        CategoriesBLL CategoriesBLL=new CategoriesBLL();
        public OrderForm()
        {
            InitializeComponent();
            panel_Products.Controls.Clear();
            loaiSanPham();
            displayPanel();
        }
        public void loaiSanPham()
        {
            List<CategoriesDTO>list= CategoriesBLL.getCategories();
            cashierOrderForm_type.Items.Clear();
            list.Insert(0, new CategoriesDTO { Category_ID = -1, Category_Name = "All Categories" });
            cashierOrderForm_type.DataSource = list;
            cashierOrderForm_type.DisplayMember = "Category_Name";
            cashierOrderForm_type.ValueMember = "Category_ID";
            cashierOrderForm_type.SelectedIndexChanged += CategorySelectedChange;

        }
        public void CategorySelectedChange(object sender, EventArgs e)
        {
            if (cashierOrderForm_type.SelectedValue == null ||
                cashierOrderForm_type.SelectedValue.ToString() == "-1")
            {   
                IDCategory = null;  
            }
            else
            { 
                IDCategory = Convert.ToInt32(cashierOrderForm_type.SelectedValue);
            }
            string keyword = cashierOrderForm_search.Text.Trim();
            if (!string.IsNullOrEmpty(keyword))
            {
                _searchTimer?.Dispose(); // Hủy timer nếu có
                displaySearch(keyword, IDCategory);
            }
            else
            {
                displayPanel(IDCategory);
            }

        }

        //them cac san pham vao trong panel
        public void displayPanel(int? IDCategory =null)
        {
            panel_Products.Controls.Clear();
            List<ProductsDTO> listGetAll = orderBLL.getAllProducts();
            if (IDCategory != null)
            {
                listGetAll = orderBLL.getAllProducts(IDCategory);
            }
            panel_Products.AutoScroll = true;


            int maxWidth = panel_Products.Width; // Chiều rộng tối đa
            int productWidth = 100, productHeight = 150; // Kích thước mỗi sản phẩm
            foreach (ProductsDTO product in listGetAll)
            {
                // Tạo panel chứa từng sản phẩm
                Panel panel = new Panel
                {
                    Size = new Size(productWidth, productHeight),
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(8),
                    Cursor = Cursors.Hand, // Biểu tượng chuột khi hover
                    Tag = product
                };

                pr[panel] = product; // Lưu vào Dictionary

                // Label hiển thị tên sản phẩm
                Label label_Name = new Label
                {
                    Text = product.ProductName,
                    AutoSize = false,
                    Size = new Size(100, 25),
                    Location = new Point(0, 80),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Cursor = Cursors.Hand
                };

                // Label hiển thị giá tiền
                Label label_Gia = new Label
                {
                    Text = $"{product.Price}$",
                    AutoSize = false,
                    Size = new Size(100, 25),
                    Location = new Point(0, 110),
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.Green,
                    Font = new Font("Arial", 10, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };

                // PictureBox hiển thị ảnh sản phẩm
                PictureBox pictureBox = new PictureBox
                {
                    Size = new Size(100, 80),
                    Location = new Point(0, 0),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Cursor = Cursors.Hand
                };
                string imageFolder = Path.GetFullPath( Path.Combine(Application.StartupPath, "..", "..", "Assets", "Products_Image"));
                string image = Path.Combine(imageFolder, product.Image);

                if (File.Exists(image))
                {
                    pictureBox.ImageLocation = image;
                }
                else
                {
                    pictureBox.ImageLocation = Path.Combine(imageFolder,"Cafe_2.png");
                }

                // Thêm vào Panel sản phẩm
                panel.Controls.Add(pictureBox);
                panel.Controls.Add(label_Name);
                panel.Controls.Add(label_Gia);
                panel_Products.Controls.Add(panel);

                // Thêm sự kiện Click cho tất cả thành phần
                panel.Click += Product_Click;
                pictureBox.Click += Product_Click;
                label_Name.Click += Product_Click;
                label_Gia.Click += Product_Click;
            }
        }

        public void displaySearch(string keyword, int? IDCategory = null)
        {
            panel_Products.Controls.Clear();
            List<ProductsDTO> listGetAll = orderBLL.SearchProductsAvaiFromDB(keyword);
            if (IDCategory != null)
            {
                listGetAll = orderBLL.SearchProductsAvaiFromDB(keyword,IDCategory);
            }
            panel_Products.AutoScroll = true;


            int maxWidth = panel_Products.Width; // Chiều rộng tối đa
            int productWidth = 100, productHeight = 150; // Kích thước mỗi sản phẩm
            foreach (ProductsDTO product in listGetAll)
            {
                // Tạo panel chứa từng sản phẩm
                Panel panel = new Panel
                {
                    Size = new Size(productWidth, productHeight),
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(8),
                    Cursor = Cursors.Hand, // Biểu tượng chuột khi hover
                    Tag = product
                };

                pr[panel] = product; // Lưu vào Dictionary

                // Label hiển thị tên sản phẩm
                Label label_Name = new Label
                {
                    Text = product.ProductName,
                    AutoSize = false,
                    Size = new Size(100, 25),
                    Location = new Point(0, 80),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Cursor = Cursors.Hand
                };

                // Label hiển thị giá tiền
                Label label_Gia = new Label
                {
                    Text = $"{product.Price}$",
                    AutoSize = false,
                    Size = new Size(100, 25),
                    Location = new Point(0, 110),
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.Green,
                    Font = new Font("Arial", 10, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };

                // PictureBox hiển thị ảnh sản phẩm
                PictureBox pictureBox = new PictureBox
                {
                    Size = new Size(100, 80),
                    Location = new Point(0, 0),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Cursor = Cursors.Hand
                };
                string imageFolder = Path.GetFullPath(Path.Combine(Application.StartupPath, "..", "..", "Assets", "Products_Image"));
                string image = Path.Combine(imageFolder, product.Image);

                if (File.Exists(image))
                {
                    pictureBox.ImageLocation = image;
                }
                else
                {
                    pictureBox.ImageLocation = Path.Combine(imageFolder, "Cafe_2.png");
                }

                // Thêm vào Panel sản phẩm
                panel.Controls.Add(pictureBox);
                panel.Controls.Add(label_Name);
                panel.Controls.Add(label_Gia);
                panel_Products.Controls.Add(panel);

                // Thêm sự kiện Click cho tất cả thành phần
                panel.Click += Product_Click;
                pictureBox.Click += Product_Click;
                label_Name.Click += Product_Click;
                label_Gia.Click += Product_Click;
            }
        }

        // Xử lý khi Click vào sản phẩm
        public void Product_Click(object sender, EventArgs e)
        {
            Control clickedControl = sender as Control;

            // Tìm Panel chứa sản phẩm 
            // vd khi nguoi dung bam vao anh thi no se lui lai tim panel cha va panel do duoc luu vao Directory
            //cho den khi no la panel
            while (clickedControl != null && !(clickedControl is Panel))
            {
                clickedControl = clickedControl.Parent;
            }
            if (clickedControl is Panel panel)
            {
                ProductsDTO product = pr[panel];
                label_NameProduct.Text = product.ProductName;
                cashierOrderForm_quantily.Value = 1;
                cashierOrderForm_price.Text = product.Price.ToString();
                this.gia=float.Parse(product.Price.ToString());
                this.clickPanel=PanelExtensions.Clone(panel);
                pr[this.clickPanel] = pr[panel];
                cashierOrderForm_quantily.Maximum =  pr[this.clickPanel].Stock;
                cashierOrderForm_addBtn_Click(sender, e);
            }
            
        }

        //click delete
        public void PanelClickDelet(object sender, EventArgs e, Panel panelParent)
        {
            Control clickedControl = sender as Control;
            while (clickedControl != null && !(clickedControl is Panel))
            {
                clickedControl = clickedControl.Parent;
            }

            // Kiểm tra xem Panel có tồn tại trong panelParent không, rồi mới xóa
            if (clickedControl is Panel panel && panelParent.Controls.Contains(panel))
            {
                panelParent.Controls.Remove(panel);
                updateDisplay(panelParent); 
            }
        }

        public void updateDisplay(Panel panelParent)
        {
            if (panelParent.Controls.Count > 0)
            {
                int x = 5;
                int heighPanel = 80;
                int y = 5; 
                foreach (Control control in panelParent.Controls)
                {
                    if (control is Panel panel)
                    {
                        panel.Location = new Point(x, y);
                        y += heighPanel; 
                    }
                }
            }
        }



       
        private void numericUpDownOrder_ValueChanged(object sender, EventArgs e)
        {
            NumericUpDown numUpDown = sender as NumericUpDown;
            if (numUpDown != null)
            {
                Panel parentPanel = numUpDown.Parent as Panel;
                if (parentPanel!=null)
                {
                    ProductsDTO products = parentPanel.Tag as ProductsDTO;
                    float newGia = products.Price;
                    Label newLabel=parentPanel.Controls.OfType<Label>().FirstOrDefault(lbl=>lbl.Name=="labelGia" );
                    if (newLabel != null)
                    {
                        newLabel.Text =((float)numUpDown.Value*newGia)+"$".ToString();
                        //MessageBox.Show(numUpDown.Value.ToString());
                    }
                }
            }

            if (panel_Order.Controls.Count > 0)
            {
                float a = 0;
                List<Dictionary<string, object>> list = orderBLL.getOrderPanel(panel_Order);
                foreach (Dictionary<string, object> pair in list)
                {
                    if (pair.ContainsKey("Price") && pair["Price"] is float price)
                    {
                        a += price;
                    }
                    else
                    {
                        MessageBox.Show("no");
                    }
                }

                cashierOrderForm_orderPrice.Text = a.ToString();
            }
        }


        //
        private void cashierOrderForm_quantily_ValueChanged(object sender, EventArgs e)
        {
            cashierOrderForm_price.Text=(gia*(float)cashierOrderForm_quantily.Value).ToString();
        }



        public Panel checkProduct(string name, Panel oldPanel)
        {
            foreach (Panel panel in oldPanel.Controls)
            {
                Label label = panel.Controls.OfType<Label>().FirstOrDefault();
                if (label != null && label.Text == name)
                {
                    return panel;
                }
            }
            return null;
        }

        private void cashierOrderForm_addBtn_Click(object sender, EventArgs e)
        {
            string productName = label_NameProduct.Text;
            decimal quantity = cashierOrderForm_quantily.Value;
            Panel existingPanel = checkProduct(productName, panel_Order);
            if (existingPanel != null) // Nếu sản phẩm đã tồn tại
            {
                NumericUpDown numericUp = existingPanel.Controls.OfType<NumericUpDown>().FirstOrDefault();
                Label labelGia1 = existingPanel.Controls.OfType<Label>().FirstOrDefault(lbl => lbl.Name == "labelGia");

                if (numericUp != null)
                {
                    ProductsDTO productsDTO = existingPanel.Tag as ProductsDTO;
                    decimal newQuantity = numericUp.Value + quantity;

                    if (newQuantity > numericUp.Maximum)
                    {
                        MessageBox.Show("The entered quantity exceeds current inventory levels.","Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    numericUp.Value = newQuantity; // Tăng số lượng an toàn
                    float totalPrice = (float)productsDTO.Price * (float)numericUp.Value;
                    labelGia1.Text = totalPrice+"$".ToString();
                }
            }
            else
            {
                if (this.clickPanel == null)
                {
                    MessageBox.Show("Please select a product", "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ProductsDTO productsDTO = pr[this.clickPanel];
                panel_Order.AutoScroll = true;

                Panel panel = this.clickPanel;
                panel.Size = new Size(250, 70);
                panel.Margin = new Padding(0, 0, 0, 10);
                panel.BorderStyle = BorderStyle.FixedSingle;
                panel.Tag = productsDTO;

                //panel.Click += Product_Click;


                Label label = new Label
                {
                    Text = productName,
                    Location = new Point(45, 5),
                };

                this.labelGia = new Label
                {
                    Name= "labelGia",
                    Text = pr[clickPanel].Price.ToString() +"$",
                    Location = new Point(180, 5),
                };

                NumericUpDown numericUpDown = new NumericUpDown
                {
                    Value = quantity,
                    Location = new Point(185, 20),
                    Size = new Size(35, 20),
                    Minimum = 1,
                    Maximum = pr[clickPanel].Stock
                };
                numericUpDown.ValueChanged += numericUpDownOrder_ValueChanged;
                Button button = new Button
                {
                    Name = "btn_Xoa",
                    Location = new Point(175,40),
                    Text="Delete",
                    Size=new Size(70,30),
                    BackColor = Color.Red,
                    
                };
                //xoa san pham order
                button.Click += (s, E) => PanelClickDelet(s, E, panel_Order);


                PictureBox pictureBox = panel.Controls.OfType<PictureBox>().FirstOrDefault();
                pictureBox.Size = new Size(45, 40);
                pictureBox.Location = new Point(0, 0);
                panel.Controls.Add(label);
                panel.Controls.Add(pictureBox);
                panel.Controls.Add(numericUpDown);

                panel.Controls.Add(labelGia);
                panel.Controls.Add(button);
                panel_Order.Controls.Add(panel);
            }
            if (panel_Order.Controls.Count > 0)
            {
                float a = 0;
                List<Dictionary<string, object>> list = orderBLL.getOrderPanel(panel_Order);
                foreach (Dictionary<string, object> pair in list)
                {
                    if (pair.ContainsKey("Price") && pair["Price"] is float price)
                    {
                        a += price;
                    }
                    else
                    {
                        MessageBox.Show("No");
                    }
                }
                cashierOrderForm_orderPrice.Text = a.ToString();
            }
               
        }
        private void cashierOrderForm_payBtn_Click(object sender, EventArgs e)
        {
            if (orderBLL.checkSoLuong(panel_Order)==0)
            {
                MessageBox.Show("Please select a product.", "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            CustomersDTO customersDTO = new CustomersDTO
            {
                FullName = cashierOrderForm_nameCus.Text,
                Email = cashierOrderForm_email.Text,
                Phone = cashierOrderForm_phone.Text,
                Address = cashierOrderForm_address.Text,
                TotalSpend = float.Parse(cashierOrderForm_orderPrice.Text),
            };
            //them customer
            int ID_insert_Customer = orderBLL.insertCustomter(customersDTO);

            List<Dictionary<string, object>> listOrder = orderBLL.getOrderPanel(panel_Order);
            float price = 0;
            OrdersDTO orders = new OrdersDTO
            {
                Total_Price = price,
                Status = 1,
                Customer_ID = ID_insert_Customer,
                Cashier_ID = (int)Properties.Settings.Default.ID,
                Date_Create = DateTime.Now.Date
            };
            int ID_insertOrder = orderBLL.insertOrder(orders);
            orders.OrderID = ID_insertOrder;
            List<OrdersDetailDTO> ordersDetail=new List<OrdersDetailDTO>();
            List<ProductsDTO> products = new List<ProductsDTO>();
            foreach (Dictionary<string, object> pair in listOrder)
            {
                int quantity = Convert.ToInt32(pair["quantity"]);
                var product = pair["product"] as ProductsDTO;
                orders.Total_Price += (float)pair["Price"];
                OrdersDetailDTO ordersDetailDTO = new OrdersDetailDTO
                {
                    Order_ID = orders.OrderID,
                    Product_ID=product.Product_ID,
                    Quantity = quantity,  // Ép kiểu từ decimal về int
                    Unit = (float)pair["Price"]
                };
                bool n= orderBLL.insertOrderDetails(ordersDetailDTO);
                ordersDetail.Add(ordersDetailDTO);
                products.Add(product);

                product.Stock -= quantity;
                if (product.Stock <= 0)
                {
                    product.Status = "Unavailable"; // Hết hàng
                }
                orderBLL.updateProductStockAndStatus(product);
                displayPanel();
            }
            bool updated = orderBLL.updateOrder(orders);
            if (updated)
            {
                report report = new report();
                report.xuatHoaDon(orders, ordersDetail, products);
                report.ShowDialog();
                deleteAll(panel_Order,sender,e);
            }
        }


        public void buttonClick(object sender, EventArgs e)
        {
            Control control = sender as Control;
            if (control != null)
            {
                while(!(control is Panel))
                {
                    control = control.Parent as Control;
                }
                this.Controls.Remove(control);
                deleteAll(panel_Order, sender, e);
            }
        }

        private void cashierOrderForm_clearBtn_Click(object sender, EventArgs e)
        {
            label_NameProduct.Text = "";
            cashierOrderForm_price.Text = "";
            cashierOrderForm_quantily.Value = 0;
            cashierOrderForm_nameCus.Text = "";
            cashierOrderForm_phone.Text = "";
            cashierOrderForm_email.Text = "";
            cashierOrderForm_address.Text = "";
        }
        //sau khi dat hang thi xoa het san pham tren order
        public void deleteAll(Panel panelOrder, object sender, EventArgs e)
        {
            panelOrder.Controls.Clear();
            cashierOrderForm_clearBtn_Click(sender, e);
        }

        private System.Threading.Timer _searchTimer;
        private string _lastKeyword = string.Empty;
        private void cashierOrderForm_search_TextChanged(object sender, EventArgs e)
        {
            if (cashierOrderForm_type.SelectedValue == null ||
                cashierOrderForm_type.SelectedValue.ToString() == "-1")
            {
                IDCategory = null;
            }
            else
            {
                IDCategory = Convert.ToInt32(cashierOrderForm_type.SelectedValue);
            }
            string keyword = cashierOrderForm_search.Text.Trim();

            // Nếu từ khóa trống -> load lại dữ liệu gốc ngay lập tức
            if (string.IsNullOrEmpty(keyword))
            {
                _searchTimer?.Dispose(); // Hủy timer nếu có
                displayPanel(IDCategory);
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
                    displaySearch(keyword, IDCategory);
                });
            }, null, 400, Timeout.Infinite); // Chỉ chạy 1 lần sau 400ms
        }
    }
}
