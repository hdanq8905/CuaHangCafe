using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyCafe.DAO;
using QuanLyCafe.DTO;

namespace QuanLyCafe
{
    public class CategoriesDAO
    {
        private static CategoriesDAO instance;
        public static CategoriesDAO Instance
        {
            get { if (instance == null) { instance = new CategoriesDAO(); } return CategoriesDAO.instance; }
            private set { CategoriesDAO.instance = value; }
        }


        public CategoriesDAO() { }

        public List<CategoriesDTO> getAllCategory()
        {
            List<CategoriesDTO> list = new List<CategoriesDTO>();
            string query = "select * from Categories";
            DataTable dataTable = DataProvider.Instance.ExecuteQuery(query);
            foreach (DataRow row in dataTable.Rows)
            {
                CategoriesDTO category = new CategoriesDTO(row);
                list.Add(category);
            }
            return list;
        }


        public bool insertCategory(string name_Category)
        {
            string query = "insert into categories(Name_Category) values( @namecategory )";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { name_Category });
            return result > 0;
        }

        public bool updateCategory(CategoriesDTO categoriesDTO)
        {
            string query = "update categories set Name_Category = @namecategory where Category_ID = @idCate ";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { categoriesDTO.Category_Name,categoriesDTO.Category_ID });
            return result > 0;
        }

        public bool deleteCategory(int idCate)
        {
            string query = "delete from categories where Category_ID = @idCate ";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { idCate });
            return result > 0;
        }
        //public int getIDCategoryByName(string name_Category)
        //{
        //    string query = "select Category_id from categories where Name_Category  = @namecategory ";
        //    object obj = DataProvider.Instance.ExecuteScalar(query, new object[] { name_Category });
        //    int result = (obj != null && obj != DBNull.Value) ? Convert.ToInt32(obj) : 0;
        //    return result;
        //}

        public List<CategoriesDTO> SearchCategoryFromDB(string keyword)
        {
            string query = @"SELECT * FROM Categories 
                    WHERE name_category LIKE @keyword ";
            DataTable dt = DataProvider.Instance.ExecuteQuery(query, new object[] { $"%{keyword}%"});

            List<CategoriesDTO> result = new List<CategoriesDTO>();
            foreach (DataRow dr in dt.Rows)
            {
                result.Add(new CategoriesDTO(dr));
            }
            return result;
        }
    }
}
