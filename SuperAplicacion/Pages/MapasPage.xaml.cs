

using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using System.Diagnostics;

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

        Circle plaza = new Circle {
            Center = new Location(-16.504178399803276, -68.13116667442424),
            Radius = new Distance(30),
            StrokeColor = Colors.Green,
            StrokeWidth = 5,
            FillColor = Color.FromArgb("#88457b9d")
        };
        mimapa.MapElements.Add(plaza);
    }
	async void OnMapaClic(object sender, MapClickedEventArgs e) {
		Debug.WriteLine($"Clic en el mapa en {e.Location.Latitude}, {e.Location.Longitude}");
		Polygon recuadro = new Polygon {
            StrokeColor = Colors.Red,
            StrokeWidth = 5,
            FillColor = Color.FromArgb("#88457b9d"),
			Geopath = { 
				new Location(-16.50042701009546, -68.13332452558288),
                new Location(-16.500578555051803, -68.13307258980628),
                new Location(-16.500801884244737, -68.13324252761785),
                new Location(-16.500629829634214, -68.13351347741535)
            }
        };
		mimapa.MapElements.Add(recuadro);

		Polyline ruta = new Polyline {
            StrokeColor = Colors.Blue,
            StrokeWidth = 15,
			Geopath = { 
				new Location(-16.501710353108272, -68.1327502250673),
                new Location(-16.502791359975365, -68.13206169463241),
                new Location(-16.501973045699767, -68.13068768648854),
                new Location(-16.501471414803557, -68.1313509096503)
            }
        };
        mimapa.MapElements.Add(ruta);
        mimapa.MapElements.Add(new Circle
        {
            Center = new Location(e.Location.Latitude, e.Location.Longitude),
            Radius = new Distance(20),
            StrokeColor = Colors.Green,
            StrokeWidth = 8,
            FillColor = Color.FromArgb("#88457b9d")
        });
    }
}