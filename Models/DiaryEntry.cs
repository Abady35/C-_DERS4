namespace GunlukUygulamasi.Models;

/// <summary>
/// BaseRecord sınıfından türeyen günlük kaydı modeli.
/// Encapsulation (Kapsülleme), Inheritance (Kalıtım) ve Polymorphism (Çok Biçimlilik) uygular.
/// </summary>
public sealed class DiaryEntry : BaseRecord
{
    private string _title = string.Empty;
    private string _content = string.Empty;
    private string _city = "Bilinmiyor";
    private double? _temperatureCelsius;
    private string? _photoPath;

    public string Title
    {
        get => _title;
        set => _title = string.IsNullOrWhiteSpace(value) ? "Başlıksız Not" : value.Trim();
    }

    public string Content
    {
        get => _content;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Günlük içeriği boş bırakılamaz.", nameof(value));
            _content = value.Trim();
        }
    }

    public string City
    {
        get => _city;
        set => _city = string.IsNullOrWhiteSpace(value) ? "Bilinmiyor" : value.Trim();
    }

    public double? TemperatureCelsius
    {
        get => _temperatureCelsius;
        set
        {
            if (value is < -90 or > 70)
                throw new ArgumentOutOfRangeException(nameof(value), "Sıcaklık değeri geçerli aralıkta değil.");
            _temperatureCelsius = value;
        }
    }

    public string? PhotoPath
    {
        get => _photoPath;
        set => _photoPath = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public bool HasPhoto => !string.IsNullOrWhiteSpace(PhotoPath) && File.Exists(PhotoPath);

    public string PhotoBadge => HasPhoto ? "📷 Fotoğraflı" : string.Empty;

    public string TemperatureDisplay =>
        TemperatureCelsius.HasValue ? $"{TemperatureCelsius.Value:F1} °C" : "Alınamadı";

    public string MetaLine => $"{FormattedDate}  •  {City}  •  {TemperatureDisplay}";

    public DiaryEntry() : base() { }

    public DiaryEntry(Guid id, DateTime createdAt) : base(id, createdAt) { }

    public override string GetSummary()
    {
        var preview = Content.Length > 80 ? $"{Content[..80]}..." : Content;
        return $"[{FormattedDate}] {Title} ({City}, {TemperatureDisplay}) - {preview}";
    }

    public override string ToString() => GetSummary();
}
