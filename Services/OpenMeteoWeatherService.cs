using System.Globalization;
using System.Text.Json;

namespace GunlukUygulamasi.Services;

/// <summary>
/// IP tabanlı konum (ip-api.com) ve ücretsiz Open-Meteo API kullanarak
/// API anahtarı gerektirmeden şehir ve anlık sıcaklık bilgisini çeker.
/// </summary>
public sealed class OpenMeteoWeatherService : IWeatherService
{
    private static readonly HttpClient SharedClient = new()
    {
        Timeout = TimeSpan.FromSeconds(8)
    };

    public async Task<WeatherInfo> GetCurrentLocationWeatherAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            // 1. IP üzerinden konum (şehir, enlem, boylam) bilgisini al
            var locationJson = await SharedClient.GetStringAsync(
                "http://ip-api.com/json/?fields=status,city,lat,lon",
                cancellationToken);

            using var locDoc = JsonDocument.Parse(locationJson);
            var root = locDoc.RootElement;

            if (root.TryGetProperty("status", out var statusEl) &&
                statusEl.GetString() != "success")
            {
                return new WeatherInfo("Bilinmiyor", null, false, "Konum servisi yanıt vermedi.");
            }

            var city = root.TryGetProperty("city", out var cityEl)
                ? cityEl.GetString() ?? "Bilinmiyor"
                : "Bilinmiyor";

            var lat = root.GetProperty("lat").GetDouble();
            var lon = root.GetProperty("lon").GetDouble();

            // 2. Open-Meteo üzerinden o konumun anlık sıcaklığını al
            var weatherUrl = string.Format(
                CultureInfo.InvariantCulture,
                "https://api.open-meteo.com/v1/forecast?latitude={0:F4}&longitude={1:F4}&current=temperature_2m",
                lat,
                lon);

            var weatherJson = await SharedClient.GetStringAsync(weatherUrl, cancellationToken);
            using var weatherDoc = JsonDocument.Parse(weatherJson);

            double? temperature = null;
            if (weatherDoc.RootElement.TryGetProperty("current", out var currentEl) &&
                currentEl.TryGetProperty("temperature_2m", out var tempEl))
            {
                temperature = tempEl.GetDouble();
            }

            return new WeatherInfo(city, temperature, true);
        }
        catch (Exception ex)
        {
            return new WeatherInfo("Bilinmiyor", null, false, $"Konum/hava durumu alınamadı: {ex.Message}");
        }
    }
}
