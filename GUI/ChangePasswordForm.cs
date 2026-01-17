using QuanLyCafe.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCafe
{
    public partial class ChangePasswordForm: Form
    {
        private int iD = Properties.Settings.Default.ID;
       
        ChangPasswordBLL changPasswordBLL = new ChangPasswordBLL();
        public ChangePasswordForm()
        {
            InitializeComponent();
        }

        public bool emptyFields()
        {
            if(String.IsNullOrWhiteSpace(changPass_oldPass.Text) || String.IsNullOrWhiteSpace(changPass_newPass.Text) || String.IsNullOrWhiteSpace(changPass_confirmPass.Text))
            {
                return true;
            }
            return false;
        }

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

        public bool checkPasswordMatch()
        {
            if(changPass_newPass.Text == changPass_confirmPass.Text)
            {
                return true;
            }
            return false;
        }

        private void btn_exitPass_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_savePass_Click(object sender, EventArgs e)
        {
            if (emptyFields())
            {
                MessageBox.Show("All fields are required to be filled.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                string oldPass = changPass_oldPass.Text;
                string newPass = changPass_newPass.Text;
                string confirmPass = changPass_confirmPass.Text;

                if (changPasswordBLL.checkPassProfile(iD,oldPass))
                {
                    if (newPass == oldPass)
                    {
                        MessageBox.Show("The new password cannot be the same as the old password.", "Duplicate Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (checkPasswordMatch())
                    {
                        if (IsValidPassword(newPass))
                        {
                            if (changPasswordBLL.updatePass(iD, newPass))
                            {
                                MessageBox.Show("Updated successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Update failed!", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                               MessageBox.Show("Password must be at least 6 characters and contain at least one uppercase letter, one lowercase letter, and one number.", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }

                    }
                    else
                    {
                        MessageBox.Show("New passwords do not match.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }    
                }
                else
                {
                    MessageBox.Show("The old password you entered is incorrect.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
