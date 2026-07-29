namespace SuperAplicacion.Pages;

public partial class FilePickerPage : ContentPage
{
	public FilePickerPage()
	{
		InitializeComponent();
	}
	async void OnAbrirArchivoClicked(object sender, EventArgs e)
    {
        var resultados = await FilePicker.PickMultipleAsync(
            new PickOptions {
                FileTypes = FilePickerFileType.Images,
                PickerTitle = "Selecciona una o mas imagenes"
            });
        if (resultados == null)
            return;
        else
        {
            foreach (var resultado in resultados) {
                await DisplayAlert("Archivo seleccionado", resultado.FileName, "Aceptar");
                var fujo = await resultado.OpenReadAsync();
                imagen.Source = ImageSource.FromStream(() => fujo);
            }
            
            
        }
    }
    async void OnAbrirArchivo2Clicked(object sender, EventArgs e) {
        var TipoPersonalizado = new FilePickerFileType(
                new Dictionary<DevicePlatform, IEnumerable<string>> {
                    { DevicePlatform.WinUI, new[] { ".pdf" } },
                    { DevicePlatform.Android, new[] { "application/pdf" } },
                    { DevicePlatform.iOS, new[] { "com.adobe.pdf" } },
                    { DevicePlatform.MacCatalyst, new[] { "com.adobe.pdf" } }
                });
        var resultados = await FilePicker.PickMultipleAsync(
            new PickOptions
            {
                FileTypes = TipoPersonalizado,
                PickerTitle = "Selecciona uno o más documentos PDF"
            });
        if (resultados == null)
            return;
        else
            foreach (var resultado in resultados)
                await DisplayAlert("Archivo seleccionado", resultado.FileName, "Aceptar");
    }
}