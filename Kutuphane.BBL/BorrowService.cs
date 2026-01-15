using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kutuphane.DAL;
using System.Data;


namespace Kutuphane.BLL
{
    public class BorrowService
    {
        BorrowDAL borrowDAL = new BorrowDAL();

        public void BorrowBook(Borrow borrow)
        {
            borrowDAL.Add(borrow);   
        }

        public System.Data.DataTable GetBorrows()
        {
            return borrowDAL.GetBorrows();
        }

        public DataTable GetBorrowsByMember(int memberId)
        {
            return borrowDAL.GetBorrowsByMember(memberId);
        }

    }


}


//borrow servisin kurallarının olduğu kodlar burda


