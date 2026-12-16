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
