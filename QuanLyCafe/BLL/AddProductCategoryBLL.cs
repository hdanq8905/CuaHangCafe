using QuanLyCafe.DAO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCafe.BLL
{
    class AddProductCategoryBLL
    {
        public List<CategoriesDTO> getAllCategory()
        {
            return CategoriesDAO.Instance.getAllCategory();
        }

        public bool insertCategory(string name_Category)
        {
            return CategoriesDAO.Instance.insertCategory(name_Category);
        }

        public bool updateCategory(CategoriesDTO categoriesDTO)
        {
            return CategoriesDAO.Instance.updateCategory(categoriesDTO);
        }

        public bool deleteCategory(int idCate)
        {
            return CategoriesDAO.Instance.deleteCategory(idCate);
        }

        public bool checkProductExist(int idCate)
        {
            return ProductsDAO.Instance.checkProductExist(idCate);
        }

        public List<CategoriesDTO> SearchCategoryFromDB(string keyword)
        {
            return CategoriesDAO.Instance.SearchCategoryFromDB(keyword);
        }
    }
}
