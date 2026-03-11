using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace RecycleApp.Pages;

/// <summary>
/// Displays an interactive map showing nearby Butelkomat machine locations as pins.
/// Centers the map on the user's current GPS location on load.
/// </summary>
public partial class MapPage : ContentPage
{
    /// <summary>
    /// Collection of map pins representing Butelkomat locations.
    /// Bound to the map's ItemsSource and cleared on disappear to prevent duplication.
    /// </summary>
    public ObservableCollection<Pin> Pins { get; set; } = new ObservableCollection<Pin>();

    /// <summary>
    /// Initializes the page.
    /// </summary>
    public MapPage()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Requests the user's current GPS location and centers the map on it with a 5km radius.
    /// Then adds all known Butelkomat pins to the map.
    /// </summary>
    /// <remarks>
    /// Uses GeolocationAccuracy.High with a 20 second timeout.
    /// Pins are added here rather than in the constructor so the map
    /// is fully initialized before ItemsSource is populated.
    /// </remarks>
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

    /// <summary>
    /// Clears all pins when leaving the page to prevent them
    /// doubling up on the next OnAppearing call.
    /// </summary>
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        Pins.Clear();
    }
}