using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace baitap_cslt
{
    internal class bt4
    {
        static void Main()
        {
            Console.Write("Nhap ngay sinh (dd/MM/yyyy): ");
            string ngay = Console.ReadLine();

            DateTime ngaysinh;

            if (DateTime.TryParseExact(ngay, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out ngaysinh))
            {
                DateTime ngayhientai = DateTime.Now.Date;
                int tuoi = ngayhientai.Year - ngaysinh.Year;

                DateTime sinhnhatnamnay = new DateTime(ngayhientai.Year, ngaysinh.Month, ngaysinh.Day);
               
                if (ngayhientai < sinhnhatnamnay)
                {
                    tuoi--;
                }
                TimeSpan songaydasong = ngayhientai - ngaysinh;
                double tongngay = songaydasong.TotalDays;
                DateTime sinhnhattieptheo;
                if (ngayhientai<sinhnhatnamnay)
                {
                    sinhnhattieptheo = sinhnhatnamnay;
                }
                else
                {
                    sinhnhattieptheo = sinhnhatnamnay.AddYears(1);
                }
                TimeSpan conlai = sinhnhattieptheo - ngayhientai;
                double songayconlai = conlai.TotalDays;

                Console.WriteLine($"Tuoi hien tai: {tuoi} tuoi");
                Console.WriteLine($"Ban da song tong cong: {tongngay:N0} ngay");
                Console.WriteLine($"Sinh nhat tiep theo con: {songayconlai:N0} ngay nua");
            }
            else 
            {
                Console.WriteLine("Ngay sinh khong hop le");
            }
            
        }
    }
}
