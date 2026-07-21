using System.Diagnostics;

namespace SuperAplicacion.Pages;

public partial class LectorCodigosPage : ContentPage
{
	public LectorCodigosPage()
	{
		InitializeComponent();
	}

	async void OnCodigoBarrasDetectado(object sender, ZXing.Net.Maui.BarcodeDetectionEventArgs e)
    {
		Debug.WriteLine("Código de barras detectado");
    }
}