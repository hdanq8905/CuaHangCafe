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
using System.IO;
using System.Xml.Linq;
using QuanLyCafe.BLL;
using QuanLyCafe.DAO;

namespace QuanLyCafe.GUI
{
    public partial class ProfileCashierUC : UserControl
    {
        //string fixPath = Path.GetFullPath(Path.Combine(Application.StartupPath, "..", "..", "Assets"));
        //private string fileImageOld = "";
        string Cashiers_Image = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Assets", "Cashiers_Image");
        CashiersDTO cashierDTO = new CashiersDTO();
        BLL.CashierInfoBLL cashierInfoBLL = new BLL.CashierInfoBLL();
        private int iD = Properties.Settings.Default.ID;
        ProfileCashierBLL profile = new ProfileCashierBLL();
        public ProfileCashierUC()
        {
            InitializeComponent();
            disPlay();
        }
        public void disPlay()
        {

            cashierDTO = cashierInfoBLL.showCashierInfo(iD);
            if (profile_username.Text != null)
            {
                profile_username.Text = cashierDTO.Username;
            }

            profile_email.Text = cashierDTO.Email;
            profile_fullname.Text = cashierDTO.Fullname;
            dateTimePicker1.Text = cashierDTO.BirthDate;
            string img = Path.Combine(Cashiers_Image, cashierDTO.Image);
            profile_imgView.ImageLocation = img;
        }

        private void btn_updateIn4_Click(object sender, EventArgs e)
        {

            string pass = profile_pass.Text;
            if(String.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Please enter your password to update information.",
               "Message",
               MessageBoxButtons.OK,
               MessageBoxIcon.Information);
            }
            else if (profile.checkPassProfile(iD, pass))
            {
                CashiersDTO cashiersDTO = new CashiersDTO();
                cashiersDTO.Fullname = profile_fullname.Text.Trim();
                cashiersDTO.Username = profile_username.Text.Trim();
                cashiersDTO.Email = profile_email.Text.Trim();
                cashiersDTO.BirthDate = dateTimePicker1.Value.ToString("yyyy-MM-dd");
                DateTime birthday1 = Convert.ToDateTime(cashiersDTO.BirthDate);
                DateTime today = DateTime.Today;

                int age = today.Year - birthday1.Year;

                if (birthday1 > today.AddYears(-age))
                    age--;

                if (age < 18)
                {
                    MessageBox.Show("User must be at least 18 years old.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                cashiersDTO.ID = this.iD;
                string path = Path.Combine(Cashiers_Image, profile_username.Text.Trim() + ".jpg");
                string fileImgView = Path.GetFileName(profile_imgView.ImageLocation);
                string fileImgProfile = Path.GetFileName(path);
                if (!Directory.Exists(Cashiers_Image))
                {
                    Directory.CreateDirectory(Cashiers_Image);
                }
                if (fileImgView != fileImgProfile)
                {
                    File.Copy(profile_imgView.ImageLocation, path, true);
                }
                cashiersDTO.Image = fileImgProfile;
                
                if (cashierInfoBLL.updateProfile(cashiersDTO))
                {
                    MessageBox.Show("Updated successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //disPlay();
                }
                else
                {
                    MessageBox.Show("Update failed!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }    
            }
            else
            {
                MessageBox.Show("Incorrect password.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Import_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files (*.png; *.jpg)|*.png; *.jpg";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string file = openFileDialog.FileName;
                profile_imgView.ImageLocation = file;
            }
        }

        private void btn_changePass_Click(object sender, EventArgs e)
        {
            ChangePasswordForm changePasswordForm = new ChangePasswordForm();
            changePasswordForm.ShowDialog();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            CashiersDTO cashiersDTO = new CashiersDTO();
            cashiersDTO.BirthDate = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            DateTime birthday1 = Convert.ToDateTime(cashiersDTO.BirthDate);
            DateTime today = DateTime.Today;

            int age = today.Year - birthday1.Year;

            if (birthday1 > today.AddYears(-age))
                age--;

            if (age < 18)
            {
                MessageBox.Show("User must be at least 18 years old.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
    }
}
