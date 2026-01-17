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
using QuanLyCafe.GUI;

namespace QuanLyCafe
{
    public partial class DashboardForm: UserControl
    {
        public DashboardForm()
        {
           InitializeComponent();
           DisplayTotalCashier();
            DisplayTotalCustomers();
            DisplayTodayIncome();
            DisplayMonthIncome();
        }

        public void callBack()
        {
            DisplayTotalCashier();
            DisplayTotalCustomers();
            DisplayTodayIncome();
            DisplayMonthIncome();
        }


        #region Method
        DashboardBLL dashboard = new DashboardBLL();
        void DisplayTotalCashier()
        {
            lbl_countCashier.Text =  dashboard.allCashier().ToString();
        }

        void DisplayTotalCustomers()
        {
            lbl_countCus.Text = dashboard.allCustomer().ToString();
        }

        void DisplayTodayIncome()
        {
            lbl_todayIncome.Text = dashboard.todayIncome().ToString("0.00");
        }
        void DisplayMonthIncome()
        {
            lbl_monthIncome.Text = dashboard.monthIncome().ToString("0.00");
        }



        #endregion

        private void panel5_Click(object sender, EventArgs e)
        {
            Report_Order report_Order = new Report_Order();
            report_Order.order();
            report_Order.ShowDialog();
        }
    }
}
