using System.Collections.ObjectModel;
using System.Text.Json;
using ZXing.Net.Maui;
using ZXing.Net.Maui.Controls;

namespace RecycleApp.Pages;

/// <summary>
/// Displays and manages the user's saved discount coupons.
/// Coupons are categorized into Active, Near Expiry (within 7 days), and Expired.
/// </summary>
public partial class CuponPage : ContentPage
{
    /// <summary>Active coupons with more than 7 days until expiry.</summary>
    public ObservableCollection<Coupon> ActiveCoupons { get; set; } = new();

    /// <summary>Coupons expiring within 7 days.</summary>
    public ObservableCollection<Coupon> NearExpiryCoupons { get; set; } = new();

    /// <summary>Coupons that have already expired.</summary>
    public ObservableCollection<Coupon> ExpiredCoupons { get; set; } = new();

    /// <summary>Number of active coupons.</summary>
    public int ActiveCount => ActiveCoupons.Count;

    /// <summary>Number of near-expiry coupons.</summary>
    public int NearExpiryCount => NearExpiryCoupons.Count;

    /// <summary>Number of expired coupons.</summary>
    public int ExpiredCount => ExpiredCoupons.Count;

    /// <summary>Total number of coupons across all categories.</summary>
    public int TotalCount => ActiveCount + NearExpiryCount + ExpiredCount;

    /// <summary>
    /// Combined monetary value of all active and near-expiry coupons in PLN.
    /// Expired coupons are excluded as they cannot be redeemed.
    /// </summary>
    public decimal UsableTotal => ActiveCoupons
        .Concat(NearExpiryCoupons)
        .Sum(c => decimal.TryParse(c.Value, out var v) ? v : 0);

    /// <summary>
    /// Estimated total bottles returned including those represented by usable coupon value.
    /// Combines stored bottle count with bottles implied by coupon values (0.50 PLN per bottle).
    /// </summary>
    public int BottlesReturned => Preferences.Default.Get("total_bottles", 0) +
        (int)(UsableTotal / 0.50m);

    /// <summary>
    /// Initializes the page, sets up binding context and links
    /// CollectionView controls to their respective ObservableCollections.
    /// </summary>
    public CuponPage()
    {
        InitializeComponent();
        this.BindingContext = this;

        ActiveList.ItemsSource = ActiveCoupons;
        NearExpiryList.ItemsSource = NearExpiryCoupons;
        ExpiredList.ItemsSource = ExpiredCoupons;
    }

    /// <summary>
    /// Reloads coupons from Preferences every time the page becomes visible,
    /// ensuring data is always current after scanning or editing.
    /// </summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadCoupons();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
    }

    /// <summary>
    /// Loads all coupons from Preferences, deserializes them from JSON,
    /// and distributes them into the three ObservableCollections based on expiry date.
    /// Most recent coupons are inserted at index 0 so they appear at the top.
    /// On JSON parse failure, clears the corrupted Preferences key and logs the error.
    /// </summary>
    private void LoadCoupons()
    {
        string json = Preferences.Default.Get("saved_coupons", "[]");

        try
        {
            var items = JsonSerializer.Deserialize<List<Coupon>>(json);

            ActiveCoupons.Clear();
            NearExpiryCoupons.Clear();
            ExpiredCoupons.Clear();

            if (items != null)
            {
                var today = DateTime.Today;

                foreach (var coupon in items)
                {
                    var daysLeft = (coupon.ExpiryDate - today).TotalDays;

                    if (daysLeft < 0)
                        ExpiredCoupons.Insert(0, coupon);
                    else if (daysLeft <= 7)
                        NearExpiryCoupons.Insert(0, coupon);
                    else
                        ActiveCoupons.Insert(0, coupon);
                }
            }

            NotifyStatsChanged();
        }
        catch (Exception ex)
        {
            Preferences.Default.Remove("saved_coupons");
            System.Diagnostics.Debug.WriteLine($"JSON Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Fires PropertyChanged for all stat-related properties to refresh
    /// the header cards and tab counts after any data change.
    /// </summary>
    private void NotifyStatsChanged()
    {
        OnPropertyChanged(nameof(ActiveCount));
        OnPropertyChanged(nameof(NearExpiryCount));
        OnPropertyChanged(nameof(ExpiredCount));
        OnPropertyChanged(nameof(TotalCount));
        OnPropertyChanged(nameof(UsableTotal));
        OnPropertyChanged(nameof(BottlesReturned));
    }

    /// <summary>
    /// Opens a full-screen modal page displaying an enlarged barcode for easy scanning at checkout.
    /// The modal shows the store name, a large Code128 barcode, the code value, and a close button.
    /// </summary>
    private async void OnBarcodeTapped(object sender, EventArgs e)
    {
        var border = (Border)sender;
        if (border.BindingContext is not Coupon coupon) return;

        var fullScreenPage = new ContentPage
        {
            BackgroundColor = Colors.White,
            Padding = new Thickness(0),
        };

        var layout = new Grid
        {
            RowDefinitions = new RowDefinitionCollection {
                new RowDefinition { Height = GridLength.Auto },
                new RowDefinition { Height = GridLength.Star },
                new RowDefinition { Height = GridLength.Auto }
            },
            Padding = 20
        };

        layout.Add(new Label
        {
            Text = coupon.StoreName.ToUpper(),
            FontSize = 24,
            FontAttributes = FontAttributes.Bold,
            HorizontalOptions = LayoutOptions.Center,
            TextColor = Colors.Black,
            Margin = new Thickness(0, 40, 0, 0)
        }, row: 0);

        var barcodeContainer = new VerticalStackLayout
        {
            VerticalOptions = LayoutOptions.Center,
            Spacing = 10
        };

        var barcode = new BarcodeGeneratorView
        {
            Value = coupon.Code,
            Format = ZXing.Net.Maui.BarcodeFormat.Code128,
            HorizontalOptions = LayoutOptions.Center,
            HeightRequest = 200,
            WidthRequest = 500,
        };

        var valueLabel = new Label
        {
            Text = coupon.Code,
            FontSize = 16,
            FontAttributes = FontAttributes.Bold,
            TextColor = Colors.Black,
            HorizontalOptions = LayoutOptions.Center,
            CharacterSpacing = 2,
        };

        barcodeContainer.Children.Add(barcode);
        barcodeContainer.Children.Add(valueLabel);
        layout.Add(barcodeContainer, row: 1);

        var closeBtn = new Button
        {
            Text = "ZAMKNIJ",
            BackgroundColor = Color.FromArgb("#00C853"),
            TextColor = Colors.White,
            FontAttributes = FontAttributes.Bold,
            CornerRadius = 10,
            Margin = 20,
            Command = new Command(async () => await Navigation.PopModalAsync())
        };
        layout.Add(closeBtn, row: 2);

        fullScreenPage.Content = layout;
        await Navigation.PushModalAsync(fullScreenPage);
    }

    /// <summary>
    /// Prompts the user to confirm deletion, then removes the coupon from
    /// the appropriate ObservableCollection and updates Preferences.
    /// </summary>
    private async void OnDeleteCouponClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        if (button.CommandParameter is not Coupon couponToDelete) return;

        bool answer = await DisplayAlert("Usuń",
            $"Czy na pewno chcesz usunąć kupon z {couponToDelete.StoreName}?", "Tak", "Nie");

        if (answer)
        {
            ActiveCoupons.Remove(couponToDelete);
            NearExpiryCoupons.Remove(couponToDelete);
            ExpiredCoupons.Remove(couponToDelete);

            var updatedList = ActiveCoupons
                .Concat(NearExpiryCoupons)
                .Concat(ExpiredCoupons)
                .ToList();

            string updatedJson = JsonSerializer.Serialize(updatedList);
            Preferences.Default.Set("saved_coupons", updatedJson);

            NotifyStatsChanged();
        }
    }

    /// <summary>
    /// Shows the Active coupons list and updates tab button colors.
    /// Active tab is highlighted green, others reset to grey.
    /// </summary>
    private void ShowActive(object sender, EventArgs e)
    {
        ActiveList.IsVisible = true;
        NearExpiryList.IsVisible = false;
        ExpiredList.IsVisible = false;

        BtnActive.BackgroundColor = Color.FromArgb("#00C853");
        BtnActive.TextColor = Colors.White;
        BtnNearExpiry.BackgroundColor = Color.FromArgb("#E0E0E0");
        BtnNearExpiry.TextColor = Color.FromArgb("#555555");
        BtnExpired.BackgroundColor = Color.FromArgb("#E0E0E0");
        BtnExpired.TextColor = Color.FromArgb("#555555");
    }

    /// <summary>
    /// Shows the Near Expiry coupons list and updates tab button colors.
    /// Near Expiry tab is highlighted orange to signal urgency.
    /// </summary>
    private void ShowNearExpiry(object sender, EventArgs e)
    {
        ActiveList.IsVisible = false;
        NearExpiryList.IsVisible = true;
        ExpiredList.IsVisible = false;

        BtnActive.BackgroundColor = Color.FromArgb("#E0E0E0");
        BtnActive.TextColor = Color.FromArgb("#555555");
        BtnNearExpiry.BackgroundColor = Color.FromArgb("#FF9800");
        BtnNearExpiry.TextColor = Colors.White;
        BtnExpired.BackgroundColor = Color.FromArgb("#E0E0E0");
        BtnExpired.TextColor = Color.FromArgb("#555555");
    }

    /// <summary>
    /// Shows the Expired coupons list and updates tab button colors.
    /// Expired tab is highlighted grey to indicate inactive state.
    /// </summary>
    private void ShowExpired(object sender, EventArgs e)
    {
        ActiveList.IsVisible = false;
        NearExpiryList.IsVisible = false;
        ExpiredList.IsVisible = true;

        BtnActive.BackgroundColor = Color.FromArgb("#E0E0E0");
        BtnActive.TextColor = Color.FromArgb("#555555");
        BtnNearExpiry.BackgroundColor = Color.FromArgb("#E0E0E0");
        BtnNearExpiry.TextColor = Color.FromArgb("#555555");
        BtnExpired.BackgroundColor = Color.FromArgb("#9E9E9E");
        BtnExpired.TextColor = Colors.White;
    }
}