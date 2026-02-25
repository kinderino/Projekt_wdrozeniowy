using System.Text.Json;

namespace RecycleApp.Pages;

public partial class DataPage : ContentPage
{
    public int TotalBottles { get; set; }
    public int TotalCoupons { get; set; }
    public double MonthlyAverage { get; set; }
    public int CurrentMonthBottles { get; set; }
    public int MonthlyGoal { get; set; } = 100;
    public double MonthlyProgress => MonthlyGoal > 0 ? Math.Min((double)CurrentMonthBottles / MonthlyGoal, 1.0) : 0;
    public int RemainingBottles => Math.Max(MonthlyGoal - CurrentMonthBottles, 0);
    public decimal CO2Saved => TotalBottles * 0.1m;
    public decimal WaterSaved => TotalBottles * 3m;
    public decimal PlasticSaved => TotalBottles * 0.025m;

    public int Month1Bottles { get; set; }
    public double Month1Progress { get; set; }
    public string Month1Label { get; set; }
    public int Month2Bottles { get; set; }
    public double Month2Progress { get; set; }
    public string Month2Label { get; set; }
    public int Month3Bottles { get; set; }
    public double Month3Progress { get; set; }
    public string Month3Label { get; set; }
    public int Month4Bottles { get; set; }
    public double Month4Progress { get; set; }
    public string Month4Label { get; set; }
    public int Month5Bottles { get; set; }
    public double Month5Progress { get; set; }
    public string Month5Label { get; set; }

    public DataPage()
    {
        InitializeComponent();
        this.BindingContext = this;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadData();

#if DEBUG
        DevResetButton.IsVisible = true;
#endif
    }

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

        // Monthly average
        MonthlyAverage = log
            .GroupBy(e => new { e.Date.Year, e.Date.Month })
            .Select(g => g.Sum(e => e.Count))
            .DefaultIfEmpty(0)
            .Average();

        // Current month
        CurrentMonthBottles = log
            .Where(e => e.Date.Year == DateTime.Now.Year && e.Date.Month == DateTime.Now.Month)
            .Sum(e => e.Count);

        // Last 5 months
        var culture = new System.Globalization.CultureInfo("pl-PL");
        var counts = new int[5];
        int max = 1;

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

        // Notify everything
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

#if DEBUG
    private async void OnDevResetClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("DEV", "Reset all data?", "Yes", "No");
        if (confirm)
        {
            Preferences.Default.Set("total_bottles", 0);
            Preferences.Default.Set("saved_coupons", "[]");
            Preferences.Default.Set("bottle_log", "[]");
            LoadData();
        }
    }
#endif

    private class CouponData
    {
        public string Code { get; set; }
        public string StoreName { get; set; }
        public string Value { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}