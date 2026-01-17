using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCafe
{
    public class CategoriesBLL
    {
        public List<String> getNameCategories()
        {
            List<String> list = new List<String>();
            List<CategoriesDTO> categories = CategoriesDAO.Instance.getAllCategory();
            foreach(CategoriesDTO categoriesDTO in categories)
            {
                list.Add(categoriesDTO.Category_Name);
            }
            return list;
        }
        public List<CategoriesDTO> getCategories()
        {
            return CategoriesDAO.Instance.getAllCategory();
        }

    }
}
