using System;
using System.Collections.Generic;
using System.Text;

namespace baitap_cslt
{
    internal class bt5
    {
        enum DiemChu
        {
            A, 
            B, 
            C, 
            D, 
            F
        }
        static void Main()
        {
            Console.Write("C# (4TC): ");
            double diemC = double.Parse(Console.ReadLine());
            
            Console.Write("Toán (3 TC): ");
            double diemtoan = double.Parse(Console.ReadLine());
            
            Console.Write("Tiếng Anh (2 TC): ");
            double diemanh = double.Parse(Console.ReadLine());

            double tongdiem = diemC * 4 + diemtoan * 3 + diemanh * 2;
            double scoreAvg = tongdiem / 9;
            DiemChu diemchu;
            double gpa; //4.0,3.0,...
            string xeploai; //Kha,trungbinh,...

            if (scoreAvg >= 8.5)
            {
                diemchu = DiemChu.A;
                gpa = 4.0;
                xeploai = "Xuat sac / Gioi";
            }
            else if (scoreAvg >= 7.0)
            {
                diemchu = DiemChu.B;
                gpa = 3.0;
                xeploai = "Kha";
            }
            else if (scoreAvg >=5.5)
            {
                diemchu = DiemChu.C;
                gpa = 2.0;
                xeploai = "Trung binh";
            }
            else if (scoreAvg >=4.0)
            {
                diemchu = DiemChu.D;
                gpa = 1.0;
                xeploai = "Yeu";
            }
            else
            {
                diemchu = DiemChu.F;
                gpa = 0.0;
                xeploai = "Kem (Truot)";
            }
            Console.WriteLine($"Diem TB Thang 10: {scoreAvg:F2}");
            Console.WriteLine($"Diem Chu Quy Doi: {diemchu}");
            Console.WriteLine($"Diem GPA Thang 4: {gpa:F1}");
            Console.WriteLine($"Xep Loai Hoc Luc: {xeploai}");

        }
    }
}
