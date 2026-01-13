using System;
using System.IO;
using System.Text;

namespace HexViewerApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Önce test için bir dosya oluşturalım (fotoğraftaki gibi okuyacak bir dosya)
            string numeFisier = "test_tema.txt";
            string text = "Salut! Aceasta este tema mea la ASC. Programul citeste acest fisier.";
            File.WriteAllText(numeFisier, text);

            // 2. Kaç sütun olacağını belirliyoruz (Fotoğrafta 16 tane var)
            int octetiPeRand = 16;

            try
            {
                // Dosyayı okuyup ekrana basan fonksiyonu çağırıyoruz
                AfisareHexViewer(numeFisier, octetiPeRand);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Eroare: " + ex.Message);
            }

            Console.WriteLine("\nApasa orice tasta pentru a inchide...");
            Console.ReadKey();
        }

        static void AfisareHexViewer(string caleFisier, int octetiPeRand)
        {
            byte[] buffer = new byte[octetiPeRand];
            int citite;
            long offset = 0;

            using (FileStream fs = new FileStream(caleFisier, FileMode.Open, FileAccess.Read))
            {
                while ((citite = fs.Read(buffer, 0, buffer.Length)) > 0)
                {
                    // ADRES KISMI (Sol sütun)
                    Console.Write($"{offset:X8}: ");

                    // HEX KISMI (Orta sütun)
                    for (int i = 0; i < octetiPeRand; i++)
                    {
                        if (i < citite)
                            Console.Write($"{buffer[i]:X2} ");
                        else
                            Console.Write("   "); // Boşlukları doldur
                    }

                    Console.Write(" | ");

                    // METİN KISMI (Sağ sütun)
                    for (int i = 0; i < citite; i++)
                    {
                        char c = (char)buffer[i];
                        if (char.IsControl(c)) Console.Write(".");
                        else Console.Write(c);
                    }

                    Console.WriteLine();
                    offset += citite;
                }
            }
        }
    }
}