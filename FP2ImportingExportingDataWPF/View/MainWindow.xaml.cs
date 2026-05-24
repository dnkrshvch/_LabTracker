using FP2ImportingExportingDataWPF.ViewModels;
using System.Windows;

namespace FP2ImportingExportingDataWPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}