using QuanLyCafe.DAO;
using QuanLyCafe.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCafe.BLL
{
    class AddProductBLL
    {
        public List<ProductsDTO> getListProduct()
        {
            return ProductsDAO.Instance.getListProduct();
        }
        public bool insertProduct(ProductsDTO productsDTO)
        {
            return ProductsDAO.Instance.insertProduct(productsDTO);
        }

        public bool updateProduct(ProductsDTO productsDTO)
        {
            return ProductsDAO.Instance.updateProduct(productsDTO);
        }

        public bool deleteProduct(int id)
        {
            return ProductsDAO.Instance.deleteProduct(id);
        }

        public bool insertCategory(string name_Category)
        {
            return CategoriesDAO.Instance.insertCategory(name_Category);
        }

        public List<CategoriesDTO> getCategories()
        {
            return CategoriesDAO.Instance.getAllCategory();
        }

        //public int getIDCategoryByName(string name_Category)
        //{
        //    return CategoriesDAO.Instance.getIDCategoryByName(name_Category);
        //}

        public List<CategoriesDTO> getAllCategory()
        {
            return CategoriesDAO.Instance.getAllCategory();
        }

        public List<ProductsDTO> SearchProductsFromDB(string keyword)
        {
            return ProductsDAO.Instance.SearchProductsFromDB(keyword);
        }
        //public int getIDProd(string name)
        //{
        //    return ProductsDAO.Instance.getIDProd(name);
        //}
    }
}
