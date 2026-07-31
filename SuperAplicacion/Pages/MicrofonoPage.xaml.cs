using Plugin.Maui.Audio;
using SuperAplicacion.Herramientas;
using SuperAplicacion.Models;

namespace SuperAplicacion.Pages;

public partial class MicrofonoPage : ContentPage
{
    private IAudioManager audioManager;
    private readonly IAudioRecorder audioRecordoer;
    private readonly AudioDatabase audioDatabase;

    public MicrofonoPage(IAudioManager audioManager, AudioDatabase audioDatabase)
	{
		InitializeComponent();
		this.audioManager = audioManager;
        this.audioRecordoer = audioManager.CreateRecorder();
        this.audioDatabase = audioDatabase;
    }

    private async void OnGrabarClic(object sender, EventArgs e) {
        if (await Permissions.RequestAsync<Permissions.Microphone>() != PermissionStatus.Granted)
            return;
        if (audioRecordoer.IsRecording)
        {
            var audioGrabado = await audioRecordoer.StopAsync();
            btnGrabar.Text = "Iniciar";
            await Task.Run(async () => {
                var filePath = await GuardarArchivoAsync(audioGrabado.GetAudioStream());
                var record = new AudioRecord
                {
                    Nombre = $"Grabacion {DateTime.Now:HH:mm:ss}",
                    Ruta = filePath,
                    FechaCreacion = DateTime.Now
                };
                await audioDatabase.InsertAsync(record);
            });
            //var reproductor = AudioManager.Current.CreatePlayer(audioGrabado.GetAudioStream());
            //reproductor.Play();
            LlenarTabla();
        }
        else {
            audioRecordoer.StartAsync();
            btnGrabar.Text = "Detener";
        }
    }

    private async Task LlenarTabla()
    {
        listaGrab.ItemsSource = await audioDatabase.GetAllAsync();
    }

    private async void OnPlayClicked(object sender, EventArgs e) {
        int id = (int)((Button)sender).CommandParameter;
        var record = await audioDatabase.GetByIdAsync(id);
        if (!File.Exists(record.Ruta)) {
            await DisplayAlert("Error", "Audio no encontrado","OK");
            return;
        }
        var reproductor = AudioManager.Current.CreatePlayer(record.Ruta);
        reproductor.Play();
    }

    private async void OnRenombrarCompletado(object sender, EventArgs e) {
        var entry = (Entry)sender;
        if (entry.BindingContext is AudioRecord record) {
            record.Nombre = entry.Text;
            await audioDatabase.UpdateAsync(record);
        }
    }

    private async void OneliminarClicked(object sender, EventArgs e) {
        int id = (int)((Button)sender).CommandParameter;
        var record = await audioDatabase.GetByIdAsync(id);
        bool confirm = await DisplayAlert("Eliminar","Desea eliminar este audio?", "Si","No");
        if (!confirm)
            return;
        if (File.Exists(record.Ruta))
            File.Delete(record.Ruta);
        await audioDatabase.DeleteAsync(record);
        LlenarTabla();
    }

    private async Task<string> GuardarArchivoAsync(Stream audioStream) { 
        string fileName = $"audio_{DateTime.Now:yyyyMMdd_HHmmss}.wav";
        string filePath = Path.Combine(FileSystem.AppDataDirectory, fileName);
        using var fileStream = File.Create(filePath);
        await audioStream.CopyToAsync(fileStream);
        return filePath;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        LlenarTabla();
    }
}