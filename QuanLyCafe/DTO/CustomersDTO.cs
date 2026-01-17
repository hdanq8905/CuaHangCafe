using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCafe.DTO
{
    public class CustomersDTO
    {

        public CustomersDTO()
        {
        }
        public CustomersDTO(DataRow row)
        {
			this.customer_id = (int)row["Customer_ID"];
            this.fullName = row["Fullname_Cus"].ToString();
            this.phone = row["Phone"].ToString();
            this.email = row["Email"].ToString();
            this.address = row["Address"].ToString();
            this.totalSpend = (float)Convert.ToDouble(row["TotalSpend"]); ;
         
        }
		private int customer_id;

		public int Customer_ID
        {
			get { return customer_id; }
			set { customer_id = value; }
		}


		private string fullName;

		public string FullName
		{
			get { return fullName; }
			set { fullName = value; }
		}

		private string	 phone;

		public string Phone
		{
			get { return phone; }
			set { phone = value; }
		}

		private string email;

		public string Email
		{
			get { return email; }
			set { email = value; }
		}

		private string address;

		public string Address
		{
			get { return address; }
			set { address = value; }
		}

		private float totalSpend;

		public float TotalSpend
        {
			get { return totalSpend; }
			set { totalSpend = value; }
		}


	}
}
