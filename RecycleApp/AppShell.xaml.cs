namespace RecycleApp
{
    /// <summary>
    /// The root Shell of the app. Defines the bottom tab bar and sets
    /// the default tab on startup.
    /// </summary>
    public partial class AppShell : Shell
    {
        /// <summary>
        /// Initializes the shell and sets ScanPage as the active tab on startup.
        /// CurrentItem is assigned directly here rather than via GoToAsync to avoid
        /// a crash caused by navigating before the shell is fully initialized.
        /// </summary>
        public AppShell()
        {
            InitializeComponent();
            CurrentItem = ScanTab;
        }
    }
}