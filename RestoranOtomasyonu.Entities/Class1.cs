using System;

namespace RestoranOtomasyonu.Entities
{
    // 1. BaseEntity: OOP Kalıtım (Inheritance) için temel sınıf
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime KayitTarihi { get; set; } = DateTime.Now;
    }

    // 2. Urun: Menüdeki ürünler ve stok yönetimi
    public class Urun : BaseEntity
    {
        public string Ad { get; set; }
        public decimal Fiyat { get; set; }
        public string Kategori { get; set; } // Yiyecek, İçecek, Tatlı
        public int StokMiktari { get; set; }
    }

    // 3. Masa: Dinamik masa takibi ve hesap yönetimi
    public class Masa : BaseEntity
    {
        public string MasaNo { get; set; }
        public string Durum { get; set; } = "Boş"; // Boş, Dolu
        public decimal GuncelHesap { get; set; }
    }

    // 4. Kullanici: Admin ve Personel girişi
    public class Kullanici : BaseEntity
    {
        public string KullaniciAd { get; set; }
        public string Sifre { get; set; }
        public string Rol { get; set; } // Admin, Personel
    }
}