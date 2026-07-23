

using Microsoft.Maui.Maps;

namespace SuperAplicacion.Pages;

public partial class MapasPage : ContentPage
{
	public MapasPage()
	{
		InitializeComponent();
		/*
        Microsoft.Maui.Controls.Maps.Map mapita = new Microsoft.Maui.Controls.Maps.Map();
		Content = mapita;
		*/
		Location location = new Location(-16.50174837373414, -68.13288967553687);
		MapSpan mapSpan = new MapSpan(location, 0.01, 0.01);
		mimapa.MoveToRegion(mapSpan);

		mimapa.Pins.Add(new Microsoft.Maui.Controls.Maps.Pin {
            Label = "Atrio",
            Type = Microsoft.Maui.Controls.Maps.PinType.SearchResult,
            Location = new Location(-16.504905172543854, -68.13006824685179)
        });

		mimapa.MapType = MapType.Hybrid;
    }
}