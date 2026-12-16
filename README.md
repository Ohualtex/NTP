# Nesne Tabanlı Programlama (NTP) — Laboratuvar ve Alıştırmalar

Bu depo, **Nesne Tabanlı Programlama (NTP)** dersi kapsamında gerçekleştirilen haftalık laboratuvar çalışmalarını, hazırlık ödevlerini, kaynak kodları ve ilgili dökümantasyonu içermektedir.

---

## 🛠️ Teknolojiler ve Geliştirme Ortamı

* **Programlama Dili:** C#
* **Çalışma Zamanı / SDK:** [.NET 10.0 (LTS)](https://dotnet.microsoft.com/)
* **Geliştirme Ortamı (IDE):** VS Code (C# Dev Kit) / Visual Studio Community 2026
* **Platform:** Çapraz Platform (Hafta 1–11 Konsol: macOS, Linux, Windows; Hafta 12+ Windows Forms: Windows Masaüstü)

---

## 📂 Dizin Yapısı

Depo, haftalık bazda modüler ve ölçeklenebilir bir dosya organizasyonuna sahiptir:

```text
NTP/
├── README.md                     # Ana depo tanıtımı ve genel kılavuz
├── .gitignore                    # Git takip dışı bırakma kuralları
├── Hafta01/                      # 1. Hafta: Ortam Kurulumu, İlk Sınıf ve Nesne
│   ├── README.md                 # Hafta 1 özel dökümantasyonu
│   ├── Hafta1_Ogrenci_Foyu.pdf   # Laboratuvar görev föyü
│   ├── Lab_OgrenciKayit/         # Laboratuvar teslim projesi
│   │   ├── Lab_OgrenciKayit.csproj
│   │   ├── Ogrenci.cs
│   │   └── Program.cs
│   └── Odev_OgrenciKayit/        # Gelecek haftaya hazırlık ödevi projesi
│       ├── Odev_OgrenciKayit.csproj
│       ├── Ogrenci.cs
│       └── Program.cs
├── Hafta02/                      # 2. Hafta: Kapsülleme (Encapsulation)
│   ├── README.md                 # Hafta 2 özel dökümantasyonu
│   ├── Hafta2_Ogrenci_Foyu.pdf   # Laboratuvar görev föyü
│   ├── Lab_BankaHesabi/          # Laboratuvar teslim projesi
│   │   ├── Lab_BankaHesabi.csproj
│   │   ├── Hesap.cs
│   │   └── Program.cs
│   └── Odev_BankaHesabi/         # Gelecek haftaya hazırlık ödevi projesi
│       ├── Odev_BankaHesabi.csproj
│       ├── Hesap.cs
│       └── Program.cs
└── Hafta03/                      # 3. Hafta: Metotlar ve Nesne İlişkileri (Overloading & Composition)
│   ├── README.md                 # Hafta 3 özel dökümantasyonu
│   ├── Hafta3_Ogrenci_Foyu.pdf   # Laboratuvar görev föyü
│   ├── Lab_Kutuphane/            # Laboratuvar teslim projesi (Kütüphane Otomasyonu)
│   │   ├── Lab_Kutuphane.csproj
│   │   ├── Kitap.cs
│   │   ├── Uye.cs
│   │   ├── Kutuphane.cs
│   │   └── Program.cs
│   └── Odev_Kutuphane/           # Gelecek haftaya hazırlık ödevi (Personel & Kalıtım Hazırlığı)
│       ├── Odev_Kutuphane.csproj
│       ├── Kisi.cs
│       ├── Uye.cs
│       ├── Personel.cs
│       ├── Kitap.cs
│       ├── Kutuphane.cs
│       └── Program.cs
├── Hafta04/                      # 4. Hafta: Diziler ve Metotlar (Arrays & Methods)
│   ├── README.md                 # Hafta 4 özel dökümantasyonu
│   ├── Hafta4_Ogrenci_Foyu.pdf   # Laboratuvar görev föyü
│   ├── Lab_DiziAnaliz/           # Laboratuvar teslim projesi (Sayı Dizisi Analiz Aracı)
│   │   ├── Lab_DiziAnaliz.csproj
│   │   └── Program.cs
│   └── Odev_OgrenciNotDizi/      # Gelecek haftaya hazırlık ödevi (Öğrenci Not Dizisi & Nesne Metotları)
│       ├── Odev_OgrenciNotDizi.csproj
│       ├── Ogrenci.cs
│       └── Program.cs
│   └── Odev_YapiciAsiriYukleme/  # Gelecek haftaya hazırlık ödevi (Constructor Overloading)
│       ├── Odev_YapiciAsiriYukleme.csproj
│       ├── Kisi.cs
│       └── Program.cs
├── Hafta06/                      # 6. Hafta: Operatör Aşırı Yükleme, İndeksleyiciler, Yapılar ve Enum
│   ├── README.md                 # Hafta 6 özel dökümantasyonu
│   ├── Hafta6_Ogrenci_Foyu.pdf   # Laboratuvar görev föyü
│   ├── Lab_Kesirler/             # Laboratuvar teslim projesi (Kesirler Otomasyonu)
│   │   ├── Lab_Kesirler.csproj
│   │   ├── Kesir.cs
│   │   ├── Islem.cs
│   │   ├── KesirKutusu.cs
│   │   └── Program.cs
│   └── Odev_KesirGelismis/       # Gelecek haftaya hazırlık ödevi (Gelişmiş Kesir & EBOB Sadeleştirme)
│       ├── Odev_KesirGelismis.csproj
│       ├── Kesir.cs
│       └── Program.cs
├── Hafta07/                      # 7. Hafta: İsim Alanları, Takma İsimler ve Kütüphane (.dll)
│   ├── README.md                 # Hafta 7 özel dökümantasyonu
│   ├── Hafta7_Ogrenci_Foyu.pdf   # Laboratuvar görev föyü
│   ├── Lab_IsimAlanlariVeKutuphane/
│   │   ├── Lab_IsimAlanlariVeKutuphane.sln
│   │   ├── Hafta7_IsimAlanlari/  # Ana Konsol Uygulaması (Bankacilik/Oyun/Okul Hesap + Alias)
│   │   └── MatematikKutuphane/   # Sınıf Kütüphanesi (.dll — Islemler & MatematikKutuphane.Ileri)
│   └── Odev_MatematikKutuphane/   # Gelecek haftaya hazırlık ödevi (Alt İsim Alanları & AsalMi)
│       ├── Odev_MatematikKutuphane.sln
│       ├── MatematikKutuphane/   # Bölümlenmiş Alt İsim Alanları (Temel, Ileri, SayiTeorisi)
│       └── AnaProje/             # 1-20 Asallık Testi Konsol Uygulaması
├── Hafta08/                      # 8. Hafta: System İsim Alanı (String, Biçimlendirme & Regex)
│   ├── README.md                 # Hafta 8 özel dökümantasyonu
│   ├── Hafta8_Ogrenci_Foyu.pdf   # Laboratuvar görev föyü
│   ├── Lab_MetinIsleme/          # Laboratuvar teslim projesi (Metin İşleme Aracı & Regex)
│   │   ├── Lab_MetinIsleme.csproj
│   │   ├── MetinAraci.cs
│   │   └── Program.cs
│   └── Odev_MetinIstatistigi/    # Gelecek haftaya hazırlık ödevi (Paragraf Metin İstatistiği)
│       ├── Odev_MetinIstatistigi.csproj
│       ├── MetinIstatistigi.cs
│       └── Program.cs
└── Hafta09/                      # 9. Hafta: Kalıtım, Sanal/Özet Metotlar ve Arayüzler
    ├── README.md                 # Hafta 9 özel dökümantasyonu
    ├── Hafta9_Ogrenci_Foyu.pdf   # Laboratuvar görev föyü
    ├── Lab_Sekiller/             # Laboratuvar teslim projesi (Şekil Hiyerarşisi & Çok Biçimlilik)
    │   ├── Lab_Sekiller.csproj
    │   ├── ICizilebilir.cs
    │   ├── Sekil.cs
    │   ├── Daire.cs
    │   ├── Dikdortgen.cs
    │   ├── Ucgen.cs
    │   └── Program.cs
    └── Odev_SekillerCevre/       # Gelecek haftaya hazırlık ödevi (Şekiller Çevre Metodu)
        ├── Odev_SekillerCevre.csproj
        ├── ICizilebilir.cs
        ├── Sekil.cs
        ├── Daire.cs
        ├── Dikdortgen.cs
        ├── Ucgen.cs
        └── Program.cs
└── Hafta10/                      # 10. Hafta: İstisnalar, Temsilciler/Olaylar ve Şablon Tipler
    ├── README.md                 # Hafta 10 özel dökümantasyonu
    ├── Hafta10_Ogrenci_Foyu.pdf  # Laboratuvar görev föyü
    ├── Lab_Depo/                 # Laboratuvar teslim projesi (Genel Amaçlı Depo<T>)
    │   ├── Lab_Depo.csproj
    │   ├── IndeksDisiHatasi.cs
    │   ├── Depo.cs
    │   └── Program.cs
    └── Odev_DepoKisiti/          # Gelecek haftaya hazırlık ödevi (where T : class Kısıtı & Listele)
        ├── Odev_DepoKisiti.csproj
        ├── IndeksDisiHatasi.cs
        ├── Kitap.cs
        ├── Depo.cs
        └── Program.cs
└── Hafta11/                      # 11. Hafta: Dosya İşlemleri (I/O), Önişlemci ve Göstericiler
    ├── README.md                 # Hafta 11 özel dökümantasyonu
    ├── Hafta11_Ogrenci_Foyu.pdf  # Laboratuvar görev föyü
    ├── Lab_Dosya/                # Laboratuvar teslim projesi (Günlük I/O, #if & unsafe)
    │   ├── Lab_Dosya.csproj
    │   └── Program.cs
    └── Odev_GunlukMenu/          # Gelecek haftaya hazırlık ödevi (Menü Tabanlı Günlük)
        ├── Odev_GunlukMenu.csproj
        ├── GunlukYoneticisi.cs
        └── Program.cs
└── Hafta12/                      # 12. Hafta: Form Uygulamaları (Windows Forms)
    ├── README.md                 # Hafta 12 özel dökümantasyonu
    ├── Hafta12_Ogrenci_Foyu.pdf  # Laboratuvar görev föyü
    ├── Lab_Form/                 # Laboratuvar teslim projesi (Kayıt ve Toplama Formu)
    │   ├── Lab_Form.csproj
    │   ├── Form1.Designer.cs
    │   ├── Form1.cs
    │   └── Program.cs
    └── Odev_HesapMakinesi/       # Gelecek haftaya hazırlık ödevi (Dört İşlem WinForms Hesap Makinesi)
        ├── Odev_HesapMakinesi.csproj
        ├── Form1.Designer.cs
        ├── Form1.cs
        └── Program.cs
```

---

## 📅 Haftalık İlerleme ve Müfredat

| Hafta | Konu | İlgili Dizin & Projeler | Durum |
| :---: | :--- | :--- | :--- |
| **01** | Ortam Kurulumu, İlk Sınıf (`class`), Nesne (`object`), Alanlar (`field`), Metotlar (`method`) ve Konsol Girdisi | [`Hafta01/`](Hafta01/)<br>• `Lab_OgrenciKayit`<br>• `Odev_OgrenciKayit` |  Tamamlandı |
| **02** | Kapsülleme (Encapsulation), Erişim Belirteçleri (`public`/`private`), Özellikler (`Properties`), Yapıcı Metotlar (`Constructors`) | [`Hafta02/`](Hafta02/)<br>• `Lab_BankaHesabi`<br>• `Odev_BankaHesabi` |  Tamamlandı |
| **03** | Metotlar, Metot Aşırı Yükleme (Method Overloading) ve Nesne İlişkileri (Composition) | [`Hafta03/`](Hafta03/)<br>• `Lab_Kutuphane`<br>• `Odev_Kutuphane` |  Tamamlandı |
| **04** | Diziler (Arrays), `static` Metotlar, Dizi Parametreleri, `params`, `Array.Sort` & `Array.Reverse` | [`Hafta04/`](Hafta04/)<br>• `Lab_DiziAnaliz`<br>• `Odev_OgrenciNotDizi` |  Tamamlandı |
| **05** | Sınıflar, Property (get/set) Doğrulama, Yapıcı Metotlar (Constructor), Statik Sayaç ve Sabit Üyeler | [`Hafta05/`](Hafta05/)<br>• `Lab_Evim`<br>• `Odev_YapiciAsiriYukleme` |  Tamamlandı |
| **06** | Operatör Aşırı Yükleme (`+`, `*`, `==`, `!=`), İndeksleyiciler (`this[int]`), Yapılar (`struct`) ve `enum` Sabitleri | [`Hafta06/`](Hafta06/)<br>• `Lab_Kesirler`<br>• `Odev_KesirGelismis` |  Tamamlandı |
| **07** | İsim Alanları (`namespace`), Takma İsimler (`using alias`), Sınıf Kütüphanesi (`.dll`) ve İç İçe İsim Alanları | [`Hafta07/`](Hafta07/)<br>• `Lab_IsimAlanlariVeKutuphane`<br>• `Odev_MatematikKutuphane` |  Tamamlandı |
| **08** | `System` İsim Alanı: `String` İşlemleri, Biçimlendirme (`N`/`P`/`C`, Hizalama) ve Düzenli İfadeler (`Regex`) | [`Hafta08/`](Hafta08/)<br>• `Lab_MetinIsleme`<br>• `Odev_MetinIstatistigi` |  Tamamlandı |
| **09** | Kalıtım (`Inheritance`), Sanal/Özet Metotlar (`virtual`/`override`, `abstract`), Arayüzler (`interface`) | [`Hafta09/`](Hafta09/)<br>• `Lab_Sekiller`<br>• `Odev_SekillerCevre` |  Tamamlandı |
| **10** | İstisnalar (`try`/`catch`/`finally`, Özel `Exception`), Temsilciler (`delegate`/`event`) ve Şablon Tipler (`<T>`) | [`Hafta10/`](Hafta10/)<br>• `Lab_Depo`<br>• `Odev_DepoKisiti` |  Tamamlandı |
| **11** | Dosya İşlemleri (`System.IO`), Önişlemci (`#define`/`#if`) ve Göstericiler (`unsafe`) | [`Hafta11/`](Hafta11/)<br>• `Lab_Dosya`<br>• `Odev_GunlukMenu` |  Tamamlandı |
| **12** | Windows Forms (`WinForms`): `Label`, `TextBox`, `Button`, `MessageBox` ve `DialogResult` | [`Hafta12/`](Hafta12/)<br>• `Lab_Form`<br>• `Odev_HesapMakinesi` |  Tamamlandı |
| **13+** | İleri Windows Forms Kontrolleri & Veri Bağlama | `Hafta13+/` | ⏳ Planlanan |

---

## 🚀 Projeleri Çalıştırma Kılavuzu

Depodaki herhangi bir projeyi terminal üzerinden doğrudan ana dizinden derleyebilir ve çalıştırabilirsiniz.

### 1. Gereksinim Kontrolü
Sisteminizde .NET 10 SDK'nın kurulu olduğundan emin olun:
```bash
dotnet --version
```

### 2. Projeleri Derleme (Build)
* **Hafta 1:**
  ```bash
  dotnet build Hafta01/Lab_OgrenciKayit/Lab_OgrenciKayit.csproj
  dotnet build Hafta01/Odev_OgrenciKayit/Odev_OgrenciKayit.csproj
  ```
* **Hafta 2:**
  ```bash
  dotnet build Hafta02/Lab_BankaHesabi/Lab_BankaHesabi.csproj
  dotnet build Hafta02/Odev_BankaHesabi/Odev_BankaHesabi.csproj
  ```
* **Hafta 3:**
  ```bash
  dotnet build Hafta03/Lab_Kutuphane/Lab_Kutuphane.csproj
  dotnet build Hafta03/Odev_Kutuphane/Odev_Kutuphane.csproj
  ```
* **Hafta 4:**
  ```bash
  dotnet build Hafta04/Lab_DiziAnaliz/Lab_DiziAnaliz.csproj
  dotnet build Hafta04/Odev_OgrenciNotDizi/Odev_OgrenciNotDizi.csproj
  ```
* **Hafta 5:**
  ```bash
  dotnet build Hafta05/Lab_Evim/Lab_Evim.csproj
  dotnet build Hafta05/Odev_YapiciAsiriYukleme/Odev_YapiciAsiriYukleme.csproj
  ```
* **Hafta 6:**
  ```bash
  dotnet build Hafta06/Lab_Kesirler/Lab_Kesirler.csproj
  dotnet build Hafta06/Odev_KesirGelismis/Odev_KesirGelismis.csproj
  ```
* **Hafta 7:**
  ```bash
  dotnet build Hafta07/Lab_IsimAlanlariVeKutuphane/Lab_IsimAlanlariVeKutuphane.sln
  dotnet build Hafta07/Odev_MatematikKutuphane/Odev_MatematikKutuphane.sln
  ```
* **Hafta 8:**
  ```bash
  dotnet build Hafta08/Lab_MetinIsleme/Lab_MetinIsleme.csproj
  dotnet build Hafta08/Odev_MetinIstatistigi/Odev_MetinIstatistigi.csproj
  ```
* **Hafta 9:**
  ```bash
  dotnet build Hafta09/Lab_Sekiller/Lab_Sekiller.csproj
  dotnet build Hafta09/Odev_SekillerCevre/Odev_SekillerCevre.csproj
  ```
* **Hafta 10:**
  ```bash
  dotnet build Hafta10/Lab_Depo/Lab_Depo.csproj
  dotnet build Hafta10/Odev_DepoKisiti/Odev_DepoKisiti.csproj
  ```
* **Hafta 11:**
  ```bash
  dotnet build Hafta11/Lab_Dosya/Lab_Dosya.csproj
  dotnet build Hafta11/Odev_GunlukMenu/Odev_GunlukMenu.csproj
  ```
* **Hafta 12 (Windows Forms):**
  ```bash
  dotnet build Hafta12/Lab_Form/Lab_Form.csproj
  dotnet build Hafta12/Odev_HesapMakinesi/Odev_HesapMakinesi.csproj
  ```

### 3. Projeleri Çalıştırma (Run)
* **Hafta 1:**
  ```bash
  dotnet run --project Hafta01/Lab_OgrenciKayit
  dotnet run --project Hafta01/Odev_OgrenciKayit
  ```
* **Hafta 2:**
  ```bash
  dotnet run --project Hafta02/Lab_BankaHesabi
  dotnet run --project Hafta02/Odev_BankaHesabi
  ```
* **Hafta 3:**
  ```bash
  dotnet run --project Hafta03/Lab_Kutuphane
  dotnet run --project Hafta03/Odev_Kutuphane
  ```
* **Hafta 4:**
  ```bash
  dotnet run --project Hafta04/Lab_DiziAnaliz
  dotnet run --project Hafta04/Odev_OgrenciNotDizi
  ```
* **Hafta 5:**
  ```bash
  dotnet run --project Hafta05/Lab_Evim
  dotnet run --project Hafta05/Odev_YapiciAsiriYukleme
  ```
* **Hafta 6:**
  ```bash
  dotnet run --project Hafta06/Lab_Kesirler
  dotnet run --project Hafta06/Odev_KesirGelismis
  ```
* **Hafta 7:**
  ```bash
  dotnet run --project Hafta07/Lab_IsimAlanlariVeKutuphane/Hafta7_IsimAlanlari
  dotnet run --project Hafta07/Odev_MatematikKutuphane/AnaProje
  ```
* **Hafta 8:**
  ```bash
  dotnet run --project Hafta08/Lab_MetinIsleme
  dotnet run --project Hafta08/Odev_MetinIstatistigi
  ```
* **Hafta 9:**
  ```bash
  dotnet run --project Hafta09/Lab_Sekiller
  dotnet run --project Hafta09/Odev_SekillerCevre
  ```
* **Hafta 10:**
  ```bash
  dotnet run --project Hafta10/Lab_Depo
  dotnet run --project Hafta10/Odev_DepoKisiti
  ```
* **Hafta 11:**
  ```bash
  dotnet run --project Hafta11/Lab_Dosya
  dotnet run --project Hafta11/Odev_GunlukMenu
  ```
* **Hafta 12 (Windows Masaüstü):**
  ```bash
  dotnet run --project Hafta12/Lab_Form
  dotnet run --project Hafta12/Odev_HesapMakinesi
  ```

---

## 📌 Kod ve İsimlendirme Standartları

* **Modüler Mimari:** Her haftanın materyali (`HaftaXX/`) kendi föyü, README'si ve projeleri ile izole paketlenir.
* **ASCII Standartları:** Çapraz platform ve terminal uyumluluğu için tüm dosya, klasör ve değişken isimlerinde ASCII karakterler tercih edilmektedir.
* **Klasik Şablon:** Başlangıç aşamasında C# program anatomisini (`class Program` ve `static void Main`) net kavramak adına *Top-level statements* kullanılmamaktadır.
* **Nesne Yönelimli Tasarım (OOP):** Her sınıf kendi bağımsız dosyasında tanımlanmakta, sorumluluklar sınıflara ve metotlara dağıtılmaktadır.
