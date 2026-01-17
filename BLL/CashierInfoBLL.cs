
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyCafe.DAO;
using QuanLyCafe.DTO;

namespace QuanLyCafe.BLL
{
    class CashierInfoBLL
    {
        public DTO.CashiersDTO showCashierInfo(int id)
        {
            try
            {
                return DAO.CashiersDAO.Instance.getCashiersInfoById(id);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public bool updateProfile(CashiersDTO cashiers) { 
            return CashiersDAO.Instance.updateProfile(cashiers);
        }
    }
}
