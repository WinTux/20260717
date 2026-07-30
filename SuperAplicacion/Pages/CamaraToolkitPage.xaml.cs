using CommunityToolkit.Maui.Core;
using Java.Lang;
using System.Diagnostics;

namespace SuperAplicacion.Pages;

public partial class CamaraToolkitPage : ContentPage
{
    private ICameraProvider cameraProvider;

    public CamaraToolkitPage(ICameraProvider cameraProvider)
	{
		InitializeComponent();
        this.cameraProvider = cameraProvider;
	}
	async void OnBotonTomarFotoClicked(object sender, EventArgs e)
    {
		await camara.CaptureImage(CancellationToken.None);
    }
	async void OnCapturaTomada(object sender, MediaCapturedEventArgs e) {
		Dispatcher.Dispatch(() =>
        {
            imagen.Source = ImageSource.FromStream(() => e.Media);
			return;
        });
    }
	async void OnBotonLinternaClicked(object sender, EventArgs e)
    {
        camara.CameraFlashMode = camara.CameraFlashMode == CameraFlashMode.On ? CameraFlashMode.Off : CameraFlashMode.On;
    }
    async void OnBotonZoomInClicked(object sender, EventArgs e)
    {
        camara.ZoomFactor += 0.1f;
    }
    async void OnBotonZoomOutClicked(object sender, EventArgs e)
    {
        camara.ZoomFactor -= 0.1f;
    }

    protected async override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        await cameraProvider.RefreshAvailableCameras(CancellationToken.None);
        Debug.WriteLine($"Camaras: {cameraProvider.AvailableCameras.Count}");
        foreach (var cam in cameraProvider.AvailableCameras) { 
            Debug.WriteLine($"Camara: {cam.Name}, flash: {cam.IsFlashSupported}, Zoom max: {cam.MaximumZoomFactor}, Zoom min: {cam.MinimumZoomFactor}, posicion: {cam.Position}");
            foreach (var res in cam.SupportedResolutions)
                Debug.WriteLine($"Resolucion: {res.Width}x{res.Height} ({res.ToString})");
        }
        camara.SelectedCamera = cameraProvider.AvailableCameras[1];
    }
}