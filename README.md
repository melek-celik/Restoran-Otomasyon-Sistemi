# 🍽️ Restoran Sipariş ve Stok Takip Otomasyon Sistemi

Bu proje, **İzmir Tınaztepe Üniversitesi Bilgisayar Programcılığı** bölümü bünyesinde, dönem boyunca öğrendiğimiz C# Nesne Yönelimli Programlama mantığını uygulamak amacıyla geliştirdiğim dönem sonu bitirme projemdir.

Yazılım, modern bir restoranın masa sipariş süreçlerini, canlı finansal durumunu, menü güncellemelerini ve anlık stok yönetimini entegre bir biçimde yönetmektedir.

---

## 🛠️ Projenin Kod Yapısı (Katmanlı Mimari)
Projenin backend yapısını kurumsal standartlara ve temiz kod prensiplerine uygun olması amacıyla **Çok Katmanlı Mimari (Multi-Layer Architecture)** kullanarak C# diliyle geliştirdim:

* **Entities (Varlık Katmanı):** Projede kullanılan Masa ve Ürün gibi nesnelerin özelliklerini (ID, ad, fiyat, stok sayısı) barındırır.
* **Business (İş Mantığı Katmanı):** Sipariş ekleme kurallarını, hesap kapatma mantığını ve kritik stok sınırlarını kontrol eden ana algoritma merkezidir.
* **UI / Presentation (Sunum Katmanı):** Kullanıcının sistemle etkileşime girdiği operasyonel konsol/terminal alanıdır.

---

## 🖥️ Öne Çıkan Özellikler ve Modüller

1.  **Masa Planı & Canlı Dashboard:** Masaların boş veya dolu olma durumlarını simüle eder. Seçilen masaya menüden yemek eklenebilir, eklenen yemekler masanın bakiyesini anlık günceller. Hesap kapatıldığında masa otomatik olarak boş durumuna geçer.
2.  **Dinamik Menü Yönetimi:** Sisteme yeni ürün adı, birim fiyatı ve stok adedi girilerek anlık olarak menüye ve sipariş listesine yeni yemekler eklenebilir.
3.  **Kritik Stok Takip Sistemi:** İş mantığı katmanında kurulan algoritma sayesinde, depodaki stoğu **20 adedin altına düşen** ürünlerin yanında otomatik olarak `⚠️ Kritik Stok` uyarısı gösterilir.

---

## 🌐 Ekstra: Canlı Ön Yüz Simülasyonu
Projenin mantığını ve buton fonksiyonlarını tarayıcı üzerinde canlı ve görsel olarak da test edebilmek amacıyla ekstra bir frontend simülasyonu hazırladım. 

Depo içinde bulunan **`Restoran_Canli_Onyuz.html`** dosyasına çift tıklayarak sistemi gözü yormayan kurumsal çelik mavisi tasarımıyla interaktif olarak deneyimleyebilirsiniz.

---

### 💻 Nasıl Çalıştırılır?
1.  C# kaynak kodlarını ve katmanları incelemek için ana klasördeki **`RestoranOtomasyonu.sln`** dosyasını Visual Studio ile açmanız yeterlidir.
2.  Canlı arayüz simülasyonu için **`Restoran_Canli_Onyuz.html`** dosyasını herhangi bir tarayıcıda (Chrome, Edge vb.) çalıştırabilirsiniz.
