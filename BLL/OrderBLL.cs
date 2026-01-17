using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyCafe.DAO;
using QuanLyCafe.DTO;

namespace QuanLyCafe
{
    public class OrderBLL
    {
        public List<OrdersDTO> getAllOrder()
        {
            return OrdersDAO.Instance.getALLOrder();
        }
    }
}
