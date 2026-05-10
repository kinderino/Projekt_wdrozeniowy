using Org.W3c.Dom;

namespace RecycleApp.Pages;

/// <summary>
/// Onboarding help page explaining the kaucja (bottle deposit) system
/// to new users via a 4-step carousel.
/// </summary>
public partial class HelpPage : ContentPage
{
    /// <summary>
    /// Initializes the page, populates the carousel with the 4 help steps,
    /// and subscribes to CurrentItemChanged to animate the header color
    /// as the user swipes between steps.
    /// </summary>
    /// <remarks>
    /// ItemsSource is set directly in code rather than via binding to avoid
    /// a MAUI CarouselView rendering bug that causes blank slides on Android.
    /// </remarks>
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

/// <summary>
/// Represents a single step in the HelpPage carousel.
/// Each step has its own color theme applied to the icon and header.
/// </summary>
/// <param name="stepNumber">Step indicator text displayed above the title, e.g. "Krok 1 z 4".</param>
/// <param name="title">Short title of the step.</param>
/// <param name="description">Full explanatory text shown below the title.</param>
/// <param name="icon">Emoji icon displayed in the colored icon box.</param>
/// <param name="iconBg">Hex color string for the icon background box.</param>
/// <param name="iconColor">Hex color string for the icon foreground (used for tinting).</param>
/// <param name="headerColor">Hex color string applied to the page header when this step is active.</param>
public class HelpStep(string stepNumber, string title, string description,
    string icon, string iconBg, string iconColor, string headerColor, string tipIcon, string tipText)
{
    /// <summary>Step indicator text, e.g. "Krok 1 z 4".</summary>
    public string StepNumber { get; } = stepNumber;

    /// <summary>Short title of the step.</summary>
    public string Title { get; } = title;

    /// <summary>Full explanatory description shown below the title.</summary>
    public string Description { get; } = description;

    /// <summary>Icon displayed in the colored icon box.</summary>
    public string Icon { get; } = icon;

    /// <summary>Background color of the icon container box.</summary>
    public Color IconBackgroundColor { get; } = Color.FromArgb(iconBg);

    /// <summary>Foreground color used for icon tinting.</summary>
    public Color IconColor { get; } = Color.FromArgb(iconColor);

    /// <summary>
    /// Header background color applied when this step is the current carousel item.
    /// </summary>
    public Color HeaderColor { get; } = Color.FromArgb(headerColor);

    /// <summary>
    /// Icon displayed in the tip section.
    /// </summary>
    public string TipIcon { get; } = tipIcon;
    /// <summary>
    /// Text displayed in the tip section.
    /// </summary>
    public string TipText { get; } = tipText;

}