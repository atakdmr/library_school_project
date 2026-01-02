# Kütüphane Otomasyon Sistemi

Old school stil C# Windows Forms ile geliştirilmiş kütüphane yönetim sistemi.

## Özellikler

- **Kitap Yönetimi**: Kitap ekleme, düzenleme, silme ve arama
- **Üye Yönetimi**: Üye ekleme, düzenleme, silme ve arama
- **Ödünç Verme/Geri Alma**: Kitap ödünç verme ve iade işlemleri
- **Raporlama**: Genel istatistikler ve raporlar

## Gereksinimler

- .NET 6.0 veya üzeri
- Windows işletim sistemi

## Kurulum

1. Projeyi klonlayın veya indirin
2. Proje klasöründe terminal açın
3. Aşağıdaki komutu çalıştırın:

```bash
dotnet restore
dotnet build
dotnet run
```

## Veritabanı

Sistem SQLite veritabanı kullanmaktadır. İlk çalıştırmada otomatik olarak `Kutuphane.db` dosyası oluşturulacaktır.

## Kullanım

1. Ana formdan menü çubuğunu kullanarak istediğiniz modüle erişin
2. Kitaplar menüsünden kitap ekleyebilir, düzenleyebilir ve silebilirsiniz
3. Üyeler menüsünden üye yönetimi yapabilirsiniz
4. Ödünç Verme menüsünden kitap ödünç verme ve iade işlemlerini gerçekleştirebilirsiniz
5. Raporlar menüsünden genel istatistikleri görüntüleyebilirsiniz

## Proje Yapısı

- `AnaForm.cs` - Ana form ve menü yapısı
- `KitapYonetimForm.cs` - Kitap ekleme/düzenleme formu
- `KitapListeForm.cs` - Kitap listesi ve arama
- `UyeYonetimForm.cs` - Üye ekleme/düzenleme formu
- `UyeListeForm.cs` - Üye listesi ve arama
- `OduncVermeForm.cs` - Ödünç verme/iade formu
- `OduncListeForm.cs` - Ödünç verme listesi
- `RaporForm.cs` - Genel raporlar
- `DatabaseHelper.cs` - Veritabanı yardımcı sınıfı
- `Models/` - Model sınıfları (Kitap, Uye, OduncVerme)

## Notlar

- Old school Windows Forms stili kullanılmıştır
- Veritabanı otomatik olarak oluşturulur
- Tüm işlemler SQLite veritabanında saklanır
