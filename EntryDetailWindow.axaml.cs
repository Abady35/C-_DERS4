using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using GunlukUygulamasi.Models;

namespace GunlukUygulamasi;

public partial class EntryDetailWindow : Window
{
    public EntryDetailWindow()
    {
        InitializeComponent();
    }

    public EntryDetailWindow(DiaryEntry entry) : this()
    {
        Title = $"Günlük Detayı - {entry.Title}";
        DetailTitleTextBlock.Text = entry.Title;
        DetailMetaTextBlock.Text =
            $"Tarih: {entry.FormattedDate}  •  Konum: {entry.City}  •  Sıcaklık: {entry.TemperatureDisplay}";
        DetailContentTextBlock.Text = entry.Content;

        if (entry.HasPhoto && entry.PhotoPath is not null)
        {
            try
            {
                using var stream = File.OpenRead(entry.PhotoPath);
                DetailImage.Source = new Bitmap(stream);
                PhotoBorder.IsVisible = true;
            }
            catch
            {
                PhotoBorder.IsVisible = false;
            }
        }
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e) => Close();
}
