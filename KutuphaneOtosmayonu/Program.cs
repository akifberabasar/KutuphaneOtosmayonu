namespace KutuphaneOtosmayonu
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Kitap> kutuphane = new List<Kitap>();
            List<Uye> uyeler = new List<Uye>();
            List<Kitap> odunckitaplar = new List<Kitap>();



            int aktif = 1;
            while (aktif == 1)
            {

                Console.WriteLine("Kütüphaneye hoşgeldiniz");
                Console.WriteLine("Seçiminizi yapınız");
                Console.WriteLine("---------------------");
                Console.WriteLine("1-Kitap Ekle");
                Console.WriteLine("2-Kitapları Yazdır");
                Console.WriteLine("3- Kitap Ara");
                Console.WriteLine("4- Kitap Sil");
                Console.WriteLine("5-Üye ekle");
                Console.WriteLine("6-Üyeleri Listesle");
                Console.WriteLine("7-Kitap ödünç ver");
                Console.WriteLine("8-Ödünç verilen kitapları listele");
                Console.WriteLine("0-Çıkış");

                int secim = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Seçiminiz:" + secim);
                switch (secim)
                {
                    case 1:
                        Kitap.Kayit(kutuphane);
                        continue;
                    case 2:
                        Kitap.Yazdir(kutuphane);
                        continue;
                    case 3:
                        Kitap.Ara(kutuphane);
                        break;
                    case 4:
                        Kitap.Sil(kutuphane);
                        break;
                    case 5:
                        Uye.Kayit(uyeler);
                        break;
                    case 6:
                        Uye.Listele(uyeler);
                        break;
                    case 7:
                        Uye.OduncVer(uyeler, kutuphane, odunckitaplar);
                        break;
                    case 8:
                        Uye.OduncListele(odunckitaplar);
                        break;
                    case 0:
                        Console.WriteLine("Çıkış yapılıyor.");
                        Thread.Sleep(3000); // düzeltme
                        Console.Clear();
                        Console.WriteLine("Çıkış Yapıldı.");
                        aktif = 0;
                        break;
                    default:
                        Console.WriteLine("Hatalı seçim");
                        continue;
                }


            }
        }



    }
    internal class Kitap
    {


        internal int ISBN;
        internal string ad;
        internal string yazar;
        internal bool durum;

        public static void Kayit(List<Kitap> kitaplar)
        {
            Kitap kitap = new Kitap();

            Console.WriteLine("ISNB numarasıını giriniz:");
            kitap.ISBN = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Kitap adı giriniz:");
            kitap.ad = Console.ReadLine();

            Console.WriteLine("Yazar Adı giriniz:");
            kitap.yazar = Console.ReadLine();


            // yardım alındı
            Console.WriteLine("Kitap Durumu giriniz (true / false):");

            bool girilenDurum;
            if (bool.TryParse(Console.ReadLine(), out girilenDurum))
            {
                kitap.durum = girilenDurum;
            }
            else
            {
                Console.WriteLine("Hatalı giriş! true veya false giriniz.");
            }



            kitaplar.Add(kitap);

        }
        public static void Yazdir(List<Kitap> kitaplar)
        {
            foreach (var item in kitaplar)
            {

                Console.WriteLine("ISBN no : "+item.ISBN);
                Console.WriteLine("Ad: "+item.ad);
                Console.WriteLine("Yazar: "+item.yazar);
                Console.WriteLine("Durum: "+item.durum);


            }

            Thread.Sleep(10000);
            Console.Clear();
        }

        public static void Ara(List<Kitap> kitaplar)
        {

            //Yazdir(kitaplar);
            Console.WriteLine("Aranan Kitap İsmi:");
            string isim = Console.ReadLine();

            Kitap aranan = kitaplar.Where(i => i.ad == isim).FirstOrDefault();

            if (aranan != null)
            {
                Console.WriteLine("Aradığınız Kitap mevcut ISBN numarası:" + aranan.ISBN);
            }
            else
            {
                Console.WriteLine("Aradığınız kitap mevcut değil.");
            }


        }


        public static void Sil(List<Kitap> kitaplar)
        {

            Yazdir(kitaplar);
            Console.WriteLine("Silinecek Kitap İsmi:");
            string isim = Console.ReadLine();

            Kitap silinecek = kitaplar.Where(i => i.ad == isim).FirstOrDefault();

            if (silinecek != null)
            {
                Console.WriteLine(silinecek+" kitabı silindi.");
                kitaplar.Remove(silinecek);
            }
            else
            {
                Console.WriteLine("Kitap Bulunamadı.");
            }


        }
    }


    internal class Uye
    {
        internal string ad;
        internal int uyeno;
 

        public static void Kayit(List<Uye> uyeler)
        {

            Uye uye = new Uye();

            Console.WriteLine("Üye adı giriniz");
            uye.ad = Console.ReadLine();

            while (true)
            {
                Console.WriteLine("Üye no giriniz");

                if (!int.TryParse(Console.ReadLine(), out int girilenNo))
                {
                    Console.WriteLine("Hatalı giriş! Sayı giriniz.");
                    continue;
                }

                if (uyeler.Any(u => u.uyeno == girilenNo))
                {
                    Console.WriteLine("Bu üye numarası zaten kayıtlı!");
                    continue;
                }

                uye.uyeno = girilenNo;
                break;
            }

            uyeler.Add(uye);
            Console.WriteLine("Üye başarıyla eklendi.");

        }

        public static void Listele(List<Uye> uyeler)
        {
            Thread.Sleep(1000);
            Console.Clear();
            foreach (var item in uyeler)
            {
                Console.WriteLine(item.ad);
                Console.WriteLine(item.uyeno);
            }
        }

        public static void OduncVer(List<Uye> uyeler, List<Kitap> kutuphane, List<Kitap> odunckitap)
        {
            Listele(uyeler);
            Console.WriteLine("Üye seçiniz.");
            int secim = Convert.ToInt32(Console.ReadLine());

            Uye arananuye = uyeler.Where(i => i.uyeno == secim).FirstOrDefault();

            if (arananuye != null)
            {
                Console.WriteLine("Seçtiğiniz üye:" + arananuye.ad);
                Kitap.Yazdir(kutuphane);
                Console.WriteLine("Ödünç vermek istediğiniz kitabı numarasına göre seçiniz:");
                int kitapno = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Seçiminiz: " + kitapno);

                Kitap verilenkitap = kutuphane.Where(i => i.ISBN == secim).FirstOrDefault();

                if (verilenkitap.durum == true){
                    Console.WriteLine(verilenkitap.ad + " kitabı" + arananuye.ad + " kişiye ödünç verilmiştir");
                    odunckitap.Add(verilenkitap);
                    verilenkitap.durum = false;
                } else
                {
                    Console.WriteLine("Kitap ödünç vermeye uygun değildir.");
                }


            }
            else
            {
                Console.WriteLine("Aradığınız üye yok değil.");
            }

        }
        public static void OduncListele(List<Kitap> odunckitap)
        {

            Console.WriteLine("Ödünç verilen kitapların listesi");
            foreach(var item in  odunckitap)
            {
                Console.WriteLine(item.ISBN);
                Console.WriteLine(item.ad);
                Console.WriteLine(item.yazar);
                Console.WriteLine(item.durum);
            }
        }


    }
}