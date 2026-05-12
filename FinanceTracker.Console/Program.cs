using System;
using System.Globalization;
using FinanceTracker.Core.Entities;
using FinanceTracker.Data.Repositories;
using FinanceTracker.Service;

namespace FinanceTracker
{
    class Program
    {
        static async Task Main(string[] args)
        {
            string connString = "Host=localhost;Port=5432;Database=FinanceDB;Username=postgres;Password=1234";

            var repo = new PostgresTransactionRepository(connString);
            var financeService = new FinanceService(repo);

            Thread.CurrentThread.CurrentCulture = new CultureInfo("tr-TR");

            while (true) { 
                Console.Clear();

                decimal bakiye = await financeService.GetTotalBalanceAsync();

                Console.WriteLine("========================================");
                Console.WriteLine($"   CÜZDAN ÖZETİ: {bakiye:C2}   ");
                Console.WriteLine("========================================");
                Console.WriteLine("1) İşlem Ekle (Gelir veya Gider)");
                Console.WriteLine("2) Harcama Raporu (Kategori Bazlı)");
                Console.WriteLine("3) Tüm Hareketleri Listele");
                Console.WriteLine("0) Çıkış");
                Console.Write("\nSeçiminiz: ");

                string secim = Console.ReadLine();

                if (secim == "0") break;

                switch (secim)
                {
                    case "1":
                        await IslemEkleUI(repo);
                        break;
                    case "2":
                        await RaporGosterUI(financeService);
                        break;
                    case "3":
                        await ListeleUI(repo);
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim! Lütfen tekrar deneyin.");
                        Console.ReadKey();
                        break;
                }

            }

            async Task IslemEkleUI(PostgresTransactionRepository repo)
            {
                Console.Clear();
                Console.WriteLine("--- YENİ İŞLEM EKLE ---");
                Console.WriteLine("Kategoriler: 1:Maaş(I), 2:Market(E), 3:Kira(E), 4:Yan Gelir(I)");

                Console.Write("Kategori ID: ");
                int catId = int.Parse(Console.ReadLine());

                Console.Write("Miktar (Örn: 500,50): ");
                decimal miktar = decimal.Parse(Console.ReadLine());

                Console.Write("Açıklama: ");
                string desc = Console.ReadLine();

                var yeniIslem = new Transaction
                {
                    CategoryId = catId,
                    Amount = miktar,
                    Description = desc,
                    TransactionDate = DateTime.Now
                };

                await repo.AddAsync(yeniIslem);
                Console.WriteLine("\nİşlem başarıyla kaydedildi!");
                Console.WriteLine("Devam etmek için Enter'a basın...");
                Console.ReadLine();
            }

            async Task RaporGosterUI(FinanceService service)
            {
                Console.Clear();
                Console.WriteLine("--- KATEGORİ BAZLI HARCAMA RAPORU ---");

                var rapor = await service.GetExpenseByCategoryAsync();

                if (rapor.Count == 0)
                {
                    Console.WriteLine("Henüz harcama kaydı bulunamadı.");
                }
                else
                {
                    foreach (var item in rapor)
                    {
                        Console.WriteLine($"{item.Key}: {item.Value:C2}");
                    }
                }

                Console.WriteLine("\nAna menü için Enter...");
                Console.ReadLine();
            }

            async Task ListeleUI(PostgresTransactionRepository repo)
            {
                Console.Clear();
                Console.WriteLine("--- TÜM HAREKETLER ---");
                var liste = await repo.GetTransactionsWithCategoriesAsync();

                foreach (var t in liste)
                {
                    // Kategori tipine göre başına + veya - koyalım
                    string isaret = t.Category.Type.ToString() == "Income" ? "+" : "-";
                    Console.WriteLine($"{t.TransactionDate.ToShortDateString()} | {t.Category.Name,-10} | {isaret}{t.Amount,10:C2} | {t.Description}");
                }

                Console.WriteLine("\nAna menü için Enter...");
                Console.ReadLine();
            }


        }
    }
}