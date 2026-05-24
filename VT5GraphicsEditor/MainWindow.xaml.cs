using System.Windows;
using System.Windows.Input;

namespace VT5GraphicsEditor
{
    public partial class MainWindow : Window
    {
        WindowShape windowShape;
        GraphicShape shape;
        public MainWindow()
        {
            InitializeComponent();
            CreateCommand();
        }

        void CreateCommand()
        {
            CommandBinding bindingsHelp = new CommandBinding();
            bindingsHelp.Command = ApplicationCommands.Help;
            bindingsHelp.Executed += help;
            MenuHelp.CommandBindings.Add(bindingsHelp);

            CommandBinding bindingsOpen = new CommandBinding();
            bindingsOpen.Command = ApplicationCommands.Open;
            bindingsOpen.Executed += open;
            MenuOpen.CommandBindings.Add(bindingsOpen);

            CommandBinding bindingsSave = new CommandBinding();
            bindingsSave.Command = ApplicationCommands.Save;
            bindingsSave.Executed += save;
            bindingsSave.CanExecute += saveCanExecute;
            MenuSave.CommandBindings.Add(bindingsSave);

            CommandBinding bindingsExit = new CommandBinding();
            bindingsExit.Command = ApplicationCommands.Close;
            bindingsExit.Executed += exit;
            MenuExit.CommandBindings.Add(bindingsExit);
        }

        private void exit(object sender, ExecutedRoutedEventArgs e)
        {
            this.Close();
        }

        private void saveCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = shape != null;
        }

        private void save(object sender, ExecutedRoutedEventArgs e)
        {
            shape.SaveFile();
        }

        private void open(object sender, ExecutedRoutedEventArgs e)
        {
            shape = GraphicShape.LoadFile();
        }

        private void help(object sender, ExecutedRoutedEventArgs e)
        {
            MessageBox.Show("Справка по приложению");
        }

        private void ShapeClick(object sender, RoutedEventArgs e)
        {
            windowShape = new WindowShape();
            if(windowShape.ShowDialog() == false) return;
            shape = windowShape.getShape();
            //MessageBox.Show(shape.ToString());
        }

        private void canvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (shape != null)
            {
                shape.Draw(canvas, e.GetPosition(canvas));
            }
        }

        private void canvas_MouseMove(object sender, MouseEventArgs e)
        {
            cursorPosition.Text = $"X = {e.GetPosition(canvas).X}, " +
                $"Y = {e.GetPosition(canvas).Y}";
        }
    }
}