using System.Collections.ObjectModel;

namespace _LabTracker.Model
{
    public class DisciplineItem
    {
        public string Name { get; set; }
        public string Teacher { get; set; }
        public ObservableCollection<TaskItem> Labs { get; set; } = new();
        public ObservableCollection<TaskItem> Lectures { get; set; } = new();
        public ObservableCollection<TaskItem> Konspects { get; set; } = new();
        public ObservableCollection<TaskItem> LabTasks { get; set; } = new();
        public ObservableCollection<TaskItem> Reports { get; set; } = new();
    }
}
