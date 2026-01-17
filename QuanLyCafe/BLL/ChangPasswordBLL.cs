using QuanLyCafe.DAO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCafe.BLL
{
    class ChangPasswordBLL
    {
        public bool checkPassProfile(int id, string pass)
        {
            return CashiersDAO.Instance.checkPassProfile(id, pass);
        }

        public bool updatePass(int id, string pass)
        {
            return CashiersDAO.Instance.updatePass(id, pass);
        }
    }
}
