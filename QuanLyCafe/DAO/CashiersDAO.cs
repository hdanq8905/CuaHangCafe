using QuanLyCafe.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace QuanLyCafe.DAO
{
    public class CashiersDAO
    {
        private static CashiersDAO instance;

        public static CashiersDAO Instance
        {
            get { if (instance == null) instance = new CashiersDAO(); return CashiersDAO.instance; }
            private set { CashiersDAO.instance = value; }
        }

        private CashiersDAO() { }

        #region AddUser
        public List<CashiersDTO> getAllUsers()
        {
            List<CashiersDTO> listUser = new List<CashiersDTO>();

            DataTable data = DataProvider.Instance.ExecuteQuery("select * from Cashiers");

            foreach (DataRow item in data.Rows)
            {
                CashiersDTO info = new CashiersDTO(item);
                listUser.Add(info);
            }
            return listUser;
        }

        public int getIDUser(string usern)
        {
            string query = "select Cashier_id from Cashiers where Username = @usern ";
            object obj = DataProvider.Instance.ExecuteScalar(query, new object[] { usern });
            int id = (obj != null && obj != DBNull.Value) ? (int)obj : 0;
            return id;
        }

        public bool checkUser(string username)
        {
            string selectUsern = "select * from Cashiers where Username = @user ";

            DataTable result = DataProvider.Instance.ExecuteQuery(selectUsern, new object[] { username });

            return result.Rows.Count > 0;


        }

        public bool checkUserForUpdate(string username,int id)
        {
            string selectUsern = "select * from Cashiers where Username = @user and cashier_id <> @id ";

            DataTable result = DataProvider.Instance.ExecuteQuery(selectUsern, new object[] { username ,id});

            return result.Rows.Count > 0;


        }

        public bool checkEmail(string email)
        {
            string selectEmail = "select * from Cashiers where Email = @email";

            DataTable result = DataProvider.Instance.ExecuteQuery(selectEmail, new object[] { email });

            return result.Rows.Count > 0;
        }

        public bool checkEmailForUpdate(string email,int id)
        {
            string selectEmail = "select * from Cashiers where Email = @email and Cashier_id <> @id ";

            DataTable result = DataProvider.Instance.ExecuteQuery(selectEmail, new object[] { email,id });

            return result.Rows.Count > 0;
        }

        public bool insertUser(CashiersDTO cashiersDTO)
        {
            string insert = " INSERT INTO Cashiers (Username,Password,Fullname,Role,Status_Cashier,BirthDate,Email,Image  ) VALUES( @usern , @pass , @fullname , @role , @status , @date , @email , @Image )";

            int result = DataProvider.Instance.ExecuteNonQuery(insert, new object[] { cashiersDTO.Username, cashiersDTO.Password, cashiersDTO.Fullname, "Cashier", cashiersDTO.Status, cashiersDTO.BirthDate, cashiersDTO.Email, cashiersDTO.Image });

            return result > 0;
        }

        public bool updateUser(CashiersDTO cashiersDTO)
        {
            string query = "update Cashiers set Username= @usern ,Email= @email ,Password= @Password ,Fullname= @fname ,Status_Cashier= @status ,BirthDate= @date ,Image= @Image where Cashier_id= @id ";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { cashiersDTO.Username, cashiersDTO.Email, cashiersDTO.Password, cashiersDTO.Fullname, cashiersDTO.Status, cashiersDTO.BirthDate, cashiersDTO.Image, cashiersDTO.ID });
            return result > 0;
        }

        public bool deleteUser(int id)
        {
            string query = "update Cashiers set status_cashier = 'Inactive' where Cashier_id= @id";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { id });
            return result > 0;
        }

        
        public List<CashiersDTO> SearchUsersFromDB(string keyword)
        {
            string query = @"SELECT * FROM Cashiers 
                    WHERE Username LIKE @keyword1 OR 
                          Fullname LIKE @keyword2 OR 
                          Email LIKE @keyword3 OR 
                          BirthDate LIKE @keyword4 OR
                          Role LIKE @keyword5 OR
                          Status_Cashier LIKE @keyword6 ";
            DataTable dt = DataProvider.Instance.ExecuteQuery(query, new object[] { $"%{keyword}%", $"%{keyword}%", $"%{keyword}%", $"%{keyword}%" , $"%{keyword}%" , $"%{keyword}%" });

            List<CashiersDTO> result = new List<CashiersDTO>();
            foreach (DataRow dr in dt.Rows)
            {
                result.Add(new CashiersDTO(dr));
            }
            return result;
        }
        #endregion

        #region Login
        public int Login(string userName, string passWord)
        {
            string query = "select * from Cashiers where Username = N'" + userName + "' and Password = N'" + passWord + "' and Status_Cashier = 'Active'";
            DataTable results = DataProvider.Instance.ExecuteQuery(query);
            if (results.Rows.Count > 0)
            {
                return Convert.ToInt32(results.Rows[0]["Cashier_id"]);
            }

            return -1;

        }

        public string getRole(string userName, string passWord)
        {
            string query = "select * from Cashiers where Username = @usern and Password = @pass ";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { userName, passWord });
            CashiersDTO user = new CashiersDTO(data.Rows[0]);
            return user.Role;
        }

        public string getName(int id)
        {
            string query = "select * from Cashiers where Cashier_id = @id ";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { id });
            CashiersDTO user = new CashiersDTO(data.Rows[0]);
            return user.Fullname;
        }
        #endregion

        #region Dashboard
        public int ToTalCashier()
        {
            string query = "select count(*) from Cashiers where role = 'Cashier' and status_Cashier = 'Active' ";
            object obj = DataProvider.Instance.ExecuteScalar(query);
            int result = (obj != null && obj != DBNull.Value) ? Convert.ToInt32(obj) : 0;
            return result;
        }
        #endregion

        public DTO.CashiersDTO getCashiersInfoById(int id)
        {
            string query = "SELECT * FROM CASHIERS WHERE Cashier_id = @ID";
            DataTable table = DataProvider.Instance.ExecuteQuery(query, new object[] { id });
            return new DTO.CashiersDTO(table.Rows[0]);
        }

        //update profile
        public bool updateProfile(CashiersDTO cashiers)
        {
            string query = "update Cashiers set username = @username , Fullname= @Fullname , Email= @Email , BirthDate= @BirthDate , Image= @Image where Cashier_id= @ID ";
            int n = DataProvider.Instance.ExecuteNonQuery(query, new object[] { cashiers.Username, cashiers.Fullname, cashiers.Email, cashiers.BirthDate, cashiers.Image, cashiers.ID });
            return n > 0;
        }

        //kiem tra mat khau o profile de update
        public bool checkPassProfile(int id,string pass)
        {
            string query = "select * from Cashiers where Cashier_id= @id and  password= @pass ";

            DataTable result = DataProvider.Instance.ExecuteQuery(query, new object[] {id,pass  });

            return result.Rows.Count > 0;
        }

        //update pass ben profile cashier
        public bool updatePass(int id,string pass)
        {
            string query = "update Cashiers set password= @pass  where Cashier_id= @ID ";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { pass,id });
            return result > 0;
        }
    }
}