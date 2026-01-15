using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kutuphane.DAL;
using System.Data;

namespace Kutuphane.BLL
{
    public class UserService
    {
        UserDAL userDAL = new UserDAL();

        public User Login(string username, string password)
        {
            DataTable dt = userDAL.Login(username, password);

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];

            return new User
            {
                UserId = (int)row["userId"],
                Username = row["username"].ToString(),
                Role = row["role"].ToString()
            };
        }

        public void AddUser(string username, string password, string role)
        {
            userDAL.AddUser(username, password, role);
        }

    }


}



