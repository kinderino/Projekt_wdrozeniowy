using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace RecycleApp.Pages;

public partial class MapPage : ContentPage
{

	public ObservableCollection<Pin> Pins { get; set; } = new ObservableCollection<Pin>();
	public MapPage()
	{
		InitializeComponent();
	}
    protected override async void OnAppearing()
    {

        base.OnAppearing();
        var geoLocationRequest = new GeolocationRequest(GeolocationAccuracy.High, TimeSpan.FromSeconds(20));
        var location = await Geolocation.GetLocationAsync(geoLocationRequest);

        map.MoveToRegion(MapSpan.FromCenterAndRadius(location, Distance.FromKilometers(5)));

        Pins.Add(new Pin
        {
            Label = "Buttla - Old Town",
            Address = "Gdańsk Centrum",
            Location = new Location(54.3492, 18.6423),
            Type = PinType.Place
        });
        Pins.Add(new Pin
        {
            Label = "Buttla 2 - Wrzeszcz",
            Address = "Gdańsk Wrzeszcz",
            Location = new Location(54.3812, 18.6021),
            Type = PinType.Place
        });
        Pins.Add(new Pin
        {
            Label = "Buttla 3 - Oliwa",
            Address = "Gdańsk Oliwa",
            Location = new Location(54.4105, 18.5595),
            Type = PinType.Place
        });

        map.ItemsSource = Pins;
    }
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        Pins.Clear(); // prevents pins doubling up each OnAppearing call
    }
}