using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace VT6Multithreading
{
    /// <summary>
    /// Interaction logic for ParamWindow.xaml
    /// </summary>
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
