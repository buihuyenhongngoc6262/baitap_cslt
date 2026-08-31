using System;
using System.Collections.Generic;
using System.Text;

namespace baitap_cslt
{
    internal class bt8
    {
        static void Main()
        {
            string otpHeThong = "839201";
            DateTime creationTime = DateTime.Now;

            Console.Write("Ma OTP nhan duoc: ");
            string otpNhap = Console.ReadLine();

            Console.Write("Thoi gian troi qua (phut giay): ");
            string[] thoiGianNhap = Console.ReadLine().Split(' ');

            int soPhut = int.Parse(thoiGianNhap[0]);
            int soGiay = int.Parse(thoiGianNhap[1]);

            DateTime verificationTime = creationTime.AddMinutes(soPhut).AddSeconds(soGiay);

            TimeSpan thoiGian = verificationTime - creationTime;

            bool dungDinhDang = otpNhap.Length == 6 && int.TryParse(otpNhap, out _);

            bool dungMa = otpNhap == otpHeThong;

            bool conHieuLuc = thoiGian.TotalMinutes <= 5;


            Console.WriteLine($"Thoi gian troi qua: {thoiGian.Minutes} phut {thoiGian.Seconds} giay");

            if (dungDinhDang && dungMa && conHieuLuc)
            {
                Console.WriteLine("Trang thai xac thuc: THANH CONG - Giao dich da duoc phe duyet.");
            }
            else if (!dungDinhDang)
            {
                Console.WriteLine("Trang thai xac thuc: LOI - Dinh dang khong hop le.");
            }
            else if (!dungMa)
            {
                Console.WriteLine("Trang thai xac thuc: LOI - Ma sai.");
            }
            else
            {
                Console.WriteLine("Trang thai xac thuc: LOI - Het han OTP.");

            }
        }
    }

}
