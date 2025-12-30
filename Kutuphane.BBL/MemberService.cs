using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kutuphane.DAL;
using System.Data;

namespace Kutuphane.BLL
{
    public class MemberService
    {
        MemberDAL memberDal = new MemberDAL();

        public void AddMember(Member member)
        {
            if (string.IsNullOrWhiteSpace(member.Name))
                throw new System.Exception("Üye adı boş olamaz");

            if (string.IsNullOrWhiteSpace(member.Surname))
                throw new System.Exception("Üye soyadı boş olamaz");

            memberDal.Add(member);
        }

        public DataTable GetMembers()
        {
            return memberDal.GetAll();
        }
    }
}
//member servisin kurallarnın oldugu kodlr burasda