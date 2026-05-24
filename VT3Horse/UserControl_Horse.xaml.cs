using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace VT4Horse
{
    public partial class UserControl_Horse : UserControl
    {
        Horse horse;
        public UserControl_Horse(int speed)
        {
            InitializeComponent();
            horse = new Horse(speed);
            this.DataContext = horse;

            Binding bindingSpeed = new Binding("Speed");
            bindingSpeed.Converter = new SpeedToString();
            Speed.SetBinding(TextBlock.TextProperty, bindingSpeed);

            Binding bindingPosition = new Binding("Position");
            bindingPosition.Converter = new PositionToString();
            Position.SetBinding(TextBlock.TextProperty, bindingPosition);

            this.SetBinding(Canvas.LeftProperty, new Binding("X"));
        }
        public void UpdateSpeed(int speed)
        {
            horse.Speed = speed;
        }
        public int GetSpeed()
        {
            return horse.Speed;
        }
        public void UpdatePosition(int position)
        {
            horse.Position = position;
        }
        public float XHorse
        {
            get
            {
                return horse.X;
            }
            set
            {
                horse.X = value;
            }
        }
        public bool IsFinish
        {
            get
            {
                return horse.IsFinish;
            }
            set
            {
                horse.IsFinish = value;
            }
        }

        private void Image_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (Speed.Visibility == Visibility.Visible)
                Speed.Visibility = Visibility.Hidden;
            else
                Speed.Visibility = Visibility.Visible;
        }

        private void Image_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (Position.Visibility == Visibility.Visible)
                Position.Visibility = Visibility.Hidden;
            else
                Position.Visibility = Visibility.Visible;
        }
    }
}
