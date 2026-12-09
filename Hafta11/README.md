# Hafta 11 — Dosya İşlemleri (I/O), Önişlemci ve Göstericiler

Bu klasör, **Nesne Tabanlı Programlama (NTP)** dersinin 11. haftasında gerçekleştirilen **`System.IO` Dosya ve Klasör İşlemleri (`Directory`, `File`, `Path`, `StreamWriter`, `StreamReader`)**, **Önişlemci Direktifleri (`#define`, `#if` / `#endif`)** ve **Emniyetsiz Kod / Göstericiler (`unsafe`, `int*`)** konularını içeren "Günlük" laboratuvar çalışmasını kapsamaktadır.

---

## 📄 Laboratuvar Yönergesi
Bu haftanın detaylı yönergesi ve görev föyüne aşağıdaki dosyadan ulaşabilirsiniz:
* 📄 [Hafta11_Ogrenci_Foyu.pdf](Hafta11_Ogrenci_Foyu.pdf)

---

## 🎯 Bu Haftanın Konuları ve Temel Kavramlar

* **`System.IO` ve Akım (Stream) Yönetimi:**
  - `Path.Combine` ile güvenli yol birleştirme, `Directory.Exists`/`CreateDirectory` ile klasör oluşturma ve `File.Exists` ile ilk çalıştırma kontrolü yapılır.
  - `StreamWriter(..., append: true)` ve `StreamReader` sınıfları, akımın hata durumunda bile otomatik kapatılması için `using` bloğu içinde kullanılır.
  - `File.ReadAllLines(dosya).Length` ile dosyadaki toplam kayıt/satır sayısı okunur.
* **Önişlemci Komutları (`#define`, `#if` / `#endif`):**
  - Dosyanın en başında tanımlanan `#define HATA_AYIKLAMA` sembolüne bağlı olarak `[DEBUG]` dosya yolu ve satır sayısı çıktıları koşullu derlenir.
* **Göstericiler (`unsafe` / Pointer — Bonus):**
  - `.csproj` içinde `<AllowUnsafeBlocks>true</AllowUnsafeBlocks>` etkinleştirilerek `unsafe void Takas(int* a, int* b)` metodu ile bellek adresleri üzerinden doğrudan değer takası gerçekleştirilir.

---

## 📂 Projeler

### 1. `Lab_Dosya/` (Laboratuvar Teslim Projesi)
* **Açıklama:** Föydeki Bölüm A, Bölüm B ve Bölüm 6 (Lab Teslimi + Bonus) şartlarının tamamını karşılayan Günlük konsol uygulaması.
* **Bileşenler & İşlevler:**
  - `File.Exists` ile ilk çalıştırma denetimi, `StreamWriter` ile zaman damgalı kayıt ekleme (`Kayitlar/gunluk.txt`) ve `StreamReader` ile satır satır okuma.
  - `#if HATA_AYIKLAMA` koşullu derleme bloğunda `[DEBUG]` dosya yolu ve toplam satır sayısı çıktısı.
  - `unsafe Takas(int* a, int* b)` metoduyla bellek adresi üzerinden iki tam sayının takas edilmesi.
* **Derleme ve Çalıştırma:**
  ```bash
  dotnet build Hafta11/Lab_Dosya/Lab_Dosya.csproj
  dotnet run --project Hafta11/Lab_Dosya
  ```

---

### 2. `Odev_GunlukMenu/` (Gelecek Haftaya Hazırlık Ödevi)
* **Açıklama:** Föydeki Bölüm 9 şartlarına uygun olarak döngü (`while`) ve `switch` yapısıyla tasarlanan menü tabanlı Günlük uygulaması (`1` Yeni Kayıt Ekle, `2` Tüm Kayıtları Listele, `3` Çıkış).
* **Sınıflar & İşlevler:**
  - `GunlukYoneticisi`: `Path.Combine` ile dosya yönetimi, `KayitEkle(string?)` ile `StreamWriter(append: true)` kullanarak tarih/saat damgalı ekleme ve `KayitlariListele()` ile `StreamReader` üzerinden numaralı listeleme.
  - `Program`: Etkileşimli menü akışı, boş girdi / geçersiz seçim denetimi ve güvenli çıkış.
* **Derleme ve Çalıştırma:**
  ```bash
  dotnet build Hafta11/Odev_GunlukMenu/Odev_GunlukMenu.csproj
  dotnet run --project Hafta11/Odev_GunlukMenu
  ```

