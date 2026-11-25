# Hafta 09 — Kalıtım, Sanal/Özet Metotlar ve Arayüzler

Bu klasör, **Nesne Tabanlı Programlama (NTP)** dersinin 9. haftasında gerçekleştirilen **Kalıtım (`Inheritance`)**, **Sanal Metotlar (`virtual`/`override`)**, **Özet Sınıf ve Metotlar (`abstract`)**, **Arayüzler (`interface`)** ve **Çalışma Zamanı Çok Biçimliliği (`Polymorphism`)** konularını içeren "Şekil Hiyerarşisi" laboratuvar çalışmasını kapsamaktadır.

---

## 📄 Laboratuvar Yönergesi
Bu haftanın detaylı yönergesi ve görev föyüne aşağıdaki dosyadan ulaşabilirsiniz:
* 📄 [Hafta9_Ogrenci_Foyu.pdf](Hafta9_Ogrenci_Foyu.pdf)

---

## 🎯 Bu Haftanın Konuları ve Temel Kavramlar

* **Kalıtım ve `base` Anahtar Sözcüğü:**
  - Bir sınıfın (`Daire`, `Dikdortgen`, `Ucgen`) ortak özellikleri temel bir sınıftan (`Sekil`) devralması (`class Alt : Temel`).
  - Alt sınıf yapıcı metotlarının `base(ad)` ile temel sınıf yapıcı metoduna parametre iletmesi.
* **Özet Sınıf ve Metot (`abstract`):**
  - `abstract class Sekil`: Doğrudan `new` ile somutlaştırılamayan, türetme için şablon oluşturan soyut sınıf.
  - `public abstract double Alan()`: Gövdesi bulunmayan, türeyen her alt sınıf tarafından zorunlu olarak `override` edilmesi gereken özet metot.
* **Sanal Metotlar ve Çok Biçimlilik (`virtual` / `override`):**
  - Temel sınıftaki `public virtual void Bilgi()` metodunun alt sınıflarda isteğe bağlı olarak özelleştirilmesi.
  - `Sekil[]` referansı üzerinden çağrıldığında nesnenin çalışma zamanındaki gerçek türüne ait metodun çalışması.
* **Arayüz Sözleşmesi (`interface`):**
  - `ICizilebilir` arayüzü ile çizim yeteneğine sahip sınıflar için `void Ciz()` metodunun sözleşmeye bağlanması.

---

## 📂 Projeler

### 1. `Lab_Sekiller/` (Laboratuvar Teslim Projesi)
* **Açıklama:** Föydeki Bölüm 4 ve Bölüm 5 (Lab Teslimi) şartlarının tamamını karşılayan Şekil Hiyerarşisi konsol uygulaması.
* **Sınıflar & İşlevler:**
  - `ICizilebilir`: `void Ciz()` sözleşmesi.
  - `Sekil`: `Ad`, kurucu metot, `abstract double Alan()`, `virtual void Bilgi()`.
  - `Daire`: `YariCap`, `base("Daire")`, $\pi \cdot r^2$ alanı, `O` çizimi.
  - `Dikdortgen`: `En`, `Boy`, `base("Dikdörtgen")`, $En \cdot Boy$ alanı, boyutlu `Bilgi()`, `[]` çizimi.
  - `Ucgen`: `Taban`, `Yukseklik`, `base("Üçgen")`, $(Taban \cdot Yukseklik) / 2$ alanı, detaylı `Bilgi()`, `/\` çizimi.
  - `Program`: `Sekil[]` dizisinde çok biçimli metot çağrıları (`Bilgi()`, `Ciz()`) ve `ToplamAlanHesapla` kümülatif alan hesabı.
* **Derleme ve Çalıştırma:**
  ```bash
  dotnet build Hafta09/Lab_Sekiller/Lab_Sekiller.csproj
  dotnet run --project Hafta09/Lab_Sekiller
  ```
