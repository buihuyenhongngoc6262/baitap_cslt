using System;
using System.Collections.Generic;
using System.Text;

namespace baitap_cslt
{
    internal class bt2
    {
        static void Main()
        {
            Console.Write("Chieu cao (m): ");
            double chieucao = double.Parse(Console.ReadLine());

            Console.Write("Can nang (kg): ");
            double cannang = double.Parse(Console.ReadLine());

            double bmi = cannang / Math.Pow(chieucao, 2);
            Console.WriteLine("Chi so BMI cua ban: {0:F2}", bmi);
            if (bmi <18.5)
            {
                Console.WriteLine("Phan loai suc khoe: Thieu can");
            }
            else if (bmi<=23.0)
            {
                Console.WriteLine("Phan loai suc khoe: Binh thuong (Ly tuong)");
            }
            else if (bmi<25.0)
            {
                Console.WriteLine("Phan loai suc khoe: Thua can (Tien beo phi)");
            }
            else
            {
                Console.WriteLine("Phan loai suc khoe: Beo phi");
            }

            double toithieu = 18.5 * Math.Pow(chieucao, 2);
            double toida = 22.9 * Math.Pow(chieucao, 2);

            Console.WriteLine("Khuyen dung: Can nang ly tuong cua ban nen tu {0:F2} kg den {1:F2}", toithieu, toida);

        }
    }
}
