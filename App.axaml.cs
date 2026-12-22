using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using GunlukUygulamasi.Services;

namespace GunlukUygulamasi;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Bağımlılıklar arayüzler üzerinden enjekte edilir (Polymorphism).
            IWeatherService weatherService = new OpenMeteoWeatherService();
            IDiaryRepository repository = new JsonDiaryRepository();
            desktop.MainWindow = new MainWindow(weatherService, repository);
        }

        base.OnFrameworkInitializationCompleted();
    }
}
