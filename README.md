# YMH219 — Tuş Olay Kaydedici (Key Event Logger)

**Ders:** YMH219 Nesne Tabanlı Programlama  
**Öğrenci:** Halid Hacbekkur — 250541608

## Açıklama

Form aktifken basılan tuşları gerçek zamanlı olarak kaydeden, renkli log görüntüleyen ve `.txt` dosyasına aktarabilen bir Windows Forms uygulamasıdır. **Yalnızca kendi formu aktifken** tuş olaylarını yakalar — global hook veya arka plan kaydı **kullanılmaz**.

## Teknolojiler

- C# / .NET 10
- Windows Forms
- GDI+ (koyu tema arayüz)

## Özellikler

- ⌨ **Gerçek zamanlı tuş kaydı** — KeyDown / KeyUp olayları
- 🎨 **Renkli log** — basma (indigo) ve bırakma (gri) olayları farklı renkte
- 🔤 **Büyük tuş göstergesi** — son basılan tuş büyük yazıyla gösterilir
- 🔧 **Modifier desteği** — Ctrl+, Alt+, Shift+ kombinasyonları
- 📊 **Scan kodu & tuş kodu** — her olay için detaylı bilgi
- 💾 **TXT dışa aktarma** — log'u dosyaya kaydetme (SaveFileDialog)
- ▶⏹ **Başlat / Durdur / Temizle** kontrolü
- ⌨ **Klavye kısayolları** — F5 başlat, F6 durdur, F7 temizle
- 🌙 **Koyu tema** arayüz
- 🔒 **Güvenli** — yalnızca form odaktayken kayıt yapar

## Kurulum

```bash
git clone https://github.com/halithacbekkur/YMH219-KeyEventLogger.git
cd YMH219-KeyEventLogger
dotnet run
```

## Ekran Görüntüleri

### Başlangıç Durumu
![Başlangıç](screenshots/1-baslangic.png)

### Kayıt Aktif
![Kayıt Aktif](screenshots/2-kayit-aktif.png)

### Tuş Basıldı
![Tuş Basıldı](screenshots/3-tus-basili.png)

### Kayıt Durduruldu
![Durduruldu](screenshots/4-durduruldu.png)

## Sınırlamalar

- Yalnızca form odaktayken çalışır (tasarım gereği)
- Modifier tuşları (Ctrl, Shift, Alt) tek başına loglanmaz, sadece kombinasyonda gösterilir
