using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Storage;
using Microsoft.Extensions.Logging;
using Plugin.Maui.Audio;
using SuperAplicacion.Pages;
using ZXing.Net.Maui;

namespace SuperAplicacion
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseBarcodeReader()
                .UseMauiCommunityToolkit()
                .UseMauiMaps()
                .UseMauiCommunityToolkitCamera()
                .UseMauiCommunityToolkitMediaElement(isAndroidForegroundServiceEnabled: false)
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                })
                .ConfigureMauiHandlers(h => { 
                    h.AddHandler(typeof(ZXing.Net.Maui.Controls.CameraBarcodeReaderView),
                        typeof(CameraBarcodeReaderViewHandler));
                    h.AddHandler(typeof(ZXing.Net.Maui.Controls.CameraView),
                        typeof(CameraViewHandler));
                    h.AddHandler(typeof(ZXing.Net.Maui.Controls.BarcodeGeneratorView),
                        typeof(BarcodeGeneratorViewHandler));
                });
            builder.Services.AddSingleton<IFileSaver>(FileSaver.Default);
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddTransient<Graphics>();
            builder.Services.AddTransient<LectorCodigosPage>();
            builder.Services.AddTransient<DrawingPage>();
            builder.Services.AddTransient<MapasPage>();
            builder.Services.AddTransient<MultimediaPage>();
            builder.Services.AddTransient<GridLayoutPage>();
            builder.Services.AddTransient<FilePickerPage>();
            builder.Services.AddTransient<CamaraPage>();
            builder.Services.AddTransient<CamaraToolkitPage>();
            builder.Services.AddSingleton(AudioManager.Current);
            builder.Services.AddTransient<MicrofonoPage>();
            builder.Services.AddSingleton<Herramientas.AudioDatabase>(s =>
            {
                var dbPath = Path.Combine(FileSystem.AppDataDirectory, "app.db3");
                return new Herramientas.AudioDatabase(dbPath);
            });
            builder.Services.AddTransient<DataBasePage>();
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
