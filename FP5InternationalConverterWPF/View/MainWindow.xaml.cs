using FP5InternationalConverterWPF.ViewModels;
using System.Windows;

namespace FP5InternationalConverterWPF.Views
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