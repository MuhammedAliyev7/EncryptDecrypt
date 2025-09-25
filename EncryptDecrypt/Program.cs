using System;
using System.IO;
using System.Threading;

class XORFileProcessor
{
    static bool cancel = false;

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("<< XOR Encrypt / Decrypt Console App >>\n");

        while (true)
        {
            // Fayl seçimi
            string path;
            while (true)
            {
                Console.Write("Fayl yolunu daxil et: ");
                path = Console.ReadLine() ?? "";
                if (File.Exists(path)) break;
                Console.WriteLine(" Fayl tapılmadı, yenidən yaz.");
            }

            // Encrypt / Decrypt seçimi
            string mode;
            while (true)
            {
                Console.Write("Encrypt (E) / Decrypt (D): ");
                mode = (Console.ReadLine() ?? "").Trim().ToLower();
                if (mode == "e" || mode == "d") break;
            }

            // Açar
            byte key;
            while (true)
            {
                Console.Write("Açar (0-255): ");
                if (byte.TryParse(Console.ReadLine(), out key)) break;
            }

            // Çıxış fayl adı
            string outPath = mode == "e" ? path + ".enc" : path + ".dec";

            // Faylı oxu
            byte[] data = File.ReadAllBytes(path);
            byte[] result = new byte[data.Length];

            cancel = false;
            Console.WriteLine("\nProses başladı.. Cancel üçün [C] bas.");

            Thread cancelThread = new Thread(() =>
            {
                while (true)
                {
                    if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.C)
                    {
                        cancel = true;
                        break;
                    }
                }
            });
            cancelThread.Start();

            bool completed = true;
            for (int i = 0; i < data.Length; i++)
            {
                if (cancel)
                {
                    completed = false;
                    break;
                }

                result[i] = (byte)(data[i] ^ key);

                if (i % (data.Length / 100 == 0 ? 1 : data.Length / 100) == 0)
                {
                    int percent = (int)((i * 100L) / data.Length);
                    Console.Write($"\rYüklənir.. {percent}%");
                }
            }

            Console.WriteLine();

            if (completed)
            {
                File.WriteAllBytes(outPath, result);
                Console.WriteLine($" Tamamlandı. Yeni fayl: {outPath}");
            }
            else
            {
                Console.WriteLine(" Proses dayandırıldı. Fayl dəyişdirilmədi.");
            }

            Console.Write("\nDavam et (Enter) / Çıx (X): ");
            if ((Console.ReadLine() ?? "").Trim().ToLower() == "x") break;

            Console.WriteLine("\n----------------------------\n");
        }
    }
}
