using ZXing.Net.Maui;
using ZXing.Net.Maui.Controls;
using System.Text.Json;

namespace RecycleApp.Pages;

/// <summary>
/// The primary page of the app. Uses the device camera to scan Code128 barcodes
/// from Butelkomat receipts and saves them as discount coupons.
/// </summary>
public partial class ScanPage : ContentPage
{
    /// <summary>
    /// Prevents duplicate processing when multiple barcode frames are detected in quick succession.
    /// Reset to false after saving or cancelling.
    /// </summary>
    private bool _isProcessing = false;

    /// <summary>The raw barcode string value captured from the last successful scan.</summary>
    private string _scannedCode = string.Empty;

    /// <summary>
    /// Expiry date for the coupon being confirmed.
    /// Defaults to today + 30 days, editable by the user via DatePicker.
    /// </summary>
    private DateTime _expiryDate;

    /// <summary>
    /// Initializes the page and configures the barcode reader to detect
    /// Code128 barcodes only, with auto-rotation and enhanced detection enabled.
    /// </summary>
    public ScanPage()
    {
        InitializeComponent();

        barcodeReaderView.Options = new BarcodeReaderOptions
        {
            Formats = BarcodeFormat.Code128,
            AutoRotate = true,
            Multiple = false,
            TryHarder = true
        };
    }

    /// <summary>
    /// Enables the camera and starts the laser animation when the page becomes visible.
    /// </summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();
        barcodeReaderView.IsDetecting = true;
        StartLaserAnimation();
    }

    /// <summary>
    /// Disables the camera, stops the laser animation, and resets the confirmation
    /// panel if it was open when the user switched tabs.
    /// </summary>
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        barcodeReaderView.IsDetecting = false;
        this.AbortAnimation("ScannerAnimation");

        if (ConfirmPanel.IsVisible)
        {
            ConfirmPanel.IsVisible = false;
            DimOverlay.IsVisible = false;
            ConfirmPanel.TranslationY = 0;
            StoreEntry.Text = string.Empty;
            ValueEntry.Text = string.Empty;
            _isProcessing = false;
        }
    }

    /// <summary>
    /// Animates the laser line continuously from top to bottom of the scanner frame.
    /// Runs as a named animation so it can be cleanly aborted on disappear.
    /// </summary>
    private void StartLaserAnimation()
    {
        LaserLine.TranslationY = 0;
        var animation = new Animation(v => LaserLine.TranslationY = v, 0, 250);
        animation.Commit(this, "ScannerAnimation", 16, 2000, repeat: () => true);
    }

    /// <summary>
    /// Makes the dim overlay and confirmation panel visible, then slides
    /// the panel up from the bottom of the screen with a cubic ease-out animation.
    /// </summary>
    private void ShowConfirmPanel()
    {
        DimOverlay.IsVisible = true;
        ConfirmPanel.IsVisible = true;
        ConfirmPanel.TranslationY = 500;
        ConfirmPanel.TranslateTo(0, 0, 300, Easing.CubicOut);
    }

    /// <summary>
    /// Slides the confirmation panel back down off screen, then hides
    /// both the panel and the dim overlay.
    /// </summary>
    private async Task HideConfirmPanel()
    {
        await ConfirmPanel.TranslateTo(0, 500, 250, Easing.CubicIn);
        ConfirmPanel.IsVisible = false;
        DimOverlay.IsVisible = false;
    }

    /// <summary>
    /// Fired by the ZXing camera view when a barcode is detected.
    /// Guards against duplicate triggers with _isProcessing, then pauses
    /// detection and shows the confirmation panel pre-filled with scan data.
    /// Must dispatch to the main thread as ZXing fires this on a background thread.
    /// </summary>
    /// <param name="sender">The CameraBarcodeReaderView that detected the barcode.</param>
    /// <param name="e">Contains the list of detected barcode results.</param>
    public void barcodeReaderView_BarcodesDetected(object sender, BarcodeDetectionEventArgs e)
    {
        if (_isProcessing) return;
        var firstBarcode = e.Results.FirstOrDefault();
        if (firstBarcode is null) return;

        _isProcessing = true;
        _scannedCode = firstBarcode.Value;
        _expiryDate = DateTime.Now.AddDays(30);

        MainThread.BeginInvokeOnMainThread(() =>
        {
            barcodeReaderView.IsDetecting = false;

            StoreEntry.Text = string.Empty;
            ValueEntry.Text = string.Empty;
            CodeLabel.Text = _scannedCode;
            ExpiryPicker.Date = _expiryDate;

            ShowConfirmPanel();
        });
    }

    /// <summary>
    /// Hides the confirmation panel, clears input fields, and re-enables
    /// the camera so the user can scan a different barcode.
    /// </summary>
    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await HideConfirmPanel();
        StoreEntry.Text = string.Empty;
        ValueEntry.Text = string.Empty;
        _isProcessing = false;
        barcodeReaderView.IsDetecting = true;
    }

    /// <summary>
    /// Validates inputs, saves the coupon to Preferences, updates the bottle log
    /// and totals, then navigates to CuponPage.
    /// Bottle count is derived from coupon value at a rate of 1 bottle per 0.50 PLN.
    /// Shows inline alerts if store name or value are empty.
    /// </summary>
    private async void OnSaveClicked(object sender, EventArgs e)
    {
        string store = StoreEntry.Text?.Trim();
        string val = ValueEntry.Text?.Trim();

        if (string.IsNullOrEmpty(store))
        {
            await DisplayAlert("Błąd", "Podaj nazwę sklepu.", "OK");
            return;
        }

        if (string.IsNullOrEmpty(val))
        {
            await DisplayAlert("Błąd", "Podaj wartość kuponu.", "OK");
            return;
        }

        // Read expiry date from picker, fall back to 30 days if null
        _expiryDate = ExpiryPicker.Date ?? DateTime.Now.AddDays(30);

        try
        {
            string savedJson = Preferences.Default.Get("saved_coupons", "[]");
            var couponList = JsonSerializer.Deserialize<List<Coupon>>(savedJson) ?? new List<Coupon>();

            couponList.Add(new Coupon
            {
                Code = _scannedCode,
                StoreName = store,
                Value = val,
                ExpiryDate = _expiryDate
            });

            Preferences.Default.Set("saved_coupons", JsonSerializer.Serialize(couponList));

            // Update bottle count — only calculated if value parses as a valid decimal
            if (decimal.TryParse(val, out var pln))
            {
                int newBottles = (int)(pln / 0.50m);

                string json = Preferences.Default.Get("bottle_log", "[]");
                var log = JsonSerializer.Deserialize<List<BottleEntry>>(json) ?? new List<BottleEntry>();
                log.Add(new BottleEntry { Count = newBottles, Date = DateTime.Now });

                Preferences.Default.Set("bottle_log", JsonSerializer.Serialize(log));
                Preferences.Default.Set("total_bottles", Preferences.Default.Get("total_bottles", 0) + newBottles);

                // Legacy per-month key kept for backwards compatibility
                string monthKey = $"bottles_{DateTime.Now:yyyy_MM}";
                Preferences.Default.Set(monthKey, Preferences.Default.Get(monthKey, 0) + newBottles);
            }

            await HideConfirmPanel();
            await Shell.Current.GoToAsync("///CuponPage");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Błąd", "Błąd zapisu: " + ex.Message, "OK");
        }
        finally
        {
            _isProcessing = false;
            barcodeReaderView.IsDetecting = true;
        }
    }
}

/// <summary>
/// Represents a saved discount coupon scanned from a Butelkomat receipt.
/// Shared across ScanPage, CuponPage, and DataPage via Preferences JSON.
/// </summary>
public class Coupon
{
    /// <summary>The raw Code128 barcode value from the Butelkomat receipt.</summary>
    public string Code { get; set; }

    /// <summary>User-entered name of the store where the coupon can be redeemed.</summary>
    public string StoreName { get; set; }

    /// <summary>User-entered coupon value in PLN as a string to preserve input formatting.</summary>
    public string Value { get; set; }

    /// <summary>Date after which the coupon is no longer valid.</summary>
    public DateTime ExpiryDate { get; set; }
}

/// <summary>
/// Represents a single bottle return event used to build monthly statistics.
/// Stored as a JSON array under the bottle_log Preferences key.
/// </summary>
public class BottleEntry
{
    /// <summary>Number of bottles returned in this entry.</summary>
    public int Count { get; set; }

    /// <summary>Timestamp of when the coupon was scanned and saved.</summary>
    public DateTime Date { get; set; }
}