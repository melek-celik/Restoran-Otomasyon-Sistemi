using System;
using System.Collections.Generic;
using System.Linq;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.Business
{
    public class RestoranYonetici
    {
        // Geçici hafıza (Bellek) üzerinde listelerimizi hocanın istediği gibi simüle ediyoruz
        private static List<Urun> _urunler = new List<Urun>();
        private static List<Masa> _masalar = new List<Masa>();
        private static List<Kullanici> _kullanicilar = new List<Kullanici>();

        // Proje ilk açıldığında test verileri otomatik yüklensin (Hoca çalıştırınca boş kalmasın)
        static RestoranYonetici()
        {
            // Örnek Ürünler
            _urunler.Add(new Urun { Id = 1, Ad = "Adana Kebap", Fiyat = 250, Kategori = "Yiyecek", StokMiktari = 50 });
            _urunler.Add(new Urun { Id = 2, Ad = "Ayran", Fiyat = 40, Kategori = "İçecek", StokMiktari = 100 });
            _urunler.Add(new Urun { Id = 3, Ad = "Künefe", Fiyat = 120, Kategori = "Tatlı", StokMiktari = 30 });

            // Örnek Masalar
            _masalar.Add(new Masa { Id = 1, MasaNo = "Masa 1", Durum = "Boş", GuncelHesap = 0 });
            _masalar.Add(new Masa { Id = 2, MasaNo = "Masa 2", Durum = "Boş", GuncelHesap = 0 });
            _masalar.Add(new Masa { Id = 3, MasaNo = "Masa 3", Durum = "Boş", GuncelHesap = 0 });

            // Örnek Kullanıcılar
            _kullanicilar.Add(new Kullanici { Id = 1, KullaniciAd = "admin", Sifre = "1234", Rol = "Admin" });
            _kullanicilar.Add(new Kullanici { Id = 2, KullaniciAd = "personel", Sifre = "1111", Rol = "Personel" });
        }

        // --- İŞ MANTIĞI (BUSINESS METOTLARI) ---

        // 1. Giriş Kontrolü
        public Kullanici KullaniciGiris(string kullaniciAd, string sifre)
        {
            return _kullanicilar.FirstOrDefault(k => k.KullaniciAd == kullaniciAd && k.Sifre == sifre);
        }

        // 2. Masaları Listeleme
        public List<Masa> MasalariGetir()
        {
            return _masalar;
        }

        // 3. Menüyü Getirme
        public List<Urun> MenuGetir()
        {
            return _urunler;
        }

        // 4. Masaya Sipariş Ekleme ve Stok Kontrolü
        public bool SiparisEkle(string masaNo, int urunId, int adet)
        {
            var masa = _masalar.FirstOrDefault(m => m.MasaNo == masaNo);
            var urun = _urunler.FirstOrDefault(u => u.Id == urunId);

            if (masa != null && urun != null && urun.StokMiktari >= adet)
            {
                urun.StokMiktari -= adet; // Stoktan düşüyoruz (İş Kuralı)
                masa.GuncelHesap += (urun.Fiyat * adet); // Hesaba ekliyoruz
                masa.Durum = "Dolu"; // Masayı dolu yapıyoruz
                return true;
            }
            return false; // Stok yetersizse sipariş alınmaz
        }

        // 5. Masayı Hesabı Kapatıp Boşaltma
        public decimal HesabiKapat(string masaNo)
        {
            var masa = _masalar.FirstOrDefault(m => m.MasaNo == masaNo);
            if (masa != null)
            {
                decimal alinanHesap = masa.GuncelHesap;
                masa.GuncelHesap = 0;
                masa.Durum = "Boş";
                return alinanHesap;
            }
            return 0;
        }
    }
}
