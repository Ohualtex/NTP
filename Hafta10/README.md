# Hafta 10 — İstisnalar, Temsilciler/Olaylar ve Şablon Tipler

Bu klasör, **Nesne Tabanlı Programlama (NTP)** dersinin 10. haftasında gerçekleştirilen **İstisna Yönetimi (`try`/`catch`/`finally`/`throw`, Özel `Exception`)**, **Temsilciler ve Olaylar (`delegate`/`event`, Çoklu Temsilci)** ve **Şablon Tipler (`Generics <T>`)** konularını içeren "Genel Amaçlı `Depo<T>`" laboratuvar çalışmasını kapsamaktadır.

---

## 📄 Laboratuvar Yönergesi
Bu haftanın detaylı yönergesi ve görev föyüne aşağıdaki dosyadan ulaşabilirsiniz:
* 📄 [Hafta10_Ogrenci_Foyu.pdf](Hafta10_Ogrenci_Foyu.pdf)

---

## 🎯 Bu Haftanın Konuları ve Temel Kavramlar

* **İstisna Yönetimi (`try` / `catch` / `finally` / `throw`):**
  - Çalışma zamanında oluşan hataları kontrollü yakalamak için `try` / `catch` blokları, hata oluşsa da oluşmasa da çalışan temizlik adımları için `finally` bloğu kullanılır.
  - `System.Exception` sınıfından kalıtım alınarak `: base(mesaj)` ile özel istisna sınıfları (`IndeksDisiHatasi`) oluşturulur ve `throw` ile fırlatılır.
* **Temsilciler (`delegate`) ve Olaylar (`event`):**
  - `delegate` bir metot imzasını temsil eden tür güvenli işaretçidir (`ElemanEklendiHandler`).
  - `event` yapısına `+=` ile birden fazla metot bağlanarak (**çoklu temsilci / multicast**) tek bir tetiklemede tüm dinleyicilerin (`Bildir` + `SayacArtir`) çalışması sağlanır.
* **Şablon Tipler (`Generics <T>`):**
  - Sınıfı belirli bir veri tipine bağımlı kılmadan `<T>` tür parametresiyle tasarlayarak aynı `Depo<T>` sınıfının hem `Depo<int>` hem `Depo<string>` şeklinde yeniden kullanılabilmesini sağlar.

---

## 📂 Projeler

### 1. `Lab_Depo/` (Laboratuvar Teslim Projesi)
* **Açıklama:** Föydeki Bölüm 4 ve Bölüm 5 (Lab Teslimi) şartlarının tamamını karşılayan Genel Amaçlı Depo konsol uygulaması.
* **Sınıflar & İşlevler:**
  - `IndeksDisiHatasi`: `Exception` türevli özel indeks sınır hatası sınıfı.
  - `ElemanEklendiHandler` & `Depo<T>`: `Ekle(T)`, `Getir(int)`, `Sil(int)`, `Sayi` özelliği ve `ElemanEklendi` olayı.
  - `Program`: `Bildir` ve `SayacArtir` çoklu temsilci bağlantısı; `Depo<int>` ve `Depo<string>` üzerinde geçerli ekleme/silme ile `try/catch/finally` hata yakalama testleri.
* **Derleme ve Çalıştırma:**
  ```bash
  dotnet build Hafta10/Lab_Depo/Lab_Depo.csproj
  dotnet run --project Hafta10/Lab_Depo
  ```

---

### 2. `Odev_DepoKisiti/` (Gelecek Haftaya Hazırlık Ödevi)
* **Açıklama:** Föydeki Bölüm 8 şartlarına uygun olarak `Depo<T>` sınıfına `where T : class` şablon kısıtı ve `Listele()` metodunun eklenmesi; kısıt nedeniyle değer tiplerinin (`int`) derleme zamanında (`CS0452`) reddedilip yalnızca referans/sınıf türlerinin (`string`, `Kitap`) kabul edildiğinin gözlemlenmesi.
* **Sınıflar & İşlevler:**
  - `Depo<T> where T : class`: Yalnızca referans tiplerini kabul eden şablon depo sınıfı, `null` korumalı `Ekle(T)`, `Getir(int)`, `Sil(int)` ve `Listele()`.
  - `Kitap`: Özel sınıf türü üzerinden `Depo<Kitap>` kullanımını göstermek için oluşturulan model sınıfı.
  - `IndeksDisiHatasi`: Özel `Exception` alt sınıfı.
* **Derleme ve Çalıştırma:**
  ```bash
  dotnet build Hafta10/Odev_DepoKisiti/Odev_DepoKisiti.csproj
  dotnet run --project Hafta10/Odev_DepoKisiti
  ```

