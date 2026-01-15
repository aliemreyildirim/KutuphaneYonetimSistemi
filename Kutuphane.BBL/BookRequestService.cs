using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kutuphane.DAL;
using System.Data;

namespace Kutuphane.BLL
{
    public class BookRequestService
    {
        BookRequestDAL dal = new BookRequestDAL();

        public void Add(int memberId, string bookName, string author)
        {
            dal.AddRequest(memberId, bookName, author);
        }

        public DataTable GetAll()
        {
            return dal.GetAllRequests();
        }

        public DataTable GetByMember(int memberId)
        {
            return dal.GetRequestsByMember(memberId);
        }

        public void UpdateStatus(int requestId, string status)
        {
            dal.UpdateStatus(requestId, status);
        }

        public void ApproveAndAddBook(int requestId)
        {
            dal.ApproveRequestAndAddBook(requestId);
        }

    }
}
