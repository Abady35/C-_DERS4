using System.Text.Json;
using GunlukUygulamasi.Models;

namespace GunlukUygulamasi.Services;

/// <summary>
/// Günlük kayıtlarını yerel JSON dosyasında saklayan depo sınıfı (Encapsulation).
/// </summary>
public sealed class JsonDiaryRepository : IDiaryRepository
{
    private readonly string _filePath;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public JsonDiaryRepository(string? filePath = null)
    {
        _filePath = filePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GunlukUygulamasi",
            "gunluk_kayitlari.json");
    }

    public async Task<IReadOnlyList<DiaryEntry>> LoadAllAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_filePath))
            return [];

        await using var stream = File.OpenRead(_filePath);
        var dtoList = await JsonSerializer.DeserializeAsync<List<DiaryEntryDto>>(stream, JsonOptions, cancellationToken)
                      ?? [];

        return dtoList
            .OrderByDescending(d => d.CreatedAt)
            .Select(d => d.ToEntity())
            .ToList();
    }

    public async Task SaveAllAsync(IEnumerable<DiaryEntry> entries, CancellationToken cancellationToken = default)
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var dtoList = entries.Select(DiaryEntryDto.FromEntity).ToList();

        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, dtoList, JsonOptions, cancellationToken);
    }

    // Kapsülleme: JSON serileştirme ayrıntıları dışarıya sızdırılmaz.
    private sealed class DiaryEntryDto
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string City { get; set; } = "Bilinmiyor";
        public double? TemperatureCelsius { get; set; }
        public string? PhotoPath { get; set; }

        public DiaryEntry ToEntity() => new(Id, CreatedAt)
        {
            Title = Title,
            Content = Content,
            City = City,
            TemperatureCelsius = TemperatureCelsius,
            PhotoPath = PhotoPath
        };

        public static DiaryEntryDto FromEntity(DiaryEntry entry) => new()
        {
            Id = entry.Id,
            CreatedAt = entry.CreatedAt,
            Title = entry.Title,
            Content = entry.Content,
            City = entry.City,
            TemperatureCelsius = entry.TemperatureCelsius,
            PhotoPath = entry.PhotoPath
        };
    }
}
