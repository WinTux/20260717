using SuperAplicacion.Pages;
using System.Timers;

namespace SuperAplicacion
{
    public partial class MainPage : ContentPage
    {
        
        public MainPage()
        {
            InitializeComponent();
            
        }

        async void OnBotonGraphicsClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(Graphics));
        }
        async void OnBotonLectorClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(LectorCodigosPage));
        }
        async void OnBotonDrawingClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(DrawingPage));
        }
        async void OnMapasClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(MapasPage));
        }

        async void OnMultimediaClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(MultimediaPage));
        }
        async void OnGridLayoutClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(GridLayoutPage));
        }
        async void OnFilePickerPageClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(FilePickerPage));
        }
        async void OnCamaraPageClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(CamaraPage));
        }
        async void OnCamaraToolkitPageClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(CamaraToolkitPage));
        }
        async void OnMicrofonoPageClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(MicrofonoPage));
        }
        async void OnDatabasePageClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(DataBasePage));
        }
    }
}
