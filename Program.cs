
using System;
using System.Collections.Generic;

class Yemek
{
    public string Ad { get; set; }
    public int Fiyat { get; set; }

    public Yemek(string ad, int fiyat)
    {
        Ad = ad;
        Fiyat = fiyat;
    }
}

class Masa
{
    public bool DoluMu { get; set; } = false;
    public List<Yemek> Siparisler = new List<Yemek>();

    public int HesapGetir()
    {
        int toplam = 0;
        foreach (var y in Siparisler)
            toplam += y.Fiyat;
        return toplam;
    }

    public void AdisyonYazdir()
    {
        Console.WriteLine("Sİ ŞARP RESTORANTE");
        Console.WriteLine("");
        Console.WriteLine("");
        foreach (var y in Siparisler)
            Console.WriteLine($"{y.Ad} - {y.Fiyat} TL");

        Console.WriteLine($"Toplam: {HesapGetir()} TL");
    }

    public void Bosalt()
    {
        DoluMu = false;
        Siparisler.Clear();
    }
}

class Restoran
{
    public List<Masa> Masalar = new List<Masa>();
    public Dictionary<string, List<Yemek>> Menu = new Dictionary<string, List<Yemek>>();
    public int ToplamCiro = 0;
    public Dictionary<string, int> SatisRaporu = new Dictionary<string, int>();

    public Restoran()
    {
        for (int i = 0; i < 4; i++)
            Masalar.Add(new Masa());

        Menu["Çorbalar"] = new List<Yemek>()
        {
            new Yemek("Zuppa di pomodoro",590),
            new Yemek("Zuppa di zucca",795),
            new Yemek("Zuppa di lenticchie",685)
        };

        Menu["Başlangıç"] = new List<Yemek>()
        {
            new Yemek("Burrata",1130),
            new Yemek("Carpaccio",1150),
            new Yemek("Seafood salad",2060),
            new Yemek("Tuna tartare",955)
        };

        Menu["Ana Yemek"] = new List<Yemek>()
        {
            new Yemek("Paccheri alla sorrentina",2200),
            new Yemek("Spagetti portofino",2190),
            new Yemek("Rigatoni alla siciliana",2195),
            new Yemek("Risotto veg",1980)
        };
    }

    public void SiparisAl()
    {
        Masa masa = Masalar.Find(m => !m.DoluMu);

        if (masa == null)
        {
            Console.WriteLine("Boş masa yok sorry :( ");
            return;
        }

        masa.DoluMu = true;

        Console.Write("Kaç kişisiniz: ");
        int kisi = int.Parse(Console.ReadLine());

        for (int i = 1; i <= kisi; i++)
        {
            Console.WriteLine($"{i}. kişi siparişi:");
            Console.WriteLine();

            while (true)
            {
                int k = 1;
                List<string> kategoriler = new List<string>(Menu.Keys);

                Console.WriteLine("Kategoriler:");
                foreach (var kat in kategoriler)
                    Console.WriteLine($"{k++}- {kat}");

                int katSecim = int.Parse(Console.ReadLine());
                string seciliKategori = kategoriler[katSecim - 1];

                var yemekler = Menu[seciliKategori];

                for (int j = 0; j < yemekler.Count; j++)
                    Console.WriteLine($"{j + 1}- {yemekler[j].Ad} {yemekler[j].Fiyat} TL");

                int yemekSec = int.Parse(Console.ReadLine());
                Yemek y = yemekler[yemekSec - 1];

                masa.Siparisler.Add(y);

                if (SatisRaporu.ContainsKey(y.Ad))
                    SatisRaporu[y.Ad] = 0;
                SatisRaporu[y.Ad]++;

                Console.Write("Eklemek istedğiniz başka bir şey var mı? (e/h): ");
                string cevap = Console.ReadLine().ToLower();

                if (cevap == "h")
                {
                    Console.Write("Hesabı ister misiniz? (e/h): ");
                    if (Console.ReadLine().ToLower() == "e")
                    {
                        masa.AdisyonYazdir();
                        int hesap = masa.HesapGetir();
                        ToplamCiro += hesap;
                        masa.Bosalt();
                        Console.WriteLine();
                        Console.WriteLine("Buon Appetito Senyorrr");
                        Console.WriteLine();
                        Console.WriteLine();

                    }
                    break;
                }
            }
        }
    }

    public void OdemeAl()
    {
        Console.Write("Masa no (1-4): ");
        int no = int.Parse(Console.ReadLine()) - 1;

        Masa masa = Masalar[no];

        if (!masa.DoluMu)
        {
            Console.WriteLine("Masa boşşş");
            Console.WriteLine();
            return;
        }

        int hesap = masa.HesapGetir();
        Console.WriteLine($"Toplam hesap: {hesap} TL");

        Console.Write("Ödendi mi (e/h): ");
        if (Console.ReadLine().ToLower() == "e")
        {
            ToplamCiro += hesap;
            masa.Bosalt();
            Console.WriteLine("Masa boşaltıldı.");
        }
    }

    public void GunSonu()
    {
        Console.WriteLine("Günsonu");
        Console.WriteLine($"Toplam Ciro: {ToplamCiro} TL");
        Console.WriteLine();

        int max = 0;
        foreach (var s in SatisRaporu.Values)
            if (s > max) max = s;

        Console.WriteLine("En Çok Satılan Yemekler:");
        Console.WriteLine();
        foreach (var s in SatisRaporu)
            if (s.Value == max)
                Console.WriteLine($"{s.Key} - {s.Value} adet");
    }
}
class Program
{
    static void Main()
    {
        Restoran r = new Restoran();

        while (true)
        {
            Console.WriteLine("Sİ ŞARP RESTORANTE ");
            Console.WriteLine("----------------------");
            Console.WriteLine("1-Sipariş Al");
            Console.WriteLine();
            Console.WriteLine("2-Ödeme Al");
            Console.WriteLine();
            Console.WriteLine("3-Günsonui");

            int secim = int.Parse(Console.ReadLine());
            if (secim == 1) r.SiparisAl();
            else if (secim == 2) r.OdemeAl();
            else if (secim == 3) r.GunSonu();

            break;
        }
    }



}

