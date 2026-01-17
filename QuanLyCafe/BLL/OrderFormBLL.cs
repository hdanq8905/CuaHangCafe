using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.AnalysisServices;
using QuanLyCafe.DAO;
using QuanLyCafe.DTO;

namespace QuanLyCafe.BLL
{
    public class OrderFormBLL
    {
        public List<ProductsDTO> getAllProducts(int? IDCategory=null )
        {
            if (IDCategory == null)
            {
                return ProductsDAO.Instance.getAll();
            }
            return ProductsDAO.Instance.getAll(IDCategory);
        }

        public List<ProductsDTO> SearchProductsAvaiFromDB(string keyword, int? IDCategory = null)
        {
            if (IDCategory == null)
            {
                return ProductsDAO.Instance.SearchProductsAvaiFromDB(keyword);
            }
            return ProductsDAO.Instance.SearchProductsAvaiFromDB(keyword,IDCategory);
        }
        //lay tong so tien cua nhung san pham order
        //public float getPriceOrder(Panel panel)
        //{
        //    float price = 0;
        //    foreach (Control n in panel.Controls) {
        //        if(n is Panel newPanel)
        //        {
        //            Label labelGia = newPanel.Controls.OfType<Label>().FirstOrDefault(lbl => (lbl.Name == "labelGia"));
        //            if (labelGia != null && float.TryParse(labelGia.Text.Replace("$",""), out float gia))
        //            {
        //                price += gia;
        //            }

        //        }
        //    }

        //    return price;
        //}
        public List<Dictionary<string,object>> getOrderPanel(Panel panel)
        {
            List<Dictionary<string, object>> listObject = new List<Dictionary<string, object>>();

            foreach (Control n in panel.Controls)
            {
                Dictionary<string,object> item = new Dictionary<string,object>();
                if (n.Tag is ProductsDTO products)
                {
                    item["product"] = products;
                }
                Label labelGia = n.Controls.OfType<Label>().FirstOrDefault(lb => lb.Name == "labelGia");
                if (labelGia != null && float.TryParse(labelGia.Text.Replace("$", ""), out float pricew))
                {
                    item["Price"] = pricew;
                }

                NumericUpDown numericUp = n.Controls.OfType<NumericUpDown>().FirstOrDefault();
                if (numericUp != null)
                {
                    item["quantity"]=numericUp.Value;
                }
                listObject.Add(item);
            }

            return listObject;
        }
        public int checkSoLuong(Panel panel)
        {
            int n2 = 0;
            foreach (Control n in panel.Controls)
            {
                if(n is Panel)
                {
                    n2++;
                }
            }
            return n2;
        }


        public bool insertOrderDetails(OrdersDetailDTO orders)
        {
            return OrdersDetailDAO.Instance.insertOrderDetails(orders);
        }
        public bool updateOrder(OrdersDTO ordersDTO) { 
            return OrdersDAO.Instance.updateOrder(ordersDTO);
        }

        public int insertOrder(OrdersDTO order) { 
            return OrdersDAO.Instance.insertOrder(order);
        }

        public int IDGenerator()
        {
            return CustomerDAO.Instance.IDGenerator();
        }
        public int insertCustomter(CustomersDTO customersDTO)
        {
            return CustomerDAO.Instance.insertCustomter(customersDTO);
        }

        public bool updateProductStockAndStatus(ProductsDTO product)
        {
            return ProductsDAO.Instance.updateProductStockAndStatus(product);
        }

    }
}
