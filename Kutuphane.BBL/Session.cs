using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kutuphane.Entities;


namespace Kutuphane.BLL
{
    public static class Session
    {
        public static User CurrentUser { get; set; }
    }
}
//"Oturum bilgisi iş kuralıdır ve BLL katmanında tutulmalıdır.Şu anki kullanıcı bilgisini uygulamada tutan kod"