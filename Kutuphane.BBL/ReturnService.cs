using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kutuphane.DAL;


namespace Kutuphane.BLL
{
    public class ReturnService
    {
        private ReturnDAL returnDAL = new ReturnDAL();

        public void ReturnBook(int borrowId)
        {
            returnDAL.ReturnBook(borrowId);
        }
    }
}

