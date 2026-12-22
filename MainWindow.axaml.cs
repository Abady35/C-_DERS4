using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using GunlukUygulamasi.Models;
using GunlukUygulamasi.Services;

namespace GunlukUygulamasi;

public partial class MainWindow : Window
{
    private readonly IWeatherService _weatherService;
    private readonly IDiaryRepository _repository;
    private readonly ObservableCollection<DiaryEntry> _entries = [];
    private readonly DispatcherTimer _reminderTimer;

    private WeatherInfo _currentWeather = new("Bilinmiyor", null, false);
    private string? _selectedPhotoPath;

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

        // Gece 23:00 takip sistemi: her dakika kontrol eder
        _reminderTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMinutes(1)
        };
        _reminderTimer.Tick += (_, _) => CheckDailyReminder();
        _reminderTimer.Start();

        Opened += OnWindowOpened;
        Closed += (_, _) => _reminderTimer.Stop();
    }

    private async void OnWindowOpened(object? sender, EventArgs e)
    {
        await LoadEntriesAsync();
        CheckDailyReminder();
        await RefreshWeatherAsync();
    }

    private void CheckDailyReminder()
    {
        var now = DateTime.Now;
        var hasEntryToday = _entries.Any(e => e.CreatedAt.Date == now.Date);

        if (hasEntryToday)
        {
            ReminderBanner.IsVisible = false;
            return;
        }

        if (now.Hour >= 23)
        {
            ReminderTextBlock.Text =
                "⚠ Saat 23:00 geçti ve bugün henüz günlük kaydı eklemediniz! Lütfen günlüğünüzü yazın.";
            ReminderBanner.IsVisible = true;
        }
        else
        {
            var deadline = now.Date.AddHours(23);
            var remaining = deadline - now;
            ReminderTextBlock.Text =
                $"Hatırlatma: Bugün henüz kayıt eklemediniz (23:00'e {remaining.Hours} sa {remaining.Minutes} dk kaldı).";
            ReminderBanner.IsVisible = true;
        }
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
            var savedPhotoPath = CopyPhotoToAppStorage(_selectedPhotoPath);

            // Tarih, konum ve sıcaklık kullanıcıdan alınmadan otomatik olarak atanır.
            var entry = new DiaryEntry
            {
                Title = TitleTextBox.Text ?? string.Empty,
                Content = content,
                City = _currentWeather.City,
                TemperatureCelsius = _currentWeather.TemperatureCelsius,
                PhotoPath = savedPhotoPath
            };

            _entries.Insert(0, entry);
            await _repository.SaveAllAsync(_entries);

            ClearForm();
            UpdateDateDisplay();
            CheckDailyReminder();
            StatusTextBlock.Text = $"Kaydedildi: {entry.GetSummary()}";
        }
        catch (Exception ex)
        {
            StatusTextBlock.Text = $"Kayıt sırasında hata: {ex.Message}";
        }
    }

    private static string? CopyPhotoToAppStorage(string? sourcePath)
    {
        if (string.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath))
            return null;

        var photosDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GunlukUygulamasi",
            "Photos");
        Directory.CreateDirectory(photosDir);

        var extension = Path.GetExtension(sourcePath);
        var destPath = Path.Combine(photosDir, $"{Guid.NewGuid()}{extension}");
        File.Copy(sourcePath, destPath, overwrite: true);
        return destPath;
    }

    private async void OnPickPhotoClick(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Günlük İçin Fotoğraf Seç",
            AllowMultiple = false,
            FileTypeFilter =
            [
                new FilePickerFileType("Resim Dosyaları")
                {
                    Patterns = ["*.png", "*.jpg", "*.jpeg", "*.webp", "*.bmp"]
                }
            ]
        });

        var file = files.FirstOrDefault();
        if (file is null)
            return;

        _selectedPhotoPath = file.Path.LocalPath;
        PhotoFileTextBlock.Text = file.Name;
        RemovePhotoButton.IsVisible = true;
    }

    private void OnRemovePhotoClick(object? sender, RoutedEventArgs e)
    {
        _selectedPhotoPath = null;
        PhotoFileTextBlock.Text = "Fotoğraf seçilmedi";
        RemovePhotoButton.IsVisible = false;
    }

    private void ClearForm()
    {
        TitleTextBox.Text = string.Empty;
        ContentTextBox.Text = string.Empty;
        _selectedPhotoPath = null;
        PhotoFileTextBlock.Text = "Fotoğraf seçilmedi";
        RemovePhotoButton.IsVisible = false;
    }

    private void OnClearClick(object? sender, RoutedEventArgs e)
    {
        ClearForm();
        StatusTextBlock.Text = string.Empty;
    }

    private async void OnOpenDetailClick(object? sender, RoutedEventArgs e)
    {
        await ShowSelectedEntryDetailAsync();
    }

    private async void OnEntryDoubleTapped(object? sender, TappedEventArgs e)
    {
        await ShowSelectedEntryDetailAsync();
    }

    private async Task ShowSelectedEntryDetailAsync()
    {
        if (EntriesListBox.SelectedItem is not DiaryEntry selected)
        {
            StatusTextBlock.Text = "Detayını görmek için listeden bir kayıt seçin.";
            return;
        }

        var detailWindow = new EntryDetailWindow(selected);
        await detailWindow.ShowDialog(this);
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
        CheckDailyReminder();
        StatusTextBlock.Text = "Seçili günlük kaydı silindi.";
    }
}
