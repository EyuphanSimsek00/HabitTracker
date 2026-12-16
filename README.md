# HabitTracker

[![Derleme](https://github.com/EyuphanSimsek00/HabitTracker/actions/workflows/ci.yml/badge.svg)](https://github.com/EyuphanSimsek00/HabitTracker/actions/workflows/ci.yml)
![.NET](https://img.shields.io/badge/.NET-8-512BD4)
![Avalonia](https://img.shields.io/badge/Avalonia-11.3-8B44AC)
![Platform](https://img.shields.io/badge/platform-Windows-0078D6)
![Lisans](https://img.shields.io/badge/lisans-MIT-blue)

Günlük alışkanlıkları, yapılacak işleri ve odaklanma sürelerini tek pencerede toplayan bir masaüstü uygulaması. Tamamlanan her alışkanlık ve görev puan kazandırır, seviye atlatır; kesintisiz günler seri olarak sayılır. Aylık tabloda hangi gün hangi alışkanlığın yapıldığı görülür, istenen güne not eklenir.

> **In English:** HabitTracker is a desktop app for daily habits, to-do tasks and focus sessions, built with Avalonia UI on .NET 8. Completing habits and tasks earns XP and levels, consecutive active days are tracked as a streak, a Pomodoro timer runs focus and break rounds, and a monthly grid shows which habit was done on which day, with a note attached to any day. Data is stored locally in SQL Server LocalDB through Entity Framework Core. The interface text is in English; dates follow the system language.

<p align="center">
  <img src="docs/ekranlar/ana-ekran.png" width="720" alt="Ana ekran: alışkanlıklar, seviye kartı, Pomodoro ve görevler">
</p>

## Özellikler

- **Günlük alışkanlıklar:** Her alışkanlık her gün yeniden işaretlenir. İşaretleme o güne ait bir kayıt olarak saklandığı için geçmiş kaybolmaz. Alışkanlık adına emoji eklenebilir.
- **Görevler:** Yüksek, orta ve düşük öncelik. Liste önce bitmemiş işleri, sonra önceliği yüksek olanları gösterir. Öncelik, görevin üzerindeki etikete tıklanarak değiştirilir.
- **Puan ve seviye:** Tamamlanan her alışkanlık ve görev 10 XP kazandırır, her 100 XP bir seviye atlatır. İşaret geri alınırsa puan da geri düşer.
- **Seri:** Bugünden geriye, en az bir alışkanlığın tamamlandığı kesintisiz gün sayısı. Gün içinde henüz bir şey işaretlenmediyse seri dünden sayılır, sabah açılışta sıfırlanmaz.
- **Pomodoro:** 25 dakika odak, 5 dakika kısa mola, dört turdan sonra 20 dakika uzun mola. Bir aşamadan diğerine geçiş elle yapılır.
- **Aylık tablo ve günlük notlar:** İçinde bulunulan ayda her alışkanlığın gün gün durumu (✅ / ❌). Gün numarasına tıklanınca o günün notu açılır; notu olan günler işaretlenir.

<p align="center">
  <img src="docs/ekranlar/aylik-tablo.png" width="420" alt="Aylık alışkanlık tablosu">
  <img src="docs/ekranlar/gunluk-not.png" width="420" alt="Güne not ekleme">
</p>

## Teknik yapı

| Katman | Kullanılan |
|---|---|
| Arayüz | Avalonia UI 11.3 (Fluent tema), MVVM |
| MVVM yardımcıları | CommunityToolkit.Mvvm (`[ObservableProperty]`, `[RelayCommand]`) |
| Veri | Entity Framework Core 8, SQL Server LocalDB |
| Hedef | .NET 8, Windows |

```
HabitTracker/
├── Data/          EF Core bağlamı (HabitTrackerDbContext)
├── Models/        Görev, alışkanlık kaydı, günlük not, kullanıcı istatistikleri
├── ViewModels/    Uygulamanın bütün mantığı (MainWindowViewModel)
├── Views/         Ana pencere (Avalonia XAML)
└── Migrations/    Veritabanı şeması geçmişi
```

Görevler ve alışkanlıklar aynı tabloda tutulur, `IsHabit` alanıyla ayrılır. Alışkanlığın "bugün yapıldı" bilgisi ayrı bir kayıt tablosundan (`HabitLogs`) gelir; aylık tablo ve seri bu kayıtlardan hesaplanır.

## Kurulum

Gerekenler: Windows, [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) ve SQL Server Express LocalDB (Visual Studio kurulumunda seçilebilir ya da SQL Server Express kurulumundan ayrıca yüklenebilir).

```bash
git clone https://github.com/EyuphanSimsek00/HabitTracker.git
cd HabitTracker
dotnet run --project HabitTracker/HabitTracker.csproj
```

Veritabanı (`HabitTrackerDb`) ilk açılışta kendiliğinden oluşturulur ve örnek dört alışkanlıkla başlar.

## Bilinen sınırlar

- Aylık tablo yalnızca içinde bulunulan ayı gösterir.
- Veritabanı LocalDB olduğu için uygulama yalnızca Windows'ta çalışır.

## Lisans

[MIT](LICENSE) © Eyüphan Şimşek
