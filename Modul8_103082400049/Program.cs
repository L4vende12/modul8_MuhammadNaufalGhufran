using System;

class Program
{
    static void Main(string[] args)
    {
        ConfigLoader loader = new ConfigLoader();
        BankTransferConfig cfg = loader.config;

        if (cfg.lang == "en")
            Console.Write("Please insert the amount of money to transfer: ");
        else
            Console.Write("Masukkan jumlah uang yang akan di-transfer: ");

        int nominal = int.Parse(Console.ReadLine());

        int fee = (nominal <= cfg.transfer.threshold) ? cfg.transfer.low_fee : cfg.transfer.high_fee;
        int total = nominal + fee;

        if (cfg.lang == "en")
        {
            Console.WriteLine($"Transfer fee = {fee}");
            Console.WriteLine($"Total amount = {total}");
            Console.WriteLine("Select transfer method:");
        }
        else
        {
            Console.WriteLine($"Biaya transfer = {fee}");
            Console.WriteLine($"Total biaya = {total}");
            Console.WriteLine("Pilih metode transfer:");
        }

        for (int i = 0; i < cfg.methods.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {cfg.methods[i]}");
        }

        string confirmToken = (cfg.lang == "en") ? cfg.confirmation.en : cfg.confirmation.id;
        if (cfg.lang == "en")
            Console.Write($"Please type \"{confirmToken}\" to confirm the transaction: ");
        else
            Console.Write($"Ketik \"{confirmToken}\" untuk mengkonfirmasi transaksi: ");

        string inputConfirm = Console.ReadLine();

        if (inputConfirm == confirmToken)
        {
            Console.WriteLine(cfg.lang == "en" ? "The transfer is completed" : "Proses transfer berhasil");
        }
        else
        {
            Console.WriteLine(cfg.lang == "en" ? "Transfer is cancelled" : "Transfer dibatalkan");
        }
    }
}