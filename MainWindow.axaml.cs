using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using GunlukUygulamasi.Models;
using GunlukUygulamasi.Services;

namespace GunlukUygulamasi;

public partial class MainWindow : Window
{
    private readonly IWeatherService _weatherService;
    private readonly IDiaryRepository _repository;
    private readonly ObservableCollection<DiaryEntry> _entries = [];

    private WeatherInfo _currentWeather = new("Bilinmiyor", null, false);

    // Avalonia XAML tasarımcısı için parametresiz kurucu
    public MainWindow() : this(new OpenMeteoWeatherService(), new JsonDiaryRepository())
    {
    }

    public MainWindow(IWeatherService weatherService, IDiaryRepository repository)
    {
        InitializeComponent();
        _weatherService = weatherService;
        _repository = repository;

        EntriesListBox.ItemsSource = _entries;
        UpdateDateDisplay();

        Opened += OnWindowOpened;
    }

    private async void OnWindowOpened(object? sender, EventArgs e)
    {
        await LoadEntriesAsync();
        await RefreshWeatherAsync();
    }

    private void UpdateDateDisplay()
    {
        DateTextBlock.Text = $"Tarih: {DateTime.Now:dd MMMM yyyy, dddd HH:mm}";
    }

    private async Task LoadEntriesAsync()
    {
        try
        {
            var loaded = await _repository.LoadAllAsync();
            _entries.Clear();
            foreach (var entry in loaded)
                _entries.Add(entry);
        }
        catch (Exception ex)
        {
            StatusTextBlock.Text = $"Kayıtlar yüklenirken hata oluştu: {ex.Message}";
        }
    }

    private async Task RefreshWeatherAsync()
    {
        RefreshWeatherButton.IsEnabled = false;
        WeatherTextBlock.Text = "Konum ve sıcaklık alınıyor...";

        _currentWeather = await _weatherService.GetCurrentLocationWeatherAsync();

        if (_currentWeather.IsSuccess && _currentWeather.TemperatureCelsius.HasValue)
        {
            WeatherTextBlock.Text =
                $"Konum: {_currentWeather.City}  •  Sıcaklık: {_currentWeather.TemperatureCelsius.Value:F1} °C";
        }
        else
        {
            WeatherTextBlock.Text = $"Konum: {_currentWeather.City}  •  Sıcaklık alınamadı";
            if (!string.IsNullOrWhiteSpace(_currentWeather.ErrorMessage))
                StatusTextBlock.Text = _currentWeather.ErrorMessage;
        }

        RefreshWeatherButton.IsEnabled = true;
    }

    private async void OnRefreshWeatherClick(object? sender, RoutedEventArgs e)
    {
        UpdateDateDisplay();
        await RefreshWeatherAsync();
    }

    private async void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        var content = ContentTextBox.Text;
        if (string.IsNullOrWhiteSpace(content))
        {
            StatusTextBlock.Text = "Lütfen kaydetmeden önce bir günlük notu yazın.";
            return;
        }

        try
        {
            // Tarih, konum ve sıcaklık kullanıcıdan alınmadan otomatik olarak atanır.
            var entry = new DiaryEntry
            {
                Title = TitleTextBox.Text ?? string.Empty,
                Content = content,
                City = _currentWeather.City,
                TemperatureCelsius = _currentWeather.TemperatureCelsius
            };

            _entries.Insert(0, entry);
            await _repository.SaveAllAsync(_entries);

            TitleTextBox.Text = string.Empty;
            ContentTextBox.Text = string.Empty;
            UpdateDateDisplay();
            StatusTextBlock.Text = $"Kaydedildi: {entry.GetSummary()}";
        }
        catch (Exception ex)
        {
            StatusTextBlock.Text = $"Kayıt sırasında hata: {ex.Message}";
        }
    }

    private void OnClearClick(object? sender, RoutedEventArgs e)
    {
        TitleTextBox.Text = string.Empty;
        ContentTextBox.Text = string.Empty;
        StatusTextBlock.Text = string.Empty;
    }

    private async void OnDeleteSelectedClick(object? sender, RoutedEventArgs e)
    {
        if (EntriesListBox.SelectedItem is not DiaryEntry selected)
        {
            StatusTextBlock.Text = "Silmek için listeden bir kayıt seçin.";
            return;
        }

        _entries.Remove(selected);
        await _repository.SaveAllAsync(_entries);
        StatusTextBlock.Text = "Seçili günlük kaydı silindi.";
    }
}
