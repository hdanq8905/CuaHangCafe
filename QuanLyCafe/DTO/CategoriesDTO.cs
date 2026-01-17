using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCafe
{
    public class CategoriesDTO
    {

        public CategoriesDTO() { }
        public CategoriesDTO(DataRow row)
        {
            this.Category_ID = (int)row["Category_ID"];
            this.Category_Name = row["Name_Category"].ToString();
        }


        private int? category_ID;
        public int? Category_ID
        {
            get
            {
                return category_ID;
            }
            set
            {
                category_ID = value;
            }
        }
        private string category_Name;
        public string Category_Name
        {
            get
            {
                return category_Name;
            }
            set {
                category_Name = value;
            }
        }
    }
}
