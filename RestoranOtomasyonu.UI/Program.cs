using System;
using RestoranOtomasyonu.Business;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.UI
{
    class Program
    {
        static void Main(string[] args)
        {
            // Türkçe karakterlerin konsolda düzgün görünmesi için
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            RestoranYonetici yonetici = new RestoranYonetici();
            Kullanici aktifKullanici = null;

            Console.WriteLine("=== RESTORAN OTOMASYON SİSTEMİNE HOŞ GELDİNİZ ===");
            
            // 1. ADIM: GİRİŞ PANELİ (Authentication)
            while (aktifKullanici == null)
            {
                Console.WriteLine("\n--- Lütfen Giriş Yapın ---");
                Console.Write("Kullanıcı Adı (admin veya personel): ");
                string kAd = Console.ReadLine();
                Console.Write("Şifre (1234 veya 1111): ");
                string sifre = Console.ReadLine();

                aktifKullanici = yonetici.KullaniciGiris(kAd, sifre);

                if (aktifKullanici == null)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Hatalı kullanıcı adı veya şifre! Tekrar deneyin.");
                    Console.ResetColor();
                }
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nGiriş Başarılı! Hoş geldiniz, [{aktifKullanici.KullaniciAd}] ({aktifKullanici.Rol})");
            Console.ResetColor();

            // 2. ADIM: ANA MENÜ DÖNGÜSÜ
            bool devamEdilsinMi = true;
            while (devamEdilsinMi)
            {
                Console.WriteLine("\n==============================");
                Console.WriteLine("         ANA İŞLEM MENÜSÜ     ");
                Console.WriteLine("==============================");
                Console.WriteLine("1 - Masaları Göster / Durum Takibi");
                Console.WriteLine("2 - Menüyü Listele");
                Console.WriteLine("3 - Masaya Sipariş Ekle (Stoktan Düşer)");
                Console.WriteLine("4 - Masanın Hesabını Kapat (Ödeme Al)");
                Console.WriteLine("0 - Çıkış Yap");
                Console.Write("Seçiminiz: ");
                
                string secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        Console.WriteLine("--- MASA DURUMLARI ---");
                        foreach (var m in yonetici.MasalariGetir())
                        {
                            Console.WriteLine($"{m.MasaNo} - Durum: {m.Durum} - Güncel Hesap: {m.GuncelHesap} TL");
                        }
                        break;

                    case "2":
                        Console.WriteLine("--- RESTORAN MENÜSÜ ---");
                        foreach (var u in yonetici.MenuGetir())
                        {
                            Console.WriteLine($"ID: {u.Id} | {u.Ad} ({u.Kategori}) - Fiyat: {u.Fiyat} TL | Stok: {u.StokMiktari}");
                        }
                        break;

                    case "3":
                        Console.Write("Sipariş verilecek Masa No (Örn: Masa 1): ");
                        string mNo = Console.ReadLine();
                        Console.Write("Ürün ID girin: ");
                        int uId = int.Parse(Console.ReadLine());
                        Console.Write("Kaç adet: ");
                        int adet = int.Parse(Console.ReadLine());

                        bool basarili = yonetici.SiparisEkle(mNo, uId, adet);
                        if (basarili)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Sipariş başarıyla eklendi, stok güncellendi ve hesaba yansıtıldı!");
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Sipariş eklenemedi! Masa/Ürün hatalı veya STOK YETERSİZ.");
                        }
                        Console.ResetColor();
                        break;

                    case "4":
                        // Hocaya yetkilendirme (Authorization) şovumuzu yapıyoruz: Sadece admin hesabı kapatabilir!
                        if (aktifKullanici.Rol != "Admin")
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("YETKİ REDDEDİLDİ: Hesap kapatma işlemini yalnızca [Admin] rolündeki kullanıcılar yapabilir!");
                            Console.ResetColor();
                            break;
                        }

                        Console.Write("Hesabı kapatılacak Masa No (Örn: Masa 1): ");
                        string hesapMasaNo = Console.ReadLine();
                        decimal tutar = yonetici.HesabiKapat(hesapMasaNo);
                        
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"{hesapMasaNo} kapatıldı. Toplam Tahsil Edilen Tutar: {tutar} TL. Masa şu an Boş.");
                        Console.ResetColor();
                        break;

                    case "0":
                        devamEdilsinMi = false;
                        Console.WriteLine("Sistemden çıkış yapılıyor... İyi günler!");
                        break;

                    default:
                        Console.WriteLine("Geçersiz seçim! Lütfen menüdeki numaralardan birini girin.");
                        break;
                }
            }
        }
    }
}