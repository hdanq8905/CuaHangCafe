using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCafe.DTO
{
    public class OrdersDTO
    {


        public OrdersDTO(DataRow row)
        {
            this.OrderID = (int)row["Order_ID"];
            this.Total_Price = (float)Convert.ToDouble(row["Total"]);
            this.Date_Create = (DateTime)row["Date_Create"];
            this.Cashier_ID = (int)row["ID_Cashier"];
            if (row.Table.Columns.Contains("Fullname"))
            {
                this.Cashier_Create = row["Fullname"].ToString();
            }
            this.Status = (int)row["Status_order"];
            this.Customer_ID = (int)row["id_customer"];
            if (row.Table.Columns.Contains("Fullname_cus"))
            {
                this.Customer_Name = row["Fullname_cus"].ToString();
            }
        }
        public OrdersDTO() { }

        private int orderID;

        public int OrderID
        {
            get { return orderID; }
            set { orderID = value; }
        }

        private float total_Price;

        public float Total_Price
        {
            get { return total_Price; }
            set { total_Price = value; }
        }

        private DateTime date_Create;

        public DateTime Date_Create
        {
            get { return date_Create; }
            set { date_Create = value; }
        }
        private int cashier_ID;

        public int Cashier_ID
        {
            get { return cashier_ID; }
            set { cashier_ID = value; }
        }

        private string cashier_Create;

        public string Cashier_Create
        {
            get { return cashier_Create; }
            set { cashier_Create = value; }
        }

        private int status;
        public int Status
        {
            get { return status; }
            set { status = value; }
        }


        private int customer_ID;
        public int Customer_ID
        {
            get { return customer_ID; }
            set { customer_ID = value; }
        }

        private string customer_Name;

        public string Customer_Name
        {
            get { return customer_Name; }
            set { customer_Name = value; }
        }





    }
}
