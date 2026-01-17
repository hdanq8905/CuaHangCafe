using QuanLyCafe.DTO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;

namespace QuanLyCafe.DAO
{
    public class CustomerDAO
    {
        private static CustomerDAO instance;

        public static CustomerDAO Instance
        {
            get { if (instance == null) instance = new CustomerDAO(); return CustomerDAO.instance; }
            private set { CustomerDAO.instance = value; }
        }


        #region AllCustomer
        public List<CustomersDTO> getAllCus()
        {
            List<CustomersDTO> listUser = new List<CustomersDTO>();

            DataTable data = DataProvider.Instance.ExecuteQuery("select * from Customers ");
            foreach (DataRow item in data.Rows)
            {
                CustomersDTO info = new CustomersDTO(item);
                listUser.Add(info);
            }
            return listUser;
        }

        public List<CustomersDTO> SearchCustomerFromDB(string keyword)
        {
            string query = @"SELECT * FROM Customers 
                    WHERE fullname_cus LIKE @keyword1 OR 
                          phone LIKE @keyword2 ";
            DataTable dt = DataProvider.Instance.ExecuteQuery(query, new object[] { $"%{keyword}%", $"%{keyword}%" });

            List<CustomersDTO> result = new List<CustomersDTO>();
            foreach (DataRow dr in dt.Rows)
            {
                result.Add(new CustomersDTO(dr));
            }
            return result;
        }
        #endregion

        #region Dashboard 
        public int TotalCustomer()
        {
            string query = "select count(*) from Customers";
            object obj = DataProvider.Instance.ExecuteScalar(query);
            int result = (obj != null && obj != DBNull.Value) ? Convert.ToInt32(obj) : 0;
            return result;
        }

        #endregion

        #region Orderform
        public int IDGenerator()
        {
            int id = 0;
            string query = "SELECT MAX(customer_id) FROM customers";
            object obj = DataProvider.Instance.ExecuteScalar(query);
            int result = (obj != null && obj != DBNull.Value) ? Convert.ToInt32(obj) : 0;
            if (result == 0)
            {
                id = 1;
            }
            else
            {
                id = result + 1;
            }
            return id;
        }

        public int insertCustomter(CustomersDTO customersDTO)
        {
            string query = "insert into customers(fullname_cus,email,phone,address,totalspend) values( @fullname_cus , @email , @phone , @address , @totalspend ) select scope_identity()";
            int result = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(query, new object[] { customersDTO.FullName, customersDTO.Email, customersDTO.Phone, customersDTO.Address, customersDTO.TotalSpend }));
            return result ;
        }
        #endregion
    }
}
