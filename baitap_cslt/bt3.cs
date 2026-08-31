using System;
using System.Collections.Generic;
using System.Text;

namespace baitap_cslt
{
    internal class bt3
    {
        enum CurrencyType
        {
            USD,
            EUR,
            JPY,
            GBP
        }
        static void Main()
        {
            Console.Write("Nhap so tien VND: ");
            decimal sotienVND = decimal.Parse(Console.ReadLine());

            Console.Write("Chon ngoai te (1-USD, 2-EUR, 3-JPY, 4-GBP): ");
            int luachon = int.Parse(Console.ReadLine());

            decimal tygia = 0;
            string donvitien = "";
            switch (luachon)
            {
                case 1:
                    tygia = 25400m; //usd
                    donvitien = "USD";
                    break;
                case 2:
                    tygia = 27200m; //eur
                    donvitien = "EUR";
                    break;
                case 3:
                    tygia = 165m; //jpy
                    donvitien = "JPY";
                    break;
                case 4:
                    tygia = 32100m; //gbp
                    donvitien = "GBP";
                    break;

            }
            decimal phidichvu = sotienVND * 0.005m;
            decimal tienthucte =(sotienVND - phidichvu);
            decimal tienNgoaite = tienthucte / tygia;

            Console.WriteLine($"Phi dich vu (0.5%): {phidichvu:N0} VND");
            Console.WriteLine($"So tien VND tinh doi: {tienthucte:N0} VND");
            Console.WriteLine($"So tien {donvitien} nhan duoc: {tienNgoaite:F2} {donvitien} ");
        }
    }
}
