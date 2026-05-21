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

namespace MySQLNonsense
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly DatabaseService _dbService;

        public MainWindow()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            LoadReminders();
        }

        private void LoadReminders()
        {
            lstReminders.ItemsSource = _dbService.GetAllReminders();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter a title.");
                return;
            }

            var newReminder = new Reminder
            {
                Title = txtTitle.Text,
                Description = txtDescription.Text,
                ReminderDate = dpReminder.SelectedDate ?? DateTime.Now
            };

            _dbService.AddReminder(newReminder);
            
            // Clear inputs
            txtTitle.Clear();
            txtDescription.Clear();
            dpReminder.SelectedDate = null;

            LoadReminders();
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadReminders();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (lstReminders.SelectedItem is Reminder selectedReminder)
            {
                _dbService.DeleteReminder(selectedReminder.Id);
                LoadReminders();
            }
            else
            {
                MessageBox.Show("Please select a reminder to delete.");
            }
        }
    }
}