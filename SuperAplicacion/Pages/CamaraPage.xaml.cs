using CommunityToolkit.Maui.Storage;
using CommunityToolkit.Maui.Views;
using System.Diagnostics;

namespace SuperAplicacion.Pages;

public partial class CamaraPage : ContentPage
{
    private IFileSaver fileSaver;
	CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

    public CamaraPage(IFileSaver fileSaver)
	{
		InitializeComponent();
		this.fileSaver = fileSaver;
	}
	async void OnTomarFotoClic(object sender, EventArgs e)
    {
		var resultado = await MediaPicker.CapturePhotoAsync();
		if (resultado != null) {
			var flujoFoto = await resultado.OpenReadAsync();
			imagen.Source = ImageSource.FromStream(() => flujoFoto);
		}
    }

	async void OnGrabarVideoClic(object sender, EventArgs e)
    {
        var resultado = await MediaPicker.CaptureVideoAsync();
		if (resultado != null) { 
			var flujoVideo = await resultado.OpenReadAsync();

            // Guardar el archivo
            //var ruta = await fileSaver.SaveAsync("videito.mp4", flujoVideo, cancellationTokenSource.Token);
            var destino = Path.Combine(FileSystem.CacheDirectory, resultado.FileName);

            using var origen = await resultado.OpenReadAsync();
            using var copia = File.Create(destino);

            await origen.CopyToAsync(copia);
            DisplayAlert("Video guardado", $"El video se ha guardado en: {destino}", "OK");
			video.Source = MediaSource.FromFile(destino);
        }
    }

	protected override async void OnAppearing()
    {
        base.OnAppearing();
        var status = await Permissions.CheckStatusAsync<Permissions.Media>();
		if (status != PermissionStatus.Granted)
		{
			status = await Permissions.RequestAsync<Permissions.Media>();
		}
		if (status == PermissionStatus.Granted)
		{
			Debug.WriteLine("Se otorga el permiso de lectura de almacenamiento");
		}
		else { 
			Debug.WriteLine("No se otorga el permiso de lectura de almacenamiento");
        }
    }
}