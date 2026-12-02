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
