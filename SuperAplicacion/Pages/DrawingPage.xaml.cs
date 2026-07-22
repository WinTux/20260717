using CommunityToolkit.Maui.Core;

namespace SuperAplicacion.Pages;

public partial class DrawingPage : ContentPage
{
	public DrawingPage()
	{
		InitializeComponent();
	}

	async void OnLineaDibujada(object sender, DrawingLineCompletedEventArgs e)
    {
		var stream = await lienzo.GetImageStream(200,200);
		Dispatcher.Dispatch(() => {
            imagen.Source = ImageSource.FromStream(() => stream);
        });
    }
}