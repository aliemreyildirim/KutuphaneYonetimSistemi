using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kutuphane.DAL;
using System.Data;

namespace Kutuphane.BLL
{
    public class ReportService
    {
        ReportDAL reportDal = new ReportDAL();

        public DataTable GetMostBorrowedBooks()
        {
            return reportDal.GetMostBorrowedBooks();
        }

        public DataTable GetMostActiveMembers()
        {
            return reportDal.GetMostActiveMembers();
        }

        public int GetTotalBorrowCount()
        {
            return reportDal.GetTotalBorrowCount();
        }
    }
} //report servisin kurallarının olduğu kodlar burda


