using QuanLyCafe.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace QuanLyCafe.DAO
{
    public class ProductsDAO
    {

        private static ProductsDAO instance;

        public static ProductsDAO Instance
        {
            get { if (instance == null) instance = new ProductsDAO(); return ProductsDAO.instance; }
            private set { ProductsDAO.instance = value; }
        }

        private ProductsDAO() { }


        #region addProduct
        public List<ProductsDTO> getListProduct()
        {
            List<ProductsDTO> listProduct = new List<ProductsDTO>();

            DataTable data = DataProvider.Instance.ExecuteQuery("select * from Products,Categories where  Category_ID = ID_Category");

            foreach (DataRow item in data.Rows)
            {
                ProductsDTO info = new ProductsDTO(item);
                listProduct.Add(info);
            }
            return listProduct;
        }

        public bool insertProduct(ProductsDTO productsDTO)
        {
            string insertQuery = "insert into Products(ProductName,Stock,Price,ID_Category,Image,Status_Product,Description) values( @ProductName , @Stock , @Price , @ID_Category , @Image , @Status , @Description )";
            int result = DataProvider.Instance.ExecuteNonQuery(insertQuery, new object[] { productsDTO.ProductName, productsDTO.Stock, productsDTO.Price, productsDTO.Category_id, productsDTO.Image, productsDTO.Status, productsDTO.DesCription });
            return result > 0;
        }

        public bool updateProduct(ProductsDTO productsDTO)
        {
            string udpateQuery = "update Products set ProductName= @ProductName ,Stock= @Stock ,Price= @Price ,ID_Category= @ID_Category ,Image= @Image ,Status_Product= @Status ,Description= @Description where Product_ID= @Product_ID";
            int result = DataProvider.Instance.ExecuteNonQuery(udpateQuery, new object[] { productsDTO.ProductName, productsDTO.Stock, productsDTO.Price, productsDTO.Category_id, productsDTO.Image, productsDTO.Status, productsDTO.DesCription, productsDTO.Product_ID });
            return result > 0;
        }

        public bool deleteProduct(int id)
        {
            string udpateQuery = "update Products set status_product = 'Deleted' where Product_ID= @Product_ID ";
            int result = DataProvider.Instance.ExecuteNonQuery(udpateQuery, new object[] { id });
            return result > 0;
        }

        //public int getIDProd(string name)
        //{
        //    string query = "select Product_ID from Products where ProductName = @name and statusDel = 0";
        //    object obj = DataProvider.Instance.ExecuteScalar(query, new object[] { name });
        //    int id = (obj != null && obj != DBNull.Value) ? (int)obj : 0;
        //    return id;
        //}

        public List<ProductsDTO> getAll(int? IDCategory = null)
        {
            List<ProductsDTO> result = new List<ProductsDTO>();
            DataTable dt = null;
            if (IDCategory == null)
            {

                dt = DataProvider.Instance.ExecuteQuery("select * from Products where status_product = 'available' and stock > 0");
                foreach (DataRow dr in dt.Rows)
                {
                    ProductsDTO info = new ProductsDTO(dr);
                    result.Add(info);
                }
                return result;
            }
            dt = DataProvider.Instance.ExecuteQuery("select * from Products  where ID_Category = @ID_Category and status_product = 'available' and stock > 0 ", new object[] { IDCategory });
            foreach (DataRow dr in dt.Rows)
            {
                ProductsDTO info = new ProductsDTO(dr);
                result.Add(info);
            }
            return result;
        }

        public bool checkProductExist(int idCate)
        {
            string query = "select * from products where ID_Category = @idCatec";
            DataTable result = DataProvider.Instance.ExecuteQuery(query, new object[] { idCate });
            return result.Rows.Count > 0;
        }

        public List<ProductsDTO> SearchProductsFromDB(string keyword)
        {
            string query = @"SELECT * FROM Products,Categories 
                    WHERE (productname LIKE @keyword1 OR 
                          price LIKE @keyword2 OR 
                          Name_category LIKE @keyword3 ) and Category_ID = ID_Category ";
            DataTable dt;
            dt = DataProvider.Instance.ExecuteQuery(query, new object[] { $"%{keyword}%", $"%{keyword}%", $"%{keyword}%" });

            List<ProductsDTO> result = new List<ProductsDTO>();
            foreach (DataRow dr in dt.Rows)
            {
                result.Add(new ProductsDTO(dr));
            }
            return result;
        }


        public List<ProductsDTO> SearchProductsAvaiFromDB(string keyword, int? IDCategory = null)
        {
            string query = @"SELECT * FROM Products 
                    WHERE ( productname LIKE @keyword1 OR 
                          price LIKE @keyword2 )
                            and status_product = 'available' and stock > 0 ";
            DataTable dt;
            if (IDCategory != null)
            {
                query += " AND ID_Category = @categoryId ";
                dt = DataProvider.Instance.ExecuteQuery(query, new object[] { $"%{keyword}%", $"%{keyword}%", IDCategory });
            }
            else
            {
                dt = DataProvider.Instance.ExecuteQuery(query, new object[] { $"%{keyword}%", $"%{keyword}%" });
            }

            List<ProductsDTO> result = new List<ProductsDTO>();
            foreach (DataRow dr in dt.Rows)
            {
                result.Add(new ProductsDTO(dr));
            }
            return result;
        }


        #endregion

        #region orderForm
        public bool updateProductStockAndStatus(ProductsDTO product)
        {
            string query = "UPDATE Products SET stock = @stock , status_product = @status WHERE Product_ID = @id ";
            return DataProvider.Instance.ExecuteNonQuery(query,new object[] { product.Stock,product.Status, product.Product_ID } ) > 0;
        }
        #endregion
    }
}
