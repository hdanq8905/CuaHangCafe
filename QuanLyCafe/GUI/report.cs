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
using QuanLyCafe.BLL;
using QuanLyCafe.DAO;
using Microsoft.Reporting.WinForms;
namespace QuanLyCafe.GUI
{
    public partial class report : Form
    {
        public report()
        {
            InitializeComponent();
        }

        private void report_Load(object sender, EventArgs e)
        {
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {
        }
        public void xuatHoaDon(OrdersDTO ordersDTO, List<OrdersDetailDTO>ordersDetailDTOs, List<ProductsDTO> products) 
        {
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "QuanLyCafe.GUI.Report_Order.rdlc";
            this.reportViewer1.LocalReport.DataSources.Clear();
            this.reportViewer1.LocalReport.DataSources.Add(
                new Microsoft.Reporting.WinForms.ReportDataSource("Orders", new List<OrdersDTO> { ordersDTO }));
            this.reportViewer1.LocalReport.DataSources.Add(
                new Microsoft.Reporting.WinForms.ReportDataSource("OrderDetails", ordersDetailDTOs));
            this.reportViewer1.LocalReport.DataSources.Add(
                new Microsoft.Reporting.WinForms.ReportDataSource("Products", products));
            this.reportViewer1.LocalReport.SetParameters(new ReportParameter("paNguoiLap", Properties.Settings.Default.NameCashier));
            this.reportViewer1.RefreshReport();
        }
    }
}
