using Lab01_02;

Console.OutputEncoding = System.Text.Encoding.UTF8;
List<Student> danhSach = new List<Student>();
bool tiepTuc = true;

while (tiepTuc)
{
    Console.Clear();
    Console.WriteLine("===== QUAN LY SINH VIEN =====");
    Console.WriteLine("1. Them sinh vien");
    Console.WriteLine("2. Xuat danh sach sinh vien");
    Console.WriteLine("3. Tim kiem theo ho ten (gan dung)");
    Console.WriteLine("4. Loc theo khoa");
    Console.WriteLine("5. Sap xep theo diem trung binh (giam dan)");
    Console.WriteLine("6. Thong ke theo khoa");
    Console.WriteLine("0. Thoat");
    Console.Write("Chon chuc nang: ");
    string? luaChon = Console.ReadLine()?.Trim();

    switch (luaChon)
    {
        case "1": ThemSinhVien(); break;
        case "2": XuatDanhSach(danhSach); break;
        case "3": TimKiemTheoHoTen(); break;
        case "4": LocTheoKhoa(); break;
        case "5": SapXepTheoDiemTB(); break;
        case "6": ThongKeTheoKhoa(); break;
        case "0": tiepTuc = false; break;
        default: Console.WriteLine("Lua chon khong hop le!"); break;
    }

    if (tiepTuc)
    {
        Console.WriteLine("\nNhan phim bat ky de tiep tuc...");
        Console.ReadKey(true);
    }
}

void ThemSinhVien()
{
    Console.WriteLine("\n--- THEM SINH VIEN ---");

    string maSo;
    while (true)
    {
        maSo = NhapChuoiKhongRong("Ma so: ");
        if (danhSach.Any(x => x.MaSo.Equals(maSo, StringComparison.OrdinalIgnoreCase)))
            Console.WriteLine("=> Ma so da ton tai, vui long nhap ma khac.");
        else
            break;
    }

    string hoTen = NhapChuoiKhongRong("Ho ten: ");
    string khoa = NhapChuoiKhongRong("Khoa: ");
    double diemTB = NhapSoThuc("Diem trung binh (0-10): ", 0, 10);

    Console.Write("So dien thoai (co the bo trong): ");
    string? sdtInput = Console.ReadLine();
    string? soDienThoai = string.IsNullOrWhiteSpace(sdtInput) ? null : sdtInput.Trim();

    danhSach.Add(new Student(maSo, hoTen, khoa, diemTB, soDienThoai));
    Console.WriteLine("=> Them thanh cong!");
}

void XuatDanhSach(IEnumerable<Student> ds)
{
    Console.WriteLine("\n--- DANH SACH SINH VIEN ---");
    if (!ds.Any())
    {
        Console.WriteLine("(Khong co du lieu)");
        return;
    }
    foreach (var sv in ds)
        Console.WriteLine(sv);
}

void TimKiemTheoHoTen()
{
    Console.Write("\nNhap ten can tim: ");
    string tuKhoa = (Console.ReadLine() ?? "").Trim();

    var ketQua = danhSach.Where(x =>
        x.HoTen.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase));
    XuatDanhSach(ketQua);
}

void LocTheoKhoa()
{
    Console.Write("\nNhap khoa can loc: ");
    string khoa = (Console.ReadLine() ?? "").Trim();

    var ketQua = danhSach.Where(x =>
        x.Khoa.Equals(khoa, StringComparison.OrdinalIgnoreCase));
    XuatDanhSach(ketQua);
}

void SapXepTheoDiemTB()
{
    var ketQua = danhSach.OrderByDescending(x => x.DiemTB);
    XuatDanhSach(ketQua);
}

void ThongKeTheoKhoa()
{
    Console.WriteLine("\n--- THONG KE THEO KHOA ---");

    if (!danhSach.Any())
    {
        Console.WriteLine("(Khong co du lieu)");
        return;
    }

    var thongKe = danhSach
        .GroupBy(x => x.Khoa, StringComparer.OrdinalIgnoreCase)
        .Select(g => new
        {
            Khoa = g.Key,
            SoLuong = g.Count(),
            DiemTrungBinh = g.Average(x => x.DiemTB)
        })
        .OrderByDescending(x => x.SoLuong);

    foreach (var nhom in thongKe)
    {
        Console.WriteLine("Khoa: {0,-15} | So luong: {1,3} | Diem TB: {2:0.00}",
            nhom.Khoa, nhom.SoLuong, nhom.DiemTrungBinh);
    }
}

string NhapChuoiKhongRong(string thongBao)
{
    while (true)
    {
        Console.Write(thongBao);
        string? s = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(s))
            return s.Trim();
        Console.WriteLine("=> Khong duoc de trong, nhap lai.");
    }
}

double NhapSoThuc(string thongBao, double min, double max)
{
    while (true)
    {
        Console.Write(thongBao);
        string? input = Console.ReadLine();
        if (double.TryParse(input, out double gtri) && gtri >= min && gtri <= max)
            return gtri;
        Console.WriteLine($"=> Gia tri khong hop le, nhap lai (tu {min} den {max}).");
    }
}