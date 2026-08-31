using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace baitap_cslt
{
    internal class bt6
    {
     
    static void Main()
        {
            Console.Write("Nhap ho ten tho: ");
            string hoten = Console.ReadLine();
            hoten = hoten.Trim();
            string[] tu =hoten.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < tu.Length; i++)
            {
                tu[i] = tu[i].ToLower();
                tu[i] = tu[i].Substring(0,1).ToUpper() + tu[i].Substring(1);
            }
            string hotenchuanhoa = string.Join(" ", tu);
            string ho = tu[0];
            string ten = tu[tu.Length - 1];
            string tendem = "";
            if (tu.Length >2)
            {
                tendem = string.Join("", tu, 1, tu.Length - 2);
            }
     
            string username = ten.ToLower() + "." + ho.ToLower() +tendem.ToLower();
            string email = username + "@company.edu.vn";

            Console.WriteLine($"Ho ten chuan hoa: {hotenchuanhoa}");
            Console.WriteLine($"Ho: {ho} | Ten đem: {tendem} | Ten: {ten}");
            Console.WriteLine($"Username tao tu đong: {username}");
            Console.WriteLine($"Email cap phat: {email}");
        }
    }
}
