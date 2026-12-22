namespace GunlukUygulamasi.Services;

public sealed record WeatherInfo(string City, double? TemperatureCelsius, bool IsSuccess, string? ErrorMessage = null);

/// <summary>
/// Hava durumu ve konum servisi soyutlaması (Polymorphism / Bağımlılık Tersine Çevirme).
/// </summary>
public interface IWeatherService
{
    Task<WeatherInfo> GetCurrentLocationWeatherAsync(CancellationToken cancellationToken = default);
}
