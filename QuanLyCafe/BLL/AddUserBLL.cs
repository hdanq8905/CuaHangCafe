using QuanLyCafe.DAO;
using QuanLyCafe.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCafe.BLL
{
    class AddUserBLL
    {
        public List<CashiersDTO> listUser()
        {
           return CashiersDAO.Instance.getAllUsers();
        }

        public bool checkUser(string username)
        {

            return CashiersDAO.Instance.checkUser(username);

        }

        public bool checkUserForUpdate(string username, int id)
        {
            return CashiersDAO.Instance.checkUserForUpdate(username,id);
        }

        public bool checkEmail(string email)
        {

            return CashiersDAO.Instance.checkEmail(email);

        }

        public bool checkEmailForUpdate(string email, int id)
        {
            return CashiersDAO.Instance.checkEmailForUpdate(email,id);
        }

        public bool insertUser(CashiersDTO cashiersDTO)
        {
           return  CashiersDAO.Instance.insertUser(cashiersDTO);
        }

        public bool updateUser(CashiersDTO cashiersDTO)
        {
            return CashiersDAO.Instance.updateUser(cashiersDTO);
        }

        public bool deleteUser(int id)
        {
            return CashiersDAO.Instance.deleteUser(id);
        }

        public int getIDUser(string usern)
        {
            return CashiersDAO.Instance.getIDUser(usern);
        }

        public List<CashiersDTO> SearchUsersFromDB(string keyword)
        {
           return  CashiersDAO.Instance.SearchUsersFromDB(keyword);
        }
    }
}
