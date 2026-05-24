using System.Windows;
using System.Windows.Media;


namespace VT5GraphicsEditor
{
    public partial class WindowShape : Window
    {
        GraphicShape shape;
        public WindowShape()
        {
            InitializeComponent();
            shape = new GraphicShape(Colors.White, Colors.Black, 100, 100, 2);
            grid.DataContext = shape;
        }

        private void ButtonCancel(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
        private void ButtonOK(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }
        public GraphicShape getShape()
        {
            return shape;
        }
    }
}
