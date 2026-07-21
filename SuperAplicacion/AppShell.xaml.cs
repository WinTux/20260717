using SuperAplicacion.Pages;

namespace SuperAplicacion
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Graphics),typeof(Graphics));
        }
    }
}
