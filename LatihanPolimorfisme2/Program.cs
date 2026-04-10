BankTransfer bankTransfer = new BankTransfer();
EWallet eWallet = new EWallet();
Kartukredit kartuKredit = new Kartukredit();

Console.WriteLine("---Simulasi Check Out---");
Console.WriteLine("Pilih Metode");
Console.WriteLine("1.BankTransfer \n2. 2.eWallet \n3. 3.KartuKredit");
Console.WriteLine("Pilihan Anda (1/2/3): ");
string pilihan = Console.ReadLine();

switch (pilihan)
{
    case "1":
        BankTransfer BankTransfer = new BankTransfer();
        bankTransfer.Bayar(10000);
        break;
    case "2":
        EWallet eWallet1 = new EWallet();
        eWallet.Bayar(10000);
        break;
    case "3":
        Kartukredit kartuKredit1 = new Kartukredit();
        kartuKredit.Bayar(10000);
        break;
    default:
        Console.WriteLine("Pilihan Invalid");
        break;
}        


class MetodePembayaran
{
    public virtual void Bayar(int jumlah)
    {
        Console.WriteLine($"Segera lakukan pembayaran sebesar Rp {jumlah}");
    }
}

class BankTransfer : MetodePembayaran
{
    public override void Bayar(int jumlah)
    {
        Console.WriteLine($"Silahkan transfer sejumlah {jumlah} ke nomor rekening 22050912345");
    }
}

class EWallet : MetodePembayaran
{
    public override void Bayar(int jumlah)
    {
        Console.WriteLine($"Saldo terpotong sejumlah Rp {jumlah}");
    }
}

class Kartukredit : MetodePembayaran
{
    public override void Bayar(int jumlah)
    {
        Console.WriteLine($"Transaksi sebanyak Rp {jumlah} berhasil dilakukan");
    }
} 