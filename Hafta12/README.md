# Hafta 12 — Form Uygulamaları (Windows Forms): Label, TextBox, Button

Bu klasör, **Nesne Tabanlı Programlama (NTP)** dersinin 12. haftasında gerçekleştirilen **Windows Forms (`WinExe`)** masaüstü uygulama geliştirme, **`Label` / `TextBox` / `Button` Kontrolleri**, **`Click` Olay Metotları**, **`MessageBox` & `DialogResult`** ve **Girdi Doğrulama (`FormatException` & Boş Kontrolü)** konularını içeren "Kayıt ve Toplama Formu" laboratuvar çalışmasını kapsamaktadır.

---

## 📄 Laboratuvar Yönergesi
Bu haftanın detaylı yönergesi ve görev föyüne aşağıdaki dosyadan ulaşabilirsiniz:
* 📄 [Hafta12_Ogrenci_Foyu.pdf](Hafta12_Ogrenci_Foyu.pdf)

---

## 🎯 Bu Haftanın Konuları ve Temel Kavramlar

* **Form ve Kontroller (`Label`, `TextBox`, `Button`):**
  - Tasarımcı (`Form1.Designer.cs`) içinde `Name` ve `Text` özellikleri ayarlanarak kontroller konumlandırılır (`txtAd`, `txtSayi1`, `txtSayi2`, `txtSifre`, `btnTopla`, `btnTemizle`, `btnCikis`, `lblSonuc`).
  - Formun `AcceptButton` özelliği `btnTopla` olarak ayarlanarak `Enter` tuşuyla toplama işleminin tetiklenmesi sağlanır.
  - Şifre alanı için `PasswordChar = '*'` özelliği kullanılır.
* **Olay Güdümlü Programlama (`Click` & `MessageBox`):**
  - `btnTopla_Click`: Boş ad kontrolü (`"Ad giriniz!"`), `Convert.ToInt32` dönüşümü, `FormatException` / `OverflowException` istisna yakalama, `lblSonuc` güncellemesi ve `MessageBox.Show` bildirimi.
  - `btnTemizle_Click`: Tüm metin kutularını `.Clear()` ile temizleme.
  - `btnCikis_Click`: `MessageBoxButtons.OKCancel` + `DialogResult.OK` onayıyla `this.Close()`.
* **Çapraz Platform Derleme (`EnableWindowsTargeting`):**
  - `.csproj` içinde `<EnableWindowsTargeting>true</EnableWindowsTargeting>` sayesinde Windows dışı ortamlarda (macOS / Linux) `dotnet build` ile derleme doğrulanabilir; pencere çalıştırması Windows Masaüstü ortamında gerçekleştirilir.

---

## 📂 Projeler

### 1. `Lab_Form/` (Laboratuvar Teslim Projesi)
* **Açıklama:** Föydeki Bölüm 4 ve Bölüm 5 (Lab Teslimi + Opsiyonel Şifre Alanı) şartlarının tamamını karşılayan Windows Forms uygulaması.
* **Dosyalar & Bileşenler:**
  - `Form1.Designer.cs`: Kontroller (`txtAd`, `txtSayi1`, `txtSayi2`, `txtSifre`, `btnTopla`, `btnTemizle`, `btnCikis`, `lblSonuc`), `AcceptButton = btnTopla` ve olay bağlantıları.
  - `Form1.cs`: `btnTopla_Click`, `btnTemizle_Click` ve `btnCikis_Click` olay işleyicileri.
  - `Program.cs`: `[STAThread]` altında `ApplicationConfiguration.Initialize()` ve `Application.Run(new Form1())`.
* **Derleme ve Çalıştırma (Windows Masaüstü):**
  ```bash
  dotnet build Hafta12/Lab_Form/Lab_Form.csproj
  dotnet run --project Hafta12/Lab_Form
  ```

---

### 2. `Odev_HesapMakinesi/` (Gelecek Haftaya Hazırlık Ödevi)
* **Açıklama:** Föydeki Bölüm 8 şartlarına uygun olarak geliştirilen, dört işlem düğmesine (`Topla`, `Çıkar`, `Çarp`, `Böl`) ve sıfıra bölme kontrolüne sahip Windows Forms hesap makinesi uygulaması.
* **Dosyalar & İşlevler:**
  - `Form1.Designer.cs`: `txtSayi1`, `txtSayi2`, `btnTopla`, `btnCikar`, `btnCarp`, `btnBol`, `btnTemizle`, `btnCikis` ve `lblSonuc` yerleşimi.
  - `Form1.cs`: Ortak `TrySayilariOku` / `IslemCalistir` yardımcıları, `FormatException` koruması, `btnBol_Click` içerisinde `s2 == 0` sıfıra bölme kontrolü ve `DialogResult` çıkış onayı.
* **Derleme ve Çalıştırma (Windows Masaüstü):**
  ```bash
  dotnet build Hafta12/Odev_HesapMakinesi/Odev_HesapMakinesi.csproj
  dotnet run --project Hafta12/Odev_HesapMakinesi
  ```

