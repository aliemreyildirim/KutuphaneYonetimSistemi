using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kutuphane.DAL;
using Kutuphane.Entities;

namespace Kutuphane.BLL
{
    public class UserService
    {
        private UserDAL userDAL = new UserDAL();

        public User Login(string username, string password)
        {
            return userDAL.Login(username, password);
        }
    }
}


