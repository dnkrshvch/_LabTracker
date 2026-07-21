using System.Windows;

namespace VT6Multithreading
{
    public partial class ParamWindow : Window
    {
            Integral integral;
        public ParamWindow()
        {
            InitializeComponent();
            integral= new Integral();
            grid.DataContext = integral;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }

        public Integral GetIntegral() { 
        return integral;
        }
    }
}
