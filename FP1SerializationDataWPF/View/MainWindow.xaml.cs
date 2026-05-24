using FP1SerializationDataWPF.Service;
using FP1SerializationDataWPF.ViewModels;
using System.Windows;

namespace FP1SerializationDataWPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var binaryService = new BinarySessionService();
            var jsonService = new JsonSessionService();
            var windowService = new WindowService();

            DataContext = new MainViewModel(binaryService, jsonService, windowService);
        }
    }
}