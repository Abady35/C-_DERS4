# Sürüm Notları

## v1.0.0 - 2026-12-22

- Avalonia UI (`net10.0`) tabanlı masaüstü günlük uygulaması oluşturuldu.
- OOP'nin 3 temel kuralı (Encapsulation, Inheritance, Polymorphism) uygulandı:
  - `BaseRecord` (soyut temel sınıf) ve `DiaryEntry` (alt sınıf)
  - `IWeatherService` / `OpenMeteoWeatherService` (IP üzerinden şehir ve anlık sıcaklık çekme)
  - `IDiaryRepository` / `JsonDiaryRepository` (yerel JSON dosyasına kayıt ve okuma)
- Tarih, şehir ve sıcaklık bilgileri kullanıcıdan alınmadan otomatik olarak günlük notuna eklendi.
- Günlük ekleme, listeleme, temizleme ve silme özellikleri eklendi.
