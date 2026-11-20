# TalimatApp

Abonelerin fatura ve otomatik ödeme talimatı durumunu takip eden küçük bir Windows Forms uygulaması.

- **Admin Panel:** abone ekleme, güncelleme, silme ve listeleme.
- **Sorgu:** abone numarasına göre abone bilgisini gösterir.
- **Talimat Ekle / Talimat Kaldır:** abone numarasıyla talimat durumunu açar veya kapatır.

## Teknik tercihler

- .NET 10, Windows Forms.
- Entity Framework 6 (6.5.1). Veri erişimi `TalimatDal` içinde, form kodu doğrudan context kullanmaz.
- Bağlantı ayarı `App.config` içindeki `TalimatDb` girdisinde. Varsayılan olarak SQL Server LocalDB kullanılır; veritabanı ilk çalıştırmada kendiliğinden oluşur.

## Yerelde çalıştırma

Gereksinimler: .NET 10 SDK ve SQL Server LocalDB (Visual Studio ile gelir).

```
dotnet run --project TalimatApp
```

Başka bir SQL Server kullanmak için `TalimatApp/App.config` içindeki `connectionString` değerini değiştirin.
