namespace SuperAplicacion.Pages;

public partial class MultimediaPage : ContentPage
{
	public MultimediaPage()
	{
		InitializeComponent();
	}
	async void OnBotonReproduccionClic(object sender, EventArgs e) {
		if (video3.CurrentState == CommunityToolkit.Maui.Core.MediaElementState.Playing)
		{
            btn.Text = "Play";
            video3.Pause();
		}
		else {
            btn.Text = "Pause";
            video3.Play();
        }

    }
    async void OnBotonReproduccion2Clic(object sender, EventArgs e)
    {
        if (video3.CurrentState == CommunityToolkit.Maui.Core.MediaElementState.Playing)
        {
            btn2.Text = "Play";
            video3.Pause();
        }
        else
        {
            btn2.Text = "Pause";
            video3.Play();
        }

    }
}