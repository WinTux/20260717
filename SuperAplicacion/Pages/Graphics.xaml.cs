using System.Timers;

namespace SuperAplicacion.Pages;

public partial class Graphics : ContentPage
{
    public Graphics()
    {
        InitializeComponent();
        var temporizador = new System.Timers.Timer(1000);
        temporizador.Elapsed += new ElapsedEventHandler(RedibujarReloj);
        temporizador.Start();
    }

    public void RedibujarReloj(object sender, ElapsedEventArgs e)
    {
        var graphicsView = this.reloj;
        graphicsView.Invalidate();
    }
}