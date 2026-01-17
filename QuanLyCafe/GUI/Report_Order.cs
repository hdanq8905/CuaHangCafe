using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyCafe.DTO;

namespace QuanLyCafe.GUI
{
    public partial class Report_Order : Form
    {
        public OrderBLL orderBLL=new OrderBLL();
        public Report_Order()
        {
            InitializeComponent();
        }

        private void Report_Order_Load(object sender, EventArgs e)
        {

            
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }
        public void order()
        {
            List<OrdersDTO> orders = orderBLL.getAllOrder();
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "QuanLyCafe.GUI.reportOrder.rdlc";
            this.reportViewer1.LocalReport.DataSources.Clear();
            this.reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSet_Order", orders));
            this.reportViewer1.RefreshReport();
        }
    }
}
