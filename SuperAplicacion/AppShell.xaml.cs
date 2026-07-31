using SuperAplicacion.Pages;

namespace SuperAplicacion
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Graphics),typeof(Graphics));
            Routing.RegisterRoute(nameof(LectorCodigosPage), typeof(LectorCodigosPage));
            Routing.RegisterRoute(nameof(DrawingPage), typeof(DrawingPage));
            Routing.RegisterRoute(nameof(MapasPage), typeof(MapasPage));
            Routing.RegisterRoute(nameof(MultimediaPage), typeof(MultimediaPage));
            Routing.RegisterRoute(nameof(GridLayoutPage), typeof(GridLayoutPage));
            Routing.RegisterRoute(nameof(FilePickerPage), typeof(FilePickerPage));
            Routing.RegisterRoute(nameof(CamaraPage), typeof(CamaraPage));
            Routing.RegisterRoute(nameof(CamaraToolkitPage), typeof(CamaraToolkitPage));
            Routing.RegisterRoute(nameof(MicrofonoPage), typeof(MicrofonoPage));
            Routing.RegisterRoute(nameof(DataBasePage), typeof(DataBasePage));
        }
    }
}
