using ZXing.Net.Maui;
using ZXing.Net.Maui.Controls;
using System.Text.Json;

namespace RecycleApp.Pages;

public partial class ScanPage : ContentPage
{
    public string ScannedValue { get; set; }
    private bool _isProcessing = false;

    public ScanPage()
    {
        InitializeComponent();
        this.BindingContext = this;

        barcodeReaderView.Options = new BarcodeReaderOptions
        {
            Formats = BarcodeFormat.Code128,
            AutoRotate = true,
            Multiple = false,
            TryHarder = true
        };
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        AddDebugCoupons();
        barcodeReaderView.IsDetecting = true;
        StartLaserAnimation();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        barcodeReaderView.IsDetecting = false;
        this.AbortAnimation("ScannerAnimation");
    }

    private void StartLaserAnimation()
    {
        LaserLine.TranslationY = 0;
        var animation = new Animation(v => LaserLine.TranslationY = v, 0, 250);
        animation.Commit(this, "ScannerAnimation", 16, 2000, repeat: () => true);
    }
    private void AddDebugCoupons()
    {
        string savedJson = Preferences.Default.Get("saved_coupons", "[]");
        var couponList = JsonSerializer.Deserialize<List<Coupon>>(savedJson) ?? new List<Coupon>();

        var debugCoupons = new List<Coupon>
    {
        new Coupon
        {
            Code = "TEST123456",
            StoreName = "Biedronka",
            Value = "5.00",
            ExpiryDate = DateTime.Now.AddDays(10)
        },
        new Coupon
        {
            Code = "TEST654321",
            StoreName = "Lidl",
            Value = "10.00",
            ExpiryDate = DateTime.Now.AddDays(1)
        },
        new Coupon
        {
            Code = "TEST999999",
            StoreName = "Żabka",
            Value = "3.50",
            ExpiryDate = DateTime.Now.AddDays(-2)
        }
    };

        couponList.AddRange(debugCoupons);

        Preferences.Default.Set("saved_coupons", JsonSerializer.Serialize(couponList));
    }

    public void barcodeReaderView_BarcodesDetected(object sender, BarcodeDetectionEventArgs e)
    {
        if (_isProcessing) return;
        var firstBarcode = e.Results.FirstOrDefault();
        if (firstBarcode is null) return;

        _isProcessing = true;

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            try
            {
                barcodeReaderView.IsDetecting = false;

                string store = await DisplayPromptAsync("Sklep", "Nazwa sklepu:", "OK", "Anuluj", initialValue: "");
                if (string.IsNullOrEmpty(store)) return;

                string val = await DisplayPromptAsync("Wartość", "Wartość (PLN):", "OK", "Anuluj", initialValue: "", keyboard: Keyboard.Numeric);
                if (string.IsNullOrEmpty(val)) return;

                string date = await DisplayPromptAsync("Ważność", "Data (RRRR-MM-DD):", "OK", "Anuluj", initialValue: "");
                if (string.IsNullOrEmpty(date)) return;

                if (!DateTime.TryParse(date, out var parsedDate))
                {
                    await DisplayAlert("Błąd", "Nieprawidłowy format daty. Użyj RRRR-MM-DD.", "OK");
                    return;
                }

                // Load existing coupons
                string savedJson = Preferences.Default.Get("saved_coupons", "[]");
                var couponList = JsonSerializer.Deserialize<List<Coupon>>(savedJson) ?? new List<Coupon>();

                // Create and add the new coupon
                var newCoupon = new Coupon
                {
                    Code = firstBarcode.Value,
                    StoreName = store,
                    Value = val,
                    ExpiryDate = parsedDate
                };
                couponList.Add(newCoupon);

                // Save updated coupon list
                string updatedJson = JsonSerializer.Serialize(couponList);
                Preferences.Default.Set("saved_coupons", updatedJson);

                // Add bottles to permanent counter
                if (decimal.TryParse(val, out var pln))
                {
                    int newBottles = (int)(pln / 0.50m);

                    string json = Preferences.Default.Get("bottle_log", "[]");
                    var log = JsonSerializer.Deserialize<List<BottleEntry>>(json) ?? new List<BottleEntry>();

                    log.Add(new BottleEntry { Count = newBottles, Date = DateTime.Now });

                    Preferences.Default.Set("bottle_log", JsonSerializer.Serialize(log));
                    Preferences.Default.Set("total_bottles", Preferences.Default.Get("total_bottles", 0) + newBottles);

                    string monthKey = $"bottles_{DateTime.Now:yyyy_MM}";
                    Preferences.Default.Set(monthKey, Preferences.Default.Get(monthKey, 0) + newBottles);
                }
                await Shell.Current.GoToAsync("///CuponPage");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Błąd zapisu: " + ex.Message, "OK");
            }
            finally
            {
                _isProcessing = false;
                barcodeReaderView.IsDetecting = true;
            }
        });
    }
}

public class Coupon
{
    public string Code { get; set; }
    public string StoreName { get; set; }
    public string Value { get; set; }
    public DateTime ExpiryDate { get; set; }
}
public class BottleEntry
{
    public int Count { get; set; }
    public DateTime Date { get; set; }
}
