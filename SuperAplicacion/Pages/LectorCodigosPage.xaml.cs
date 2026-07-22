using System.Diagnostics;
using ZXing.Net.Maui;

namespace SuperAplicacion.Pages;

public partial class LectorCodigosPage : ContentPage
{
	public LectorCodigosPage()
	{
		InitializeComponent();
        lectorCodigo.Options = new ZXing.Net.Maui.BarcodeReaderOptions()
        {
            AutoRotate = true,
            Formats = BarcodeFormat.QrCode,// BarcodeFormats.OneDimensional,
            TryHarder = true,
            Multiple = false
        };

    }

	async void OnCodigoBarrasDetectado(object sender, ZXing.Net.Maui.BarcodeDetectionEventArgs e)
    {
		Debug.WriteLine("Código de barras detectado");
		Dispatcher.Dispatch(() => {
            resultadoCodigo.Text = $"{e.Results[0].Value}, ({e.Results[0].Format})";
        });
    }
}