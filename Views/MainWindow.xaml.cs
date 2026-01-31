using System.Windows;
using CahierDeRecettes.ViewModels;

namespace CahierDeRecettes.Views
{
    /// <summary>
    /// Main window of the application
    /// Displays the recipe list and provides CRUD operations
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Constructor - initializes the window and sets up the ViewModel
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

            // Create and set the ViewModel as DataContext
            // This enables data binding between XAML and ViewModel
            DataContext = new MainViewModel();
        }
    }
}
