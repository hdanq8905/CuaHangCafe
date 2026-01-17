using QuanLyCafe.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCafe.DAO
{
    public class OrdersDAO
    {
        private static OrdersDAO instance;

        public static OrdersDAO Instance
        {
            get { if (instance == null) instance = new OrdersDAO(); return OrdersDAO.instance; }
            private set { OrdersDAO.instance = value; }
        }

        #region Dashboard
        public double TodayIncome()
        {
            DateTime today = DateTime.Today;
            string getToday = today.ToString("yyyy-MM-dd");
            string query = "select sum(Total)  from Orders where Date_Create = @date";
            object obj = DataProvider.Instance.ExecuteScalar(query, new object[] { getToday });
            double result = (obj != null && obj != DBNull.Value) ? Convert.ToDouble(obj) : 0;
            return result;
        }

        public double MonthIncome()
        {
            DateTime today = DateTime.Today;
            DateTime firstDayOfMonth = new DateTime(today.Year, today.Month, 1);
            DateTime lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);

            string query = "SELECT SUM(Total) FROM Orders WHERE Date_Create BETWEEN @startDate AND @endDate";

            object obj = DataProvider.Instance.ExecuteScalar(query, new object[] { firstDayOfMonth, lastDayOfMonth });

            double result = (obj != null && obj != DBNull.Value) ? Convert.ToDouble(obj) : 0;
            return result;
        }
        #endregion

        #region CustomerOder
        public List<OrdersDTO> getCustomerOrder(int id)
        {
            List<OrdersDTO> listOrder = new List<OrdersDTO>();

            DataTable data = DataProvider.Instance.ExecuteQuery("select *  from Cashiers a,Orders b,Customers c where ID_Cashier = Cashier_ID and Customer_ID = @CusID and Customer_id = Id_customer ", new object[] { id });

            foreach (DataRow item in data.Rows)
            {
                OrdersDTO info = new OrdersDTO(item);
                listOrder.Add(info);
            }
            return listOrder;
        }
        #endregion

        //public int insertOrder()

        public bool updateOrder(OrdersDTO order)
        {
            string update = "UPDATE Orders SET Total = @Total WHERE Order_ID = @Order_ID ";
            if (order != null)
            {
                return DataProvider.Instance.ExecuteNonQuery(update, new object[] { order.Total_Price, order.OrderID }) > 0;
            }
            return false;
        }
        public int insertOrder(OrdersDTO order)
        {
            string query = "insert into Orders(Total,Status_Order,ID_Customer,ID_Cashier,Date_Create) output inserted.Order_ID Values( @Total , @Status , @Customer_ID , @Cashier_ID , @Create_ID ) ";
            int n=(int) DataProvider.Instance.ExecuteScalar(query, new object[] { order.Total_Price, order.Status, order.Customer_ID, order.Cashier_ID, order.Date_Create });
            return n;
        }
        public List<OrdersDTO> getALLOrder() {
            string query = "select * from orders";
            List<OrdersDTO>list = new List<OrdersDTO>();
            DataTable table = DataProvider.Instance.ExecuteQuery(query);
            if (table.Rows.Count > 0)
            {
                foreach (DataRow row in table.Rows)
                {
                    OrdersDTO order = new OrdersDTO(row);
                    list.Add(order);
                }
            }
            return (list);
        }

    }
}
