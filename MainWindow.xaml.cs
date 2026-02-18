using StudentDashboard.Pages;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace StudentDashboard
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadUpcomingEvents();
        }

        private void Flashcards_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new FlashcardsPage());
        }
        private void Checklist_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ChecklistsPage());
        }
        private void Events_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new EventsPage());
        }
        private void LoadUpcomingEvents()
        {
            int userID = Classes.CurrentUser.CurrentUserID;
          //  var upcomingEvents = Classes.DatabaseHandler.LoadEvents(userID);
           // EventsListBox.ItemsSource = upcomingEvents;
        }
        private void AddEvent_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Pages.EventsPage());
        }
    }
}