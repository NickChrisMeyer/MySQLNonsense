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
            LoadTasks();
        }

        private void LoadTasks()
        {
            lstTasks.ItemsSource = _dbService.GetAllTasks();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter a title.");
                return;
            }

            var newTask = new TaskItem
            {
                Title = txtTitle.Text,
                Description = txtDescription.Text,
                ReminderDate = dpReminder.SelectedDate ?? DateTime.Now
            };

            _dbService.AddTask(newTask);
            
            // Clear inputs
            txtTitle.Clear();
            txtDescription.Clear();
            dpReminder.SelectedDate = null;

            LoadTasks();
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadTasks();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (lstTasks.SelectedItem is TaskItem selectedTask)
            {
                _dbService.DeleteTask(selectedTask.Id);
                LoadTasks();
            }
            else
            {
                MessageBox.Show("Please select a task to delete.");
            }
        }
    }
}