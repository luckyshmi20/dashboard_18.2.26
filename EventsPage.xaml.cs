using StudentDashboard.Classes;
using System;
using System.Collections.ObjectModel;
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

namespace StudentDashboard.Pages
{
    /// <summary>
    /// Interaction logic for EventsPage.xaml
    /// </summary>
    public partial class EventsPage : Page
    {
        private Event selectedEvent;
        private bool isEditing = false;

        public EventsPage()
        {
            InitializeComponent();
        }

        private void AddEvent_Click(object sender, RoutedEventArgs e)
        {
            if (isEditing == true) 
            { 
                selectedEvent.EventTitle = TitleBox.Text;
                selectedEvent.EventDetails = DetailsBox.Text;
                selectedEvent.EventDate = DatePicker.SelectedDate.Value;
               
                DatabaseHandler.UpdateEvent(selectedEvent);
                isEditing = false;
            }
            else
            {
                Event ev = new Event
                {
                    EventTitle = TitleBox.Text,
                    EventDetails = DetailsBox.Text,
                    EventDate = DatePicker.SelectedDate.Value,

                };

                DatabaseHandler.AddEvent(ev); 
            }

         }

        private void ViewEvent_Click(object sender, RoutedEventArgs e) 
        {
            string range = ((ComboBoxItem)RangeSelector.SelectedItem).Content.ToString();
            DateTime start;
            DateTime end;
            DateTime selected = DatePicker2.SelectedDate.Value;
            var events = new List<Event>();

            if (range == "Day")
            {
                events = Classes.DatabaseHandler.GetEvents(Classes.CurrentUser.CurrentUserID, selected);
            }

            if (range == "Week")
            {
                start = selected.AddDays(-(int)selected.DayOfWeek);
                end = start.AddDays(7);
                events = Classes.DatabaseHandler.GetEventsInRange(Classes.CurrentUser.CurrentUserID, start, end);
            }
            else
            {
                start = new DateTime(selected.Year, selected.Month, 1);
                end = start.AddMonths(1);
                events = Classes.DatabaseHandler.GetEventsInRange(Classes.CurrentUser.CurrentUserID, start, end);
            }

            EventsList.ItemsSource = events;
        }
        private void SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
           // selectedEvent = EventsList.SelectedItem as Event ?? selectedEvent;
        }

        private void EditEvent_Click(object sender, RoutedEventArgs e)
        {
            if (selectedEvent == null)
            {
                MessageBox.Show("No event selected for editing, please choose an event.");
                isEditing = false;
            }
            else
            {
                TitleBox.Text = selectedEvent.EventTitle;
                DetailsBox.Text = selectedEvent.EventDetails;
                DatePicker.SelectedDate = selectedEvent.EventDate;
                isEditing = true;
            }
        }

        private void DeleteEvent_Click(object sender, RoutedEventArgs e)
        {
            if (selectedEvent == null)
            {
                MessageBox.Show("No event selected to delete, please choose an event.");
            }
            
            MessageBoxResult result = MessageBox.Show(
                "Are you sure you want to delete this event?", 
                "Confirm Deletion", 
                MessageBoxButton.YesNo, 
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                DatabaseHandler.DeleteEvent(selectedEvent.EventID);
                selectedEvent = null;
            }
        }
    }
}
