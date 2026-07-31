using Plugin.Maui.Audio;

namespace SuperAplicacion.Pages;

public partial class MicrofonoPage : ContentPage
{
    private IAudioManager audioManager;
    private readonly IAudioRecorder audioRecordoer;

    public MicrofonoPage(IAudioManager audioManager)
	{
		InitializeComponent();
		this.audioManager = audioManager;
        this.audioRecordoer = audioManager.CreateRecorder();
    }

    private async void OnGrabarClic(object sender, EventArgs e) {
        if (await Permissions.RequestAsync<Permissions.Microphone>() != PermissionStatus.Granted)
            return;
        if (audioRecordoer.IsRecording)
        {
            var audioGrabado = await audioRecordoer.StopAsync();
            btnGrabar.Text = "Iniciar";
            var reproductor = AudioManager.Current.CreatePlayer(audioGrabado.GetAudioStream());
            reproductor.Play();
        }
        else {
            audioRecordoer.StartAsync();
            btnGrabar.Text = "Detener";
        }
    }
}