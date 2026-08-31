using System;
using System.Collections.Generic;
using System.Text;

namespace baitap_cslt
{
    internal class bt9
    {
        static void Main()
        {
            Console.Write("Luong Gross: ");
            decimal luongGross = decimal.Parse(Console.ReadLine());

            Console.Write("So nguoi phu thuoc: ");
            int soNguoiPhuThuoc = int.Parse(Console.ReadLine());
            decimal baoHiem = luongGross * 0.105m;
            decimal thuNhapChiuThue = luongGross - baoHiem - 11000000m - soNguoiPhuThuoc * 4400000m;
            bool coThuNhapChiuThue = thuNhapChiuThue > 0;

            if (!coThuNhapChiuThue)
            {
                thuNhapChiuThue = 0;
            }

            decimal thueTNCN = 0;

            if (thuNhapChiuThue <= 5000000m)
            {
                thueTNCN = thuNhapChiuThue * 0.05m;
            }
            else if (thuNhapChiuThue <= 10000000m)
            {
                thueTNCN = 5000000m * 0.05m + (thuNhapChiuThue - 5000000m) * 0.10m;
            }
            else if (thuNhapChiuThue <= 18000000m)
            {
                thueTNCN = 5000000m * 0.05m + 5000000m * 0.10m + (thuNhapChiuThue - 10000000m) * 0.15m;
            }
            else
            {
                thueTNCN = 5000000m * 0.05m + 5000000m * 0.10m + 8000000m * 0.15m + (thuNhapChiuThue - 18000000m) * 0.20m;
            }
            decimal luongNet = luongGross - baoHiem - thueTNCN;

            Console.WriteLine($"Giam tru Bao hiem (10.5%): {baoHiem:N0} VND");
            Console.WriteLine($"Thu nhap chiu thue: {thuNhapChiuThue:N0} VND");
            Console.WriteLine($"Thue TNCN phai nop: {thueTNCN:N0} VND");
            Console.WriteLine($"LUONG NET THUC NHAN: {luongNet:N0} VND");
        }
    }
}
