using QuanLyCafe.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCafe.DAO
{
    public class OrdersDetailDAO
    {
        private static OrdersDetailDAO instance;

        public static OrdersDetailDAO Instance
        {
            get { if (instance == null) instance = new OrdersDetailDAO(); return OrdersDetailDAO.instance; }
            private set { OrdersDetailDAO.instance = value; }
        }



        #region CustomerOrder
        public List<OrdersDetailDTO> getOrderDetail(int id)
        {
            List<OrdersDetailDTO> listOrderDetail = new List<OrdersDetailDTO>();

            DataTable data = DataProvider.Instance.ExecuteQuery("select *  from OrderDetails ,Products  where ID_Order = @id and Product_ID = ID_Product ", new object[] { id });

            foreach (DataRow item in data.Rows)
            {
                OrdersDetailDTO info = new OrdersDetailDTO(item);


                listOrderDetail.Add(info);
            }
            return listOrderDetail;
        }
        #endregion
        public bool insertOrderDetails(OrdersDetailDTO orderDetail)
        {
            string query = "insert into OrderDetails(ID_Order, ID_Product, Quantity, Unit) values( @Order_ID , @Product_ID , @Quantity , @Unit )";
            return DataProvider.Instance.ExecuteNonQuery(query, new object[] { orderDetail.Order_ID, orderDetail.Product_ID, orderDetail.Quantity, orderDetail.Unit }) > 0;
        }


    }
}
