using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kutuphane.DAL;
using System.Data;

namespace Kutuphane.BLL
{
    public class LateReportService
    {
        LateReportDAL lateReportDal = new LateReportDAL();

        public DataTable GetLateBorrows()
        {
            return lateReportDal.GetLateBorrows();
        }
    }
}
