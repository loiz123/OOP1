using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

struct HangHoa
{
    public string MaHang;
    public string TenHang;
    public int SoLuong;
    public double DonGia;
}

class Program
{
    static List<HangHoa> dsHang = new List<HangHoa>();
    static List<HangHoa> gioHang = new List<HangHoa>();

    // Nhập 1 mặt hàng
    static HangHoa NhapHang()
    {
        HangHoa h = new HangHoa();

        Console.Write("Nhập mã hàng: ");
        h.MaHang = Console.ReadLine();

        Console.Write("Nhập tên hàng: ");
        h.TenHang = Console.ReadLine();

        Console.Write("Nhập số lượng: ");
        h.SoLuong = int.Parse(Console.ReadLine());

        Console.Write("Nhập đơn giá: ");
        h.DonGia = double.Parse(Console.ReadLine());

        return h;
    }

    // In 1 mặt hàng
    static void InHang(HangHoa h)
    {
        Console.WriteLine($"{h.MaHang,-10} {h.TenHang,-20} {h.SoLuong,-10} {h.DonGia,-10}");
    }

    // In toàn bộ hàng hóa
    static void InDSHang()
    {
        Console.WriteLine("Mã hàng   Tên hàng             Số lượng  Đơn giá");
        foreach (HangHoa h in dsHang)
        {
            InHang(h);
        }
    }

    // Tìm kiếm theo tên
    static void TimTheoTen(string ten)
    {
        bool found = false;
        foreach (HangHoa h in dsHang)
        {
            if (h.TenHang.ToLower().Contains(ten.ToLower()))
            {
                InHang(h);
                found = true;
            }
        }
        if (!found)
            Console.WriteLine("Không tìm thấy hàng!");
    }

    // Liệt kê theo khoảng giá
    static void LietKeTheoGia(double min, double max)
    {
        List<HangHoa> temp = new List<HangHoa>();

        foreach (HangHoa h in dsHang)
        {
            if (h.DonGia >= min && h.DonGia <= max)
            {
                temp.Add(h);
            }
        }

        if (temp.Count == 0)
        {
            Console.WriteLine("Không có hàng nào thuộc khoảng giá này");
        }
        else
        {
            foreach (HangHoa h in temp)
            {
                InHang(h);
            }
        }
    }

    // Thêm vào giỏ hàng
    static void ThemVaoGio(string ma, int sl)
    {
        foreach (HangHoa h in dsHang)
        {
            if (h.MaHang == ma && h.SoLuong >= sl)
            {
                HangHoa item = h;
                item.SoLuong = sl;
                gioHang.Add(item);
                Console.WriteLine("Đã thêm vào giỏ hàng!");
                return;
            }
        }
        Console.WriteLine("Không thêm được vào giỏ!");
    }

    // Thanh toán
    static void ThanhToan()
    {
        double tong = 0;
        Console.WriteLine("HÀNG TRONG GIỎ:");
        foreach (HangHoa h in gioHang)
        {
            double tien = h.SoLuong * h.DonGia;
            tong += tien;
            Console.WriteLine($"{h.TenHang} - SL: {h.SoLuong} - Thành tiền: {tien}");
        }
        Console.WriteLine("TỔNG TIỀN: " + tong);
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        int chon;

        do
        {
            Console.Clear();
            Console.WriteLine("===== MENU =====");
            Console.WriteLine("1. Thêm hàng hóa");
            Console.WriteLine("2. In danh sách hàng");
            Console.WriteLine("3. Tìm hàng theo tên");
            Console.WriteLine("4. Liệt kê theo khoảng giá");
            Console.WriteLine("5. Thêm vào giỏ hàng");
            Console.WriteLine("6. Thanh toán");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn: ");

            if (!int.TryParse(Console.ReadLine(), out chon))
            {
                Console.WriteLine("Lựa chọn không hợp lệ!");
                Console.ReadKey();
                continue;
            }

            Console.Clear();

            switch (chon)
            {
                case 1:
                    dsHang.Add(NhapHang());
                    break;

                case 2:
                    InDSHang();
                    break;

                case 3:
                    Console.Write("Nhập tên cần tìm: ");
                    TimTheoTen(Console.ReadLine());
                    break;

                case 4:
                    Console.Write("Giá min: ");
                    double min = double.Parse(Console.ReadLine());
                    Console.Write("Giá max: ");
                    double max = double.Parse(Console.ReadLine());
                    LietKeTheoGia(min, max);
                    break;

                case 5:
                    Console.Write("Nhập mã hàng: ");
                    string ma = Console.ReadLine();
                    Console.Write("Nhập số lượng: ");
                    int sl = int.Parse(Console.ReadLine());
                    ThemVaoGio(ma, sl);
                    break;

                case 6:
                    ThanhToan();
                    break;

                case 0:
                    Console.WriteLine("Thoát chương trình...");
                    break;

                default:
                    Console.WriteLine("Chức năng không tồn tại!");
                    break;
            }

            if (chon != 0)
            {
                Console.WriteLine("\nNhấn phím bất kỳ để tiếp tục...");
                Console.ReadKey();
            }

        } while (chon != 0);
    }

}
