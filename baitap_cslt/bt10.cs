using System;
using System.Collections.Generic;
using System.Text;

namespace baitap_cslt
{
    internal class _10
    {
        enum StockStatus
        {
            OutOfStock,
            LowStock,
            InStock,
            Discontinued
        }

        static void Main()
        {
            string maSanPham = "KB-09";
            string tenSanPham = "Ban phim Co Akko";

            Console.Write("So luong ton kho: ");
            string inputQuantity = Console.ReadLine();

            int? quantity;

            if (inputQuantity == "null")
            {
                quantity = null;
            }
            else
            {
                quantity = int.Parse(inputQuantity);
            }

            int minThreshold = 10;

            Console.Write("Restock Date (dd/MM/yyyy): ");
            string inputRestockDate = Console.ReadLine();

            DateTime? restockDate;

            if (inputRestockDate == "null")
            {
                restockDate = null;
            }
            else
            {
                restockDate = DateTime.ParseExact(inputRestockDate, "dd/MM/yyyy", null);
            }

            int soLuongHienThi = quantity ?? 0;

            StockStatus trangThaiKho;

            if (quantity == null || quantity == 0)
            {
                trangThaiKho = StockStatus.OutOfStock;
            }
            else if (quantity < minThreshold)
            {
                trangThaiKho = StockStatus.LowStock;
            }
            else
            {
                trangThaiKho = StockStatus.InStock;
            }

            string duKienNhapHang =
                restockDate?.ToString("dd/MM/yyyy") ?? "Chua co lich nhap hang";

            Console.WriteLine($"San pham: {tenSanPham} (Ma: {maSanPham})");
            Console.WriteLine($"So luong ton kho: {quantity} (Chua kiem ke)");
            Console.WriteLine($"Restock Date: {restockDate}");
            Console.WriteLine($"So luong hien thi: {soLuongHienThi} (Canh bao: Du lieu trong)");
            Console.WriteLine($"Trang thai kho: {trangThaiKho} (Het hang)");
            Console.WriteLine($"Du kien nhap hang: {duKienNhapHang}");

        }
    }
}

