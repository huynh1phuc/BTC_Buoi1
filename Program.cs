#region Giao diện
while (true)
{
    Console.WriteLine("Chọn bài muốn thực hiện (1 - 10), gõ 'all' để chạy tất cả hoặc gõ 'exit' để thoát:");
    string choice = Console.ReadLine();
    switch(choice)
    {
        case "1": Bai1(); break;
        case "2": Bai2(); break;
        case "3": Bai3(); break;
        case "4": Bai4(); break;
        case "5": Bai5();break;
        case "6": Bai6(); break;
        case "7": Bai7(); break;
        case "8": Bai8(); break;
        case "9": Bai9(); break;
        case "10": Bai10(); break;
        case "all":
            for (int i = 1; i <= 10; i++)
            {
                switch (i)
                {
                    case 1: Bai1(); break;
                    case 2: Bai2(); break;
                    case 3: Bai3(); break;
                    case 4: Bai4(); break;
                    case 5: Bai5();break;
                    case 6: Bai6(); break;
                    case 7: Bai7(); break;
                    case 8: Bai8(); break;
                    case 9: Bai9(); break;
                    case 10: Bai10(); break;
                }
                Console.WriteLine();
            }
            break;
        case "exit":
            return;
        default:
            Console.WriteLine("Lựa chọn không hợp lệ. Vui lòng chọn từ 1 đến 10 hoặc gõ 'all' để chạy tất cả hoặc gõ 'exit' để thoát.");
            break;
    }
}
#endregion

#region Bài 1
static void Bai1()
{
    // input: số ngày (int)
    Console.WriteLine("Bài 1: Tính số ngày trong tuần và số ngày lẻ");
    Console.WriteLine("Nhập số ngày:");
    int soNgay = Convert.ToInt32(Console.ReadLine());
    // process: chuyển số ngày sang số tuần: số ngày / 7, bao nhiêu ngày lẻ còn lại chia lấy dư cho 7
    // output: in ra số tuần và số ngày lẻ còn lại
    Console.WriteLine($"{soNgay / 7} tuần và {soNgay % 7} ngày");
}
#endregion

#region Bài 2
static void Bai2()
{
    Console.WriteLine(@"Bài 2: Tổng giá trị đơn hàng");
    // input: giá trị đơn hàng (decimal), phầm trăm giảm giá (decimal)
    Console.WriteLine(@"Nhập giá trị đơn hàng:");
    decimal gia = Convert.ToDecimal(Console.ReadLine());
    Console.WriteLine("Nhập % giảm giá:");
    decimal phanTram = Convert.ToDecimal(Console.ReadLine());
    // process: Số tiền giảm giá : giá * phần trăm giảm giá, Số tiền phải thanh toán: giá - số tiền giảm giá
    // output: Số tiền giảm giá và tổng số tiền phải thanh toán
    Console.WriteLine($"Số tiền giảm giá là {(gia*phanTram)/100} và tổng số tiền phải thanh toán là {gia - (gia*phanTram)/100}");
}
#endregion

#region Bài 3
static void Bai3()
{
    Console.WriteLine("Bài 3: Chuyển đổi thời gian từ phút sang giờ và phút");
    // input: phút (double)
    Console.WriteLine("Nhập phút:");
    int phut = Convert.ToInt32(Console.ReadLine());
    // process: Đổi từ phút sang giờ: / 60, phút còn lại chia lấy dư cho 60
    // output: in ra số giờ và số phút 
    Console.WriteLine($"{phut/60} giờ và {phut%60} phút");
}
#endregion

#region Bài 4
static void Bai4()
{
    Console.WriteLine("Bài 4: Tính tổng số tiền sau khi cộng thêm VAT");
    // input: số tiền gốc (decimal), VAT (decimal)
    Console.WriteLine("Nhập số tiền gốc:");
    decimal tien = Convert.ToDecimal(Console.ReadLine());
    Console.WriteLine("Nhập VAT:");
    decimal VAT = Convert.ToDecimal(Console.ReadLine());
    // process: Tổng số tiền = số tiền gốc * (1 + VAT/100)
    // output: in ra tổng số tiền
    Console.WriteLine($"Tổng số tiền sau khi đã cộng thuế: {tien * (1 + (VAT/100))}");
}
#endregion

#region Bài 5
static void Bai5()
{
    Console.WriteLine("Bài 5: Chuyển đổi đơn vị tiền tệ");
    // input: USD (decimal), Tỉ giá chuyển đổi (decimal)
    Console.WriteLine("Nhập USD:");
    decimal usd = Convert.ToDecimal(Console.ReadLine());
    Console.WriteLine("Nhập tỉ giá chuyển đổi:");
    decimal tiGia = Convert.ToDecimal(Console.ReadLine());
    // process: USD * tỉ giá
    // output: Số tiền VND
    Console.WriteLine($"Số tiền tương ứng: {usd * tiGia} (VND)");
}
#endregion

#region Bài 6
static void Bai6()
{
    Console.WriteLine("Bài 6: Tính số dư sau khi rút tiền từ tài khoản");
    // input: Số dư tài khoản (decimal), Số tiền muốn rút (decimal)
    Console.WriteLine("Nhập số dư tài khoản:");
    decimal soDu = Convert.ToDecimal(Console.ReadLine());
    Console.WriteLine("Nhập số tiền muốn rút:");
    decimal soTienRut = Convert.ToDecimal(Console.ReadLine());
    // process: Số dư còn lại: Số dư tài khoản - Số tiền muốn rút
    // output: in ra số dư tài khoản
    Console.WriteLine($"Số dư còn lại sau khi rút tiền: {soDu - soTienRut}");
}
#endregion

#region Bài 7
static void Bai7()
{
    Console.WriteLine("Bài 7: Tính tốc độ trung bình");
    // input: quãng đường (double), thời gian (double)
    Console.WriteLine("Nhập quãng đường đã đi (km):");
    double s = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Nhập thời gian đã đi (h):");
    double t = Convert.ToDouble(Console.ReadLine());
    // process: vận tốc trung bình= quãng đường / thời gian
    // output: Vận tốc trung bình
    Console.WriteLine($"Vận tốc trung bình: {s / t} (km/h)");
}
#endregion

#region Bài 8
static void Bai8()
{
    Console.WriteLine("Bài 8: Tỉnh tỉ lệ phần trăm");
    // input: số (double), tổng số (double)
    Console.WriteLine("Nhập một số:");
    double n = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Nhập tổng số:");
    double tong = Convert.ToDouble(Console.ReadLine());
    // process: tỉ lệ phần trăm: (số / tổng số) * 100
    // output: in ra tỉ lệ phần trăm
    Console.WriteLine($"Tỉ lệ phần trăm của số {n} trong tổng số {tong} là: {(n / tong)*100}%");
}
#endregion

#region Bài 9
static void Bai9()
{
    Console.WriteLine("Bài 9: Chuyển đổi từ km/h sang m/s");
    // input: vận tốc (km/h) (double)
    Console.WriteLine("Nhập vận tốc (km/h):");
    double v = Convert.ToDouble(Console.ReadLine());
    // process: vận tốc (m/s) = vận tốc (km/h) / 3,6
    // output: in ra vận tốc (m/s)
    Console.WriteLine($"Vận tốc tương ứng là: {v / 3.6} (m/s)");
}
#endregion

#region Bài 10
static void Bai10()
{
    Console.WriteLine("Bài 10: Tính lượng calo tiêu thụ");
    // input: Số phút tập thể dục (int), chọn loại hình tập thể dục (string)
    Console.WriteLine("Nhập số phút đã tập thể dục:");
    int phut = Convert.ToInt32(Console.ReadLine());
    double caloGiaDinh = 0;
    while(true)
    {
        Console.WriteLine(@"Chọn loại hình tập thể dục:
        1. Chạy bộ (11 calo/phút)
        2. Đạp xe (14 calo/phút
        3. Bơi lội (20 calo/phút)");
        string loai = Console.ReadLine();
        switch(loai)
            {
                case "1": caloGiaDinh = 11; break;
                case "2": caloGiaDinh = 14; break;
                case "3": caloGiaDinh = 20; break;
                default: 
                    Console.WriteLine("Loại hình không hợp lệ, vui lòng chọn từ 1 -> 3");
                    continue;
        }
        break;
    }
    // process: calo tiêu thụ = hệ số calo giả định * số phút
    // output: Lượng calo tiêu thụ
    Console.WriteLine($"Lượng calo tiêu thụ là: {phut * caloGiaDinh} calo");
}
#endregion