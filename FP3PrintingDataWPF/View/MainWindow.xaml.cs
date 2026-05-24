using FP3PrintingDataWPF.ViewModels;
using System.Windows;

namespace FP3PrintingDataWPF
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