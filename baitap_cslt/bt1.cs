using System;
using System.Collections.Generic;
using System.Text;

namespace baitap_cslt
{
    internal class bt1
    {
        static void Main()
        {
            Console.Write("Nhap chi so dien cu: ");
            int chisocu = int.Parse(Console.ReadLine());

            Console.Write("Nhap chi so dien moi: ");
            int chisomoi = int.Parse(Console.ReadLine());

            if (chisomoi<chisocu)
            {
                Console.WriteLine("Chi so moi khong hop le");
            }
            else
            {
                int soKwh = chisomoi - chisocu;
                Console.WriteLine($"So dien tieu thu: {soKwh} kWh");
                decimal tiendien = 0;
                if (soKwh <= 50) //bac 1
                {
                    tiendien = soKwh * 1806m;
                }
                else if (soKwh <= 100) //bac 2
                {
                    tiendien = 50 * 1806m + (soKwh - 50) * 1866m;
                }  
                else if(soKwh <=200) //bac 3
                {
                    tiendien = 50 * 1806m + 50 * 1866m + (soKwh - 100) * 2167m;
                }
                else if(soKwh <= 300) //bac 4
                {
                    tiendien = 50 * 1806m + 50 * 1866m + 100 * 2167m + (soKwh - 200) * 2729m;
                }
                else //bac 5
                {
                    tiendien = 50 * 1806m + 50 * 1866m + 100 * 2167m + 100 * 2729m + (soKwh - 300) * 3050m;
                }
                decimal vat = tiendien * 0.08m;
                decimal tongtien = vat + tiendien;
                Console.WriteLine($"Tien dien chua thue: {tiendien:N0} VND");
                Console.WriteLine($"Thue VAT (8%): {vat:N0} VND");
                Console.WriteLine($"Tong thanh toan: {tongtien:N0} VND");
            }
           
        }
    }
}
