using System;

namespace MySQLNonsense
{
    public class Reminder
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime ReminderDate { get; set; } = DateTime.Now;

        public override string ToString()
        {
            return $"{Title} - {ReminderDate:yyyy-MM-dd}";
        }
    }
}
