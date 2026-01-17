using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCafe.DTO
{
    public class ProductsDTO
    {

        public ProductsDTO(DataRow row)
        {
            this.Product_ID = (int)row["Product_ID"];
            this.ProductName = row["ProductName"].ToString();
            this.Stock = (int)row["Stock"];
            this.Price = (float)Convert.ToDouble(row["Price"]);
            this.Status = row["Status_Product"].ToString();
            this.DesCription = row["Description"].ToString();
            this.Category_id = (int)row["ID_Category"];
            if (row.Table.Columns.Contains("Name_Category"))
            {

                this.name_Category = row["Name_Category"].ToString();

            }
            this.Image = row["Image"].ToString();
        }
        public ProductsDTO()
        {

        }
        private int product_ID;
        public int Product_ID
        {
            get { return product_ID; }
            set { product_ID = value; }
        }


        private string productName;
        public string ProductName
        {
            get { return productName; }
            set { productName = value; }
        }

        private int stock;
        public int Stock
        {
            get { return stock; }
            set { stock = value; }
        }

        private float price;

        public float Price
        {
            get { return price; }
            set { price = value; }
        }


        private string name_Category;
        public string Name_Category
        {
            get { return name_Category; }
            set { name_Category = value; }
        }


        private string desCription;
        public string DesCription
        {
            get { return desCription; }
            set { desCription = value; }
        }


        private string status;
        public string Status
        {
            get { return status; }
            set { status = value; }
        }
        private string image;
        public string Image
        {
            get { return image; }
            set { image = value; }
        }

        private int category_id;
        public int Category_id
        {
            get { return category_id; }
            set { category_id = value; }
        }
    }
}
