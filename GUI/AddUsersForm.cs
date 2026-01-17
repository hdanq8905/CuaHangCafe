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
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using QuanLyCafe.BLL;
using QuanLyCafe.DTO;
using System.Threading;

namespace QuanLyCafe
{
    public partial class AddUsersForm : UserControl
    {
        private int ID = 0;
        public AddUsersForm()
        {
            InitializeComponent();
            DisplayUser();
        }
        #region Method

        AddUserBLL addUser = new AddUserBLL();

        public bool IsValidPassword(string password)
        {
            if (password.Length < 6)
                return false;

            bool hasUpper = false, hasLower = false, hasDigit = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasUpper = true;
               
                else if (char.IsLower(c)) hasLower = true;
                else if (char.IsDigit(c)) hasDigit = true;
            }

            return hasUpper && hasLower && hasDigit;
        }

        void DisplayUser()
        {
            dataGridView1.DataSource = addUser.listUser();
            dataGridView1.Columns["id"].Visible = false;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["BirthDate"].Value != null && DateTime.TryParse(row.Cells["BirthDate"].Value.ToString(), out DateTime dob))
                {
                    row.Cells["BirthDate"].Value = dob.ToString("dd/MM/yyyy");
                }
            }
        }

        public bool emptyFields()
        {
            if (string.IsNullOrWhiteSpace(AddUsers_username.Text) || string.IsNullOrWhiteSpace(AddUsers_Pass.Text)
             || string.IsNullOrWhiteSpace(AddUsers_status.Text) || string.IsNullOrWhiteSpace(AddUsers_fullname.Text)
             || string.IsNullOrWhiteSpace(AddUsers_email.Text) || adminAddUsers_imgView.Image == null)
            {
                return true;
            }
            return false;
        }

        public void clear()
        {
            AddUsers_username.Text = "";
            AddUsers_Pass.Text = "";
            AddUsers_status.SelectedIndex = -1;
            AddUsers_email.Text = "";
            AddUsers_fullname.Text = "";
            adminAddUsers_imgView.Image = null;


        }


        #endregion


        #region Events
        private void adminAddUsers_importBtn_Click(object sender, EventArgs e)
        {
            try
            {

                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Filter = "Image Files (*.png; *.jpg)|*.png; *.jpg";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string path = dialog.FileName;
                    adminAddUsers_imgView.ImageLocation = path;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void adminAddUsers_addBtn_Click(object sender, EventArgs e)
        {
            if (emptyFields())
            {
                MessageBox.Show("All fields are required to be filled", "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                string username = AddUsers_username.Text.Trim();
                string email = AddUsers_email.Text.Trim();
                string pass = AddUsers_Pass.Text.Trim();
                if (addUser.checkUser(username))
                {
                    MessageBox.Show(username + " is already taken", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else if (addUser.checkEmail(email))
                {
                    MessageBox.Show("Email is already taken", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if(!IsValidPassword(pass))
                {
                    MessageBox.Show("Password must be at least 6 characters and contain at least one uppercase letter, one lowercase letter, and one number.", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }    
                else
                {

                    string fullname = AddUsers_fullname.Text.Trim();
                    string status = AddUsers_status.Text.Trim();
                    string birthday = dateTimePicker1.Value.ToString("yyyy-MM-dd");
                    DateTime birthday1 = Convert.ToDateTime(birthday);
                    DateTime today = DateTime.Today;

                    int age = today.Year - birthday1.Year;

                    // Trừ thêm 1 nếu chưa đến sinh nhật trong năm nay
                    if (birthday1 > today.AddYears(-age))
                        age--;

                    if (age < 18)
                    {
                        MessageBox.Show("User must be at least 18 years old.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    string Cashiers_Image = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Assets", "Cashiers_Image");
                    string path = Path.Combine(Cashiers_Image, username + ".jpg");
                    string fileImgProfile = Path.GetFileName(path);
                    string fileImgView = Path.GetFileName(adminAddUsers_imgView.ImageLocation);
                    //string diretoryFolder = Path.GetFullPath(Path.Combine(Application.StartupPath, "..", "..", "Assets", "Cashiers_Image"));
                    //string save = Path.Combine(diretoryFolder, fileName);
                    //if (File.Exists(save))
                    //{
                    //    int count = 1;
                    //    string fileExtension = Path.GetExtension(fileName);
                    //    string fileNanmeWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
                    //    do
                    //    {
                    //        fileName = $"{fileNanmeWithoutExtension}_{count}{fileExtension}";
                    //        save = Path.Combine(diretoryFolder, fileName);
                    //        count++;
                    //    } while (File.Exists(save));
                    //}
                    if (!Directory.Exists(Cashiers_Image))
                    {
                        Directory.CreateDirectory(Cashiers_Image);
                    }
                    CashiersDTO cashiersDTO = new CashiersDTO
                    {
                        Username = username,
                        Email = email,
                        Password = pass,
                        Fullname = fullname,
                        Status = status,
                        BirthDate = birthday,
                        Image = fileImgProfile
                    };

                    if (addUser.insertUser(cashiersDTO))
                    {
                        File.Copy(adminAddUsers_imgView.ImageLocation, path, true);
                        MessageBox.Show("Added successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DisplayUser();
                        clear();
                    }
                    else
                    {
                        MessageBox.Show("Add failed", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
            }

        }

        private void AddUsers_updateBtn_Click(object sender, EventArgs e)
        {
            if (emptyFields())
            {
                MessageBox.Show("All fields are required to be filled", "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                string username = AddUsers_username.Text.Trim();

                DialogResult result = MessageBox.Show("Are you sure you want to Update Username: " + username + "?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    string email = AddUsers_email.Text.Trim();
                    string pass = AddUsers_Pass.Text.Trim();
                    if (addUser.checkUserForUpdate(username, ID))
                    {
                        MessageBox.Show(username + " is already taken", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                    else if (addUser.checkEmailForUpdate(email, ID))
                    {
                        MessageBox.Show("Email is already taken", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else if (!IsValidPassword(pass))
                    {
                        MessageBox.Show("Password must be at least 6 characters and contain at least one uppercase letter, one lowercase letter, and one number.", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        string fullname = AddUsers_fullname.Text.Trim();
                        string status = AddUsers_status.Text.Trim();
                        string birthday = dateTimePicker1.Value.ToString("yyyy-MM-dd");

                        DateTime birthday1 = Convert.ToDateTime(birthday);
                        DateTime today = DateTime.Today;

                        int age = today.Year - birthday1.Year;

                        // Trừ thêm 1 nếu chưa đến sinh nhật trong năm nay
                        if (birthday1 > today.AddYears(-age))
                            age--;

                        if (age < 18)
                        {
                            MessageBox.Show("User must be at least 18 years old.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        string Cashiers_Image = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Assets", "Cashiers_Image");
                        string path = Path.Combine(Cashiers_Image, username + ".jpg");
                        string fileImgProfile = Path.GetFileName(path);
                        string fileImgView = Path.GetFileName(adminAddUsers_imgView.ImageLocation);
                        if (!Directory.Exists(Cashiers_Image))
                        {
                            Directory.CreateDirectory(Cashiers_Image);
                        }
                        CashiersDTO cashiers = new CashiersDTO
                        {
                            Username = username,
                            Password = pass,
                            Fullname = fullname,
                            Status = status,
                            BirthDate = birthday,
                            Email = email,
                            Image = fileImgProfile,
                            ID = ID
                        };

                        if (addUser.updateUser(cashiers))
                        {
                            if (fileImgView != fileImgProfile)
                            {
                                File.Copy(adminAddUsers_imgView.ImageLocation, path, true);
                            }
                            MessageBox.Show("Updated successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            clear();
                            DisplayUser();
                        }
                        else
                        {
                            MessageBox.Show("Update failed!", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }


                    }
                }
            }
        }
        private void AddUsers_clearBtn_Click(object sender, EventArgs e)
        {
            clear();
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                string usern = row.Cells[0].Value.ToString();
                AddUsers_username.Text = row.Cells[1].Value.ToString();
                AddUsers_Pass.Text = row.Cells[2].Value.ToString();
                AddUsers_email.Text = row.Cells[3].Value.ToString();
                AddUsers_fullname.Text = row.Cells[4].Value.ToString();
                AddUsers_status.Text = row.Cells[6].Value.ToString();
                dateTimePicker1.Value = Convert.ToDateTime(row.Cells[7].Value);


                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Assets", "Cashiers_Image", row.Cells[8].Value.ToString());
                if (File.Exists(path))
                {
                    adminAddUsers_imgView.ImageLocation = path;
                }
                else
                {
                    adminAddUsers_imgView.ImageLocation = Path.Combine(Path.GetFullPath(Path.Combine(Application.StartupPath, "..", "..", "Assets")), "Cafe_2.png");
                }
                ID = (int)row.Cells[0].Value;
            }
        }

        private void AddUsers_deleteBtn_Click(object sender, EventArgs e)
        {
            if (emptyFields())
            {
                MessageBox.Show("All fields are required to be filled", "Warning Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                string username = AddUsers_username.Text.Trim();
                DialogResult result = MessageBox.Show("Are you sure you want to Delete Username: " + username + "?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (addUser.deleteUser(ID))
                    {

                        MessageBox.Show("Deleted successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DisplayUser();
                        clear();
                    }
                    else
                    {
                        MessageBox.Show("Delete failed", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

            }
        }


        #endregion
        private System.Threading.Timer _searchTimer;
        private string _lastKeyword = string.Empty;
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string keyword = AddUsers_search.Text.Trim();

            // Nếu từ khóa trống -> load lại dữ liệu gốc ngay lập tức
            if (string.IsNullOrEmpty(keyword))
            {
                _searchTimer?.Dispose(); // Hủy timer nếu có
                DisplayUser();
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
                    dataGridView1.DataSource = addUser.SearchUsersFromDB(keyword);
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.Cells["BirthDate"].Value != null && DateTime.TryParse(row.Cells["BirthDate"].Value.ToString(), out DateTime dob))
                        {
                            row.Cells["BirthDate"].Value = dob.ToString("dd/MM/yyyy");
                        }
                    }
                });
            }, null, 400, Timeout.Infinite); // Chỉ chạy 1 lần sau 300ms
        }
    }
}
