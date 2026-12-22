# Sürüm Notları

## v2.0.0 - 2026-12-22

- **Gece 23:00 Takip Sistemi:** `DispatcherTimer` ile her dakika bugüne ait günlük kaydı kontrol edilir. Kayıt yoksa saat 23:00'e kadar kalan süreyi gösteren hatırlatma bandı, saat 23:00 sonrasında ise uyarı mesajı görüntülenir.
- **Fotoğraf Ekleme Özelliği:** Günlük notuna `.png`, `.jpg`, `.jpeg`, `.webp`, `.bmp` formatında fotoğraf ekleme ve kaldırma desteği eklendi. Seçilen fotoğraflar `%LocalAppData%\GunlukUygulamasi\Photos` klasörüne güvenli şekilde kopyalanır ve listede `📷 Fotoğraflı` etiketiyle gösterilir.
- **Detaylı Kayıt Penceresi (`EntryDetailWindow`):** Listeden bir kayda çift tıklayarak veya **Detayı Göster** butonuna basarak tarih, konum, sıcaklık, tam not metni ve varsa ekli fotoğrafı büyük pencerede görüntüleme özelliği eklendi.

## v1.0.0 - 2026-12-22

- Avalonia UI (`net10.0`) tabanlı masaüstü günlük uygulaması oluşturuldu.
- OOP'nin 3 temel kuralı (Encapsulation, Inheritance, Polymorphism) uygulandı:
  - `BaseRecord` (soyut temel sınıf) ve `DiaryEntry` (alt sınıf)
  - `IWeatherService` / `OpenMeteoWeatherService` (IP üzerinden şehir ve anlık sıcaklık çekme)
  - `IDiaryRepository` / `JsonDiaryRepository` (yerel JSON dosyasına kayıt ve okuma)
- Tarih, şehir ve sıcaklık bilgileri kullanıcıdan alınmadan otomatik olarak günlük notuna eklendi.
- Günlük ekleme, listeleme, temizleme ve silme özellikleri eklendi.
