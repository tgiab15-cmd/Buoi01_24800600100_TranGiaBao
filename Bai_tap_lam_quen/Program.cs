using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

int a = NhapSoNguyen("Nhập số nguyên a: ");
int b = NhapSoNguyen("Nhập số nguyên b: ");
int c = NhapSoNguyen("Nhập số nguyên c: ");

// 1. Tính tổng, tích 3 số (dùng long cho tích để tránh tràn số khi nhập số lớn)
long tong = (long)a + b + c;
long tich = (long)a * b * c;

// 2. Tính trung bình cộng 3 số (ép kiểu double để giữ phần thập phân)
double trungBinhCong = tong / 3.0;

// 3. Tìm giá trị lớn nhất và nhỏ nhất
int max = Math.Max(a, Math.Max(b, c));
int min = Math.Min(a, Math.Min(b, c));

Console.WriteLine("\n--- KẾT QUẢ ---");
Console.WriteLine($"1. Tổng 3 số: {tong} | Tích 3 số: {tich}");
Console.WriteLine($"2. Trung bình cộng 3 số: {trungBinhCong:F2}");
Console.WriteLine($"3. Giá trị lớn nhất: {max} | Giá trị nhỏ nhất: {min}");

static int NhapSoNguyen(string loiNhac)
{
    int giaTri;
    while (true)
    {
        Console.Write(loiNhac);
        string? input = Console.ReadLine();

        if (int.TryParse(input?.Trim(), out giaTri))
        {
            return giaTri;
        }

        Console.WriteLine("Lỗi: Giá trị nhập vào không phải là số nguyên hợp lệ. Vui lòng nhập lại!");
    }
}