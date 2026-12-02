<div align="center">

<img src="screenshots/banner.svg" alt="Eczane Otomasyon Sistemi Banner" width="100%" />

<br/><br/>

[![C#](https://img.shields.io/badge/Dil-C%23-239120?style=flat-square&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![.NET Framework](https://img.shields.io/badge/Platform-.NET_Framework-512BD4?style=flat-square&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Windows Forms](https://img.shields.io/badge/Arayüz-Windows_Forms-0078D6?style=flat-square&logo=windows&logoColor=white)](https://learn.microsoft.com/dotnet/desktop/winforms/)
[![Entity Framework](https://img.shields.io/badge/ORM-Entity_Framework_Code_First-68217A?style=flat-square&logo=nuget&logoColor=white)](https://learn.microsoft.com/ef/ef6/)
[![SQL Server](https://img.shields.io/badge/Veritabanı-SQL_Server-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)

<p align="center">
  <b>Eczane içi ilaç stok/fiyat yönetimini, hasta-ilaç eşleştirmelerini ve anlık satış istatistiklerini tek çatı altında toplayan ilişkisel masaüstü otomasyon sistemi.</b>
</p>

[🚀 Kurulum](#-hızlı-kurulum) • [🖥️ Ekran Vitrini](#️-ekran-vitrini) • [🔄 Sistem Akışı](#-sistem-işleyiş-akışı) • [🗄️ Veritabanı](#️-veritabanı-mimarisi) • [📊 LINQ Analizleri](#-linq-istatistik-motoru)

</div>

---

## 💡 Neden Bu Proje?

Eczane operasyonlarında **ilaç fiyat güncelleme**, **hastanın kullandığı ilacı takip etme** ve **satış anında adet × birim fiyat hesaplama** süreçleri birbirine doğrudan bağlıdır. Bu proje, dağınık tablolar yerine **Entity Framework Code First** mimarisiyle birbirine bağlı 4 temel tablo üzerinde çalışan, hataya kapalı ve tek tıkla modüller arası geçiş sunan bir iş akışı oluşturur.

---

## 🔄 Sistem İşleyiş Akışı

Uygulama açılışından satış analizine kadar verinin sistem içindeki yolculuğu:

```mermaid
flowchart LR
    A[💊 Form1: İlaç Yönetimi] -->|Barkod & Fiyat Kaydı| DB[(🗄️ SQL Server)]
    B[🩺 Form_Hasta: Hasta Kayıt] -->|İlaç Seçimi & Eşleştirme| DB
    DB -->|Otomatik Birim Fiyat| C[🧾 Form_satıs: Satış Ekranı]
    C -->|Adet × Fiyat Hesabı| DB
    DB -->|GroupBy & Sum| D[📊 Canlı İstatistik Paneli]

    style A fill:#f3e5f5,stroke:#8e24aa,stroke-width:2px,color:#1a1a1a
    style B fill:#ffebee,stroke:#c62828,stroke-width:2px,color:#1a1a1a
    style C fill:#fce4ec,stroke:#ad1457,stroke-width:2px,color:#1a1a1a
    style D fill:#fff3e0,stroke:#ef6c00,stroke-width:2px,color:#1a1a1a
    style DB fill:#e8eaf6,stroke:#283593,stroke-width:2px,color:#1a1a1a
```
```

---

## 🖥️ Ekran Vitrini

### 1️⃣ Ana Ekran & İlaç Yönetimi (`Form1`)
Uygulama başlatıldığında veritabanındaki tüm ilaçlar otomatik listelenir. Tablodan seçilen herhangi bir satır (`CellClick`), düzenleme kutularına anında aktarılır.

<table>
  <tr>
    <td width="62%">
      <img src="screenshots/form_ilac.svg" alt="Form1 İlaç Yönetimi" />
    </td>
    <td width="38%" valign="top">
      <h4>Öne Çıkan Yetenekler</h4>
      <ul>
        <li><b>Otomatik Açılış Yüklemesi:</b> Form açılır açılmaz mevcut envanteri çeker.</li>
        <li><b>Temiz Tablo Görünümü:</b> <code>ilac_id</code> ve ilişkisel navigasyon kolonları gizlenir, yalnızca okunabilir başlıklar gösterilir.</li>
        <li><b>Güvenli Silme:</b> Onay penceresi (<code>DialogResult.Yes</code>) olmadan kayıt silinmez.</li>
        <li><b>Detaylı Hata İzleme:</b> <code>DbUpdateException</code> ve iç hata zinciri yakalanır.</li>
      </ul>
    </td>
  </tr>
</table>

---

### 2️⃣ Hasta Kayıt & İlaç Eşleştirme (`Form_Hasta`)
Hastaların iletişim bilgileri kaydedilirken veritabanındaki mevcut ilaçlar `ComboBox` bileşenine dinamik olarak yüklenir ve hasta ile ilişkilendirilir.

<table>
  <tr>
    <td width="38%" valign="top">
      <h4>Öne Çıkan Yetenekler</h4>
      <ul>
        <li><b>Giriş Doğrulama:</b> Ad-soyad, telefon veya ilaç seçimi boş bırakıldığında uyarı verir.</li>
        <li><b>İlişkisel Çözümleme:</b> Tabloda ID yerine doğrudan hastanın kullandığı ilacın adı listelenir.</li>
        <li><b>Akıllı Satır Seçimi:</b> Listeden bir hastaya tıklandığında ilgili ilacı <code>ComboBox</code> içinde otomatik seçer.</li>
      </ul>
    </td>
    <td width="62%">
      <img src="screenshots/form_hasta.svg" alt="Form Hasta Kayıt" />
    </td>
  </tr>
</table>

---

### 3️⃣ Satış Operasyonları & İstatistik Paneli (`Form_satıs`)
Hasta ve ilaç seçimi yapıldığı anda birim fiyat veritabanından okunur; adet girildiği saniye toplam tutar otomatik hesaplanır.

<table>
  <tr>
    <td width="62%">
      <img src="screenshots/form_satis.svg" alt="Form Satış ve İstatistik" />
    </td>
    <td width="38%" valign="top">
      <h4>Öne Çıkan Yetenekler</h4>
      <ul>
        <li><b>Anlık Tutar Hesabı:</b> <code>txt_adet_TextChanged</code> olayı ile her tuş vuruşunda <code>Birim Fiyat × Adet</code> güncellenir.</li>
        <li><b>Eager Loading (<code>Include</code>):</b> Satış geçmişi hasta ve ilaç adlarıyla tek sorguda birleştirilir.</li>
        <li><b>Canlı İstatistikler:</b> Alt paneldeki radyo butonlarıyla en çok ilaç alan ve en yüksek harcama yapan hastalar anlık hesaplanır.</li>
      </ul>
    </td>
  </tr>
</table>

---

## 🗄️ Veritabanı Mimarisi

Proje **Code First** yaklaşımıyla tasarlanmıştır. `IlacDbContext` içerisinde tanımlanan `WillCascadeOnDelete(false)` kuralları sayesinde, geçmiş satışı bulunan bir hasta veya ilacın silinmesi durumunda veri tutarsızlığı oluşması engellenir.

```mermaid
erDiagram
    ILAC_TABLOSU ||--o{ SATIS_TABLOSU : "satılır"
    HASTA_TABLOSU ||--o{ SATIS_TABLOSU : "satın alır"
    ILAC_TABLOSU ||--o{ HASTA_TABLOSU : "tanımlanır"
    HASTA_TABLOSU ||--o{ ILACHASTA_TABLOSU : "ilişkilendirilir"
    ILAC_TABLOSU ||--o{ ILACHASTA_TABLOSU : "ilişkilendirilir"

    ILAC_TABLOSU {
        int ilac_id PK
        string ilac_adı
        string barkod_no
        decimal fiyat
    }

    HASTA_TABLOSU {
        int hasta_id PK
        string hasta_AdıSoyadı
        string hasta_telefonNo
        int Ilac_id FK
    }

    SATIS_TABLOSU {
        int satıs_id PK
        int hasta_id FK
        int ilac_id FK
        int adet
        decimal fiyat
        decimal toplam_tutar
        datetime tarih
    }

    ILACHASTA_TABLOSU {
        int IlacHasta_id PK
        int Hasta_id FK
        int Ilac_id FK
    }
```

---

## 📊 LINQ İstatistik Motoru

`Form_satıs` alt panelindeki **İstatistikler** bölümünde çalışan dinamik gruplama sorguları:

<details>
<summary><b>🔍 Sorgu 1: En çok kim kaç ilaç almış? (Tıkla ve İncele)</b></summary>

```csharp
var result = db.Satıss
    .GroupBy(s => new { s.Hasta.hasta_id, s.Hasta.hasta_AdıSoyadı })
    .Select(g => new
    {
        FullName = g.Key.hasta_AdıSoyadı,
        TotalCount = g.Sum(s => s.adet)
    })
    .OrderByDescending(x => x.TotalCount)
    .FirstOrDefault();
```
</details>

<details>
<summary><b>🔍 Sorgu 2: En çok ilacı kim ne kadara almış? (Tıkla ve İncele)</b></summary>

```csharp
var result = db.Satıss
    .GroupBy(s => new { s.Hasta.hasta_id, s.Hasta.hasta_AdıSoyadı })
    .Select(g => new
    {
        FullName = g.Key.hasta_AdıSoyadı,
        TotalPrice = g.Sum(s => s.toplam_tutar)
    })
    .OrderByDescending(x => x.TotalPrice)
    .FirstOrDefault();
```
</details>

---

## 📂 Proje Mimarisi

```text
📦 Eczane_Otomasyon
 ┣ 📂 Forms
 ┃ ┣ 📜 Form1.cs & Designer.cs          # İlaç CRUD & Ana Navigasyon Merkezi
 ┃ ┣ 📜 Form_Hasta.cs & Designer.cs     # Hasta Kayıt & Dinamik İlaç Eşleştirme
 ┃ ┗ 📜 Form_satıs.cs & Designer.cs     # Otomatik Tutar Hesaplamalı Satış & İstatistik
 ┣ 📂 Models (Entities)
 ┃ ┣ 📜 Ilac.cs                         # Ilac_Tablosu şeması
 ┃ ┣ 📜 Hasta.cs                        # Hasta_Tablosu şeması
 ┃ ┣ 📜 Satıs.cs                        # Satıs_Tablosu şeması
 ┃ ┗ 📜 IlacHasta.cs                    # Çoka-çok ara tablo modeli
 ┣ 📂 Data
 ┃ ┣ 📜 IlacDbContext.cs                # Ana DbContext & Fluent API kısıtlamaları
 ┃ ┗ 📜 HastaDbContext.cs               # Yardımcı DbContext sınıfı
 ┗ 📜 App.config                        # SQL Server ConnectionString yapılandırması
```

---

## 🚀 Hızlı Kurulum

1. **Repoyu klonlayın:**
   ```bash
   git clone https://github.com/sehereniseguzel/Eczane-Otomasyon.git
   ```
2. **Çözümü açın:** `Eczane Otomasyon.sln` dosyasını Visual Studio ile başlatın.
3. **Bağımlılıkları yükleyin:** *NuGet Package Manager* üzerinden `EntityFramework` paketini geri yükleyin.
4. **Veritabanı ayarını yapın:** `App.config` içindeki `IlacDbContext` bağlantı dizesini kendi yerel SQL Server / LocalDB adresinize göre düzenleyin.
5. **Veritabanını oluşturun ve çalıştırın:** *Package Manager Console* ekranında `Update-Database` komutunu çalıştırıp `F5` ile uygulamayı başlatın.
