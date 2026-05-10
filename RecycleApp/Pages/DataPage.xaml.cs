using System.Text.Json;

namespace RecycleApp.Pages;

/// <summary>
/// Displays the user's recycling statistics, environmental impact,
/// monthly progress, and achievement badges.
/// </summary>
public partial class DataPage : ContentPage
{
    /// <summary>Total number of bottles returned across all time.</summary>
    public int TotalBottles { get; set; }

    /// <summary>Total number of coupons saved across all time.</summary>
    public int TotalCoupons { get; set; }

    /// <summary>Average number of bottles returned per month.</summary>
    public double MonthlyAverage { get; set; }

    /// <summary>Number of bottles returned in the current calendar month.</summary>
    public int CurrentMonthBottles { get; set; }

    /// <summary>Monthly bottle return goal. Defaults to 100.</summary>
    public int MonthlyGoal { get; set; } = 100;

    /// <summary>
    /// Progress toward the monthly goal as a value between 0.0 and 1.0.
    /// Capped at 1.0 when the goal is exceeded.
    /// </summary>
    public double MonthlyProgress => MonthlyGoal > 0 ? Math.Min((double)CurrentMonthBottles / MonthlyGoal, 1.0) : 0;

    /// <summary>
    /// Number of bottles still needed to reach the monthly goal.
    /// Returns 0 if the goal has already been met.
    /// </summary>
    public int RemainingBottles => Math.Max(MonthlyGoal - CurrentMonthBottles, 0);

    /// <summary>Estimated CO2 saved in kg. Calculated at 0.1 kg per bottle.</summary>
    public decimal CO2Saved => TotalBottles * 0.1m;

    /// <summary>Estimated water saved in litres. Calculated at 3 L per bottle.</summary>
    public decimal WaterSaved => TotalBottles * 3m;

    /// <summary>Estimated plastic saved in kg. Calculated at 0.025 kg per bottle.</summary>
    public decimal PlasticSaved => TotalBottles * 0.025m;

    /// <summary>Bottle count for the current month (Month1 = most recent).</summary>
    public int Month1Bottles { get; set; }
    /// <summary>Relative progress bar value for Month1 scaled to the highest month.</summary>
    public double Month1Progress { get; set; }
    /// <summary>Polish abbreviated month name for Month1 (e.g. "mar").</summary>
    public string Month1Label { get; set; }

    /// <summary>Bottle count for 1 month ago.</summary>
    public int Month2Bottles { get; set; }
    /// <summary>Relative progress bar value for Month2 scaled to the highest month.</summary>
    public double Month2Progress { get; set; }
    /// <summary>Polish abbreviated month name for Month2.</summary>
    public string Month2Label { get; set; }

    /// <summary>Bottle count for 2 months ago.</summary>
    public int Month3Bottles { get; set; }
    /// <summary>Relative progress bar value for Month3 scaled to the highest month.</summary>
    public double Month3Progress { get; set; }
    /// <summary>Polish abbreviated month name for Month3.</summary>
    public string Month3Label { get; set; }

    /// <summary>Bottle count for 3 months ago.</summary>
    public int Month4Bottles { get; set; }
    /// <summary>Relative progress bar value for Month4 scaled to the highest month.</summary>
    public double Month4Progress { get; set; }
    /// <summary>Polish abbreviated month name for Month4.</summary>
    public string Month4Label { get; set; }

    /// <summary>Bottle count for 4 months ago.</summary>
    public int Month5Bottles { get; set; }
    /// <summary>Relative progress bar value for Month5 scaled to the highest month.</summary>
    public double Month5Progress { get; set; }
    /// <summary>Polish abbreviated month name for Month5.</summary>
    public string Month5Label { get; set; }

    /// <summary>
    /// Initializes the page and sets the binding context to itself
    /// so XAML bindings resolve against this page's properties.
    /// </summary>
    public DataPage()
    {
        InitializeComponent();
        this.BindingContext = this;
    }

    /// <summary>
    /// Reloads all statistics every time the page becomes visible,
    /// ensuring data reflects any scans made on other tabs.
    /// </summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadData();
    }

    /// <summary>
    /// Loads and calculates all statistics from Preferences.
    /// Uses bottle_log as the single source of truth for all monthly calculations.
    /// Updates badge visibility and status labels based on TotalBottles thresholds.
    /// </summary>
    private void LoadData()
    {
        TotalBottles = Preferences.Default.Get("total_bottles", 0);

        // Load coupon count
        string couponJson = Preferences.Default.Get("saved_coupons", "[]");
        try
        {
            var coupons = JsonSerializer.Deserialize<List<CouponData>>(couponJson);
            TotalCoupons = coupons?.Count ?? 0;
        }
        catch { TotalCoupons = 0; }

        // Load bottle log — single source of truth for all monthly calculations
        List<BottleEntry> log = new();
        try
        {
            string bottleJson = Preferences.Default.Get("bottle_log", "[]");
            log = JsonSerializer.Deserialize<List<BottleEntry>>(bottleJson) ?? new();
        }
        catch { }

        // Monthly average — groups all entries by year/month, sums each month, then averages
        MonthlyAverage = log
            .GroupBy(e => new { e.Date.Year, e.Date.Month })
            .Select(g => g.Sum(e => e.Count))
            .DefaultIfEmpty(0)
            .Average();

        // Current month — filters entries matching the current year and month
        CurrentMonthBottles = log
            .Where(e => e.Date.Year == DateTime.Now.Year && e.Date.Month == DateTime.Now.Month)
            .Sum(e => e.Count);

        // Last 5 months — progress bars are scaled relative to the highest month (not absolute)
        var culture = new System.Globalization.CultureInfo("pl-PL");
        var counts = new int[5];
        int max = 1; // min 1 to avoid division by zero

        for (int i = 0; i < 5; i++)
        {
            var date = DateTime.Now.AddMonths(-i);
            counts[i] = log
                .Where(e => e.Date.Year == date.Year && e.Date.Month == date.Month)
                .Sum(e => e.Count);
            if (counts[i] > max) max = counts[i];
        }

        Month1Label = DateTime.Now.AddMonths(0).ToString("MMM", culture); Month1Bottles = counts[0]; Month1Progress = (double)counts[0] / max;
        Month2Label = DateTime.Now.AddMonths(-1).ToString("MMM", culture); Month2Bottles = counts[1]; Month2Progress = (double)counts[1] / max;
        Month3Label = DateTime.Now.AddMonths(-2).ToString("MMM", culture); Month3Bottles = counts[2]; Month3Progress = (double)counts[2] / max;
        Month4Label = DateTime.Now.AddMonths(-3).ToString("MMM", culture); Month4Bottles = counts[3]; Month4Progress = (double)counts[3] / max;
        Month5Label = DateTime.Now.AddMonths(-4).ToString("MMM", culture); Month5Bottles = counts[4]; Month5Progress = (double)counts[4] / max;

        // Notify all bound properties to refresh the UI
        OnPropertyChanged(nameof(TotalBottles));
        OnPropertyChanged(nameof(TotalCoupons));
        OnPropertyChanged(nameof(MonthlyAverage));
        OnPropertyChanged(nameof(CurrentMonthBottles));
        OnPropertyChanged(nameof(MonthlyProgress));
        OnPropertyChanged(nameof(RemainingBottles));
        OnPropertyChanged(nameof(CO2Saved));
        OnPropertyChanged(nameof(WaterSaved));
        OnPropertyChanged(nameof(PlasticSaved));
        OnPropertyChanged(nameof(Month1Bottles)); OnPropertyChanged(nameof(Month1Progress)); OnPropertyChanged(nameof(Month1Label));
        OnPropertyChanged(nameof(Month2Bottles)); OnPropertyChanged(nameof(Month2Progress)); OnPropertyChanged(nameof(Month2Label));
        OnPropertyChanged(nameof(Month3Bottles)); OnPropertyChanged(nameof(Month3Progress)); OnPropertyChanged(nameof(Month3Label));
        OnPropertyChanged(nameof(Month4Bottles)); OnPropertyChanged(nameof(Month4Progress)); OnPropertyChanged(nameof(Month4Label));
        OnPropertyChanged(nameof(Month5Bottles)); OnPropertyChanged(nameof(Month5Progress)); OnPropertyChanged(nameof(Month5Label));

        // Badges — unlock at 50, 100, 200, 500 bottles
        // Locked badges are shown at 40% opacity with grey background
        Badge50.Opacity = TotalBottles >= 50 ? 1.0 : 0.4;
        Badge100.Opacity = TotalBottles >= 100 ? 1.0 : 0.4;
        Badge200.Opacity = TotalBottles >= 200 ? 1.0 : 0.4;
        Badge500.Opacity = TotalBottles >= 500 ? 1.0 : 0.4;

        Badge50Status.Text = TotalBottles >= 50 ? "Odblokowane" : "Zablokowane";
        Badge100Status.Text = TotalBottles >= 100 ? "Odblokowane" : "Zablokowane";
        Badge200Status.Text = TotalBottles >= 200 ? "Odblokowane" : "Zablokowane";
        Badge500Status.Text = TotalBottles >= 500 ? "Odblokowane" : "Zablokowane";

        Badge50StatusBg.BackgroundColor = TotalBottles >= 50 ? Color.FromArgb("#00C853") : Color.FromArgb("#E0E0E0");
        Badge100StatusBg.BackgroundColor = TotalBottles >= 100 ? Color.FromArgb("#00C853") : Color.FromArgb("#E0E0E0");
        Badge200StatusBg.BackgroundColor = TotalBottles >= 200 ? Color.FromArgb("#00C853") : Color.FromArgb("#E0E0E0");
        Badge500StatusBg.BackgroundColor = TotalBottles >= 500 ? Color.FromArgb("#00C853") : Color.FromArgb("#E0E0E0");
    }

    /// <summary>
    /// Internal model used only for deserializing the saved_coupons JSON
    /// to count the total number of coupons without loading the full Coupon class.
    /// </summary>
    private class CouponData
    {
        public string Code { get; set; }
        public string StoreName { get; set; }
        public string Value { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}