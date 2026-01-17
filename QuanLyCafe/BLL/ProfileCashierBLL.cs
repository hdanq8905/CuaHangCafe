using QuanLyCafe.DAO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCafe.BLL
{
    class ProfileCashierBLL
    {
        public bool checkPassProfile(int id, string pass)
        {
            return CashiersDAO.Instance.checkPassProfile(id, pass);
        }
    }
}
