namespace RecycleApp.Pages;

public partial class HelpPage : ContentPage
{
    public HelpPage()
    {
        InitializeComponent();

        HelpCarousel.ItemsSource = new List<HelpStep>
    {
    new("Krok 1 z 4","Czym jest kaucja?",
        "Kaucja to niewielka opłata, którą płacisz przy zakupie napojów w butelkach lub puszkach. Otrzymujesz ją z powrotem, gdy zwracasz puste opakowania.",
        "recycle3.svg","#E8F5E9","#00C853","#009966","know.svg","W Polsce większość plastikowych butelek, szklanych butelek i puszek aluminiowych ma kaucję 0,50 PLN."),

    new("Krok 2 z 4","Znajdź automat",
        "Użyj aplikacji, aby zlokalizować najbliższy Butelkomat na interaktywnej mapie lub w widoku listy.",
        "location2.svg","#E3F2FD","#1565C0","#1565C0","knowblue.svg","Nasza aplikacja pokazuje Ci informacje w czasie rzeczywistym o lokalizacji automatów, godzinach otwarcia, akceptowanych materiałach i dostępności kuponów rabatowych."),

    new("Krok 3 z 4","Skanuj i zwracaj",
        "Przynieś puste butelki i puszki do automatu. Automat automatycznie skanuje każde opakowanie.",
        "scan2.svg","#F3E5F5","#6A1B9A","#6A1B9A","knowpurple.svg","Upewnij się, że butelki są puste, nie zgniecion, a kod kreskowy jest widoczny. Automat zaakceptuje kwalifikujące się opakowania i odrzuci uszkodzone."),

    new("Krok 4 z 4","Odbierz nagrody",
        "Po zwrocie butelek zeskanuj kod QR z paragonu automatu, aby otrzymać kupony.",
        "profit.svg","#FFF8E1","#E65100","#E65100","knoworenge.svg","Możesz zapisać kupony w aplikacji i wykorzystać je później. Niektóre automaty drukują również vouchery, których możesz użyć od razu przy kasie.")
    };

        HelpCarousel.CurrentItemChanged += (s, e) =>
        {
            if (e.CurrentItem is HelpStep step)
            {
                HeaderBackground.BackgroundColor = step.HeaderColor;
                indicator.SelectedIndicatorColor = step.HeaderColor;
            }
        };
    }
}

public class HelpStep(string stepNumber, string title, string description,
    string icon, string iconBg, string iconColor, string headerColor, string tipIcon, string tipText)
{
    public string StepNumber { get; } = stepNumber;
    public string Title { get; } = title;
    public string Description { get; } = description;
    public string Icon { get; } = icon;
    public Color IconBackgroundColor { get; } = Color.FromArgb(iconBg);
    public Color IconColor { get; } = Color.FromArgb(iconColor);
    public Color HeaderColor { get; } = Color.FromArgb(headerColor);

    public string TipIcon { get; } = tipIcon;
    public string TipText { get; } = tipText;

}