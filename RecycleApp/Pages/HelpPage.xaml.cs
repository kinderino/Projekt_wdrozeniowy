namespace RecycleApp.Pages;

public partial class HelpPage : ContentPage
{
    public HelpPage()
    {
        InitializeComponent();

        HelpCarousel.ItemsSource = new List<HelpStep>
        {
            new("Krok 1 z 4", "Czym jest kaucja?",
                "Kaucja to niewielka opłata, którą płacisz przy zakupie napojów w butelkach lub puszkach. Otrzymujesz ją z powrotem, gdy zwracasz puste opakowania.",
                "♻️", "#E8F5E9", "#00C853", "#00C853"),

            new("Krok 2 z 4", "Znajdź automat",
                "Użyj aplikacji, aby zlokalizować najbliższy Butelkomat na interaktywnej mapie lub w widoku listy.",
                "📍", "#E3F2FD", "#1565C0", "#1565C0"),

            new("Krok 3 z 4", "Skanuj i zwracaj",
                "Przynieś puste butelki i puszki do automatu. Wkładaj je pojedynczo. Automat automatycznie skanuje każde opakowanie.",
                "📷", "#F3E5F5", "#6A1B9A", "#6A1B9A"),

            new("Krok 4 z 4", "Odbierz nagrody",
                "Po zwrocie butelek zeskanuj kod QR na paragonie z automatu, aby otrzymać kupony rabatowe do sklepów partnerskich.",
                "🎁", "#FFF8E1", "#E65100", "#E65100")
        };

        HelpCarousel.CurrentItemChanged += (s, e) =>
        {
            if (e.CurrentItem is HelpStep step)
                HeaderBackground.BackgroundColor = step.HeaderColor;
        };
    }
}

public class HelpStep(string stepNumber, string title, string description,
    string icon, string iconBg, string iconColor, string headerColor)
{
    public string StepNumber { get; } = stepNumber;
    public string Title { get; } = title;
    public string Description { get; } = description;
    public string Icon { get; } = icon;
    public Color IconBackgroundColor { get; } = Color.FromArgb(iconBg);
    public Color IconColor { get; } = Color.FromArgb(iconColor);
    public Color HeaderColor { get; } = Color.FromArgb(headerColor);
}