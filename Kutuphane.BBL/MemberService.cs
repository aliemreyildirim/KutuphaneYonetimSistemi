using System;
using System.Data;
using Kutuphane.DAL;

namespace Kutuphane.BLL
{
    public class MemberService
    {
        MemberDAL memberDal = new MemberDAL();

        public void AddMember(Member member)
        {
            if (string.IsNullOrWhiteSpace(member.Name))
                throw new Exception("Üye adı boş olamaz");

            if (string.IsNullOrWhiteSpace(member.Surname))
                throw new Exception("Üye soyadı boş olamaz");

            memberDal.Add(member);
        }

        public DataTable GetMembers()
        {
            return memberDal.GetAll();
        }

        public void Delete(int memberId)
        {
            if (memberDal.HasActiveBorrow(memberId))
                throw new Exception("Bu üyenin üzerinde iade edilmemiş kitap var. Silinemez.");

            memberDal.Delete(memberId);
        }     

        // form uyumluluğu için ekledim
     
        public void DeleteMember(int memberId)
        {
            Delete(memberId);
        }
    }
}

