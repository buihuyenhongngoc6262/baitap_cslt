using System;
using System.Collections.Generic;
using System.Text;

namespace baitap_cslt
{
    internal class bt7cs
    {
        static void Main()
        {
            Console.Write("Quang duong (km): ");
            double quangduong = double.Parse(Console.ReadLine());

            Console.Write("Muc tieu hao (L/100km): ");
            double tieuthunhienlieu = double.Parse(Console.ReadLine());

            Console.Write("Gia xang (VND/lit): ");
            decimal giaxang = decimal.Parse(Console.ReadLine());

            Console.Write("So nguoi di: ");
            int songuoi = int.Parse(Console.ReadLine());
            double tonglitxang = (quangduong / 100) * tieuthunhienlieu;
            decimal tongchiphi = (decimal)tonglitxang * giaxang;
            decimal chiphimoiNguoi = tongchiphi / songuoi;
            decimal chiphimoiNguoiLamTron = Math.Ceiling(chiphimoiNguoi / 1000) * 1000;

            Console.WriteLine($"Tong nhien lieu tieu thu: {tonglitxang:F2} Lit");
            Console.WriteLine($"Tong chi phi xang dau: {tongchiphi:N0} VND");
            Console.WriteLine($"Chi phi moi nguoi: {chiphimoiNguoiLamTron:N0} VND");
        }
    }
}
