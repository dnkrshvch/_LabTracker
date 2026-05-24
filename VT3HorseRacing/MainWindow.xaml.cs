using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace VT4HorseRacing
{
    public partial class MainWindow : Window
    {
        Canvas[] canvases = new Canvas[3];
        VT4Horse.UserControl_Horse[] horses = new VT4Horse.UserControl_Horse[3];
        VT4Horse.UserControlFinish[] finishes = new VT4Horse.UserControlFinish[3];
        VT4Horse.UserControlPosition[] positions = new VT4Horse.UserControlPosition[3];
        Random random = new Random();
        DispatcherTimer timer, timerUpdateSpeed;
        bool flStart;
        public MainWindow()
        {
            InitializeComponent();
            this.ResizeMode = ResizeMode.NoResize;
            for (int i = 0; i < canvases.Length; i++)
            {
                canvases[i] = new Canvas();
                Grid.SetRow(canvases[i], i);
                grid.Children.Add(canvases[i]);
            }
            this.timer = new DispatcherTimer();
            timer.Tick += new EventHandler(timer_Tick);
            timer.Interval = new TimeSpan(1000);
            timerUpdateSpeed = new DispatcherTimer();
            timerUpdateSpeed.Tick += new EventHandler(timerUpdateSpeed_Tick);
            timerUpdateSpeed.Interval = new TimeSpan(0, 0, 1);
        }

        private void timerUpdateSpeed_Tick(object? sender, EventArgs e)
        {
            for (int i = 0; i < horses.Length; i++)
            {
                if (!horses[i].IsFinish)
                    horses[i].UpdateSpeed(random.Next(30, 80));
            }
        }

        private void timer_Tick(object? sender, EventArgs e)
        {
            for (int i = 0; i < horses.Length; i++)
            {
                if (horses[i].IsFinish)
                    continue;
                int k = 0; // позиция
                for (int j = 0; j < horses.Length; j++)
                {
                    if (horses[j].IsFinish || horses[i].XHorse <= horses[j].XHorse) k++;
                }
                if (horses[i].XHorse < 1100) // ещё не финиш
                {
                    horses[i].UpdatePosition(k);           // обновить надпись "position X"
                    horses[i].XHorse += horses[i].GetSpeed() / 2000f; // сдвинуть лошадь вправо
                }
                else // достигла финиша
                {
                    horses[i].UpdatePosition(k);
                    positions[i].SetPosition(k);  // показать большую цифру места на дорожке
                    horses[i].IsFinish = true;    // больше не двигать эту лошадь
                }
            }
        }

        private void ButtonStart(object sender, RoutedEventArgs e)
        {
            if (flStart == false)
            {
                flStart = true;
                Start();
            }
            if (timer.IsEnabled)
            {
                ((Button)sender).Content = "Start";
                timer.IsEnabled = false;
                timerUpdateSpeed.IsEnabled = false;
            }
            else
            {
                ((Button)sender).Content = "Pause";
                timer.IsEnabled = true;
                timerUpdateSpeed.IsEnabled = true;
            }
        }
        private void Start()
        {
            for (int i = 0; i < canvases.Length; i++)
            {
                canvases[i].Children.Clear();

                finishes[i] = new VT4Horse.UserControlFinish();
                canvases[i].Children.Add(finishes[i]);
                Canvas.SetRight(finishes[i], 0); // картинка финиша прибита к правому краю

                horses[i] = new VT4Horse.UserControl_Horse(random.Next(20, 50)); // случайная начальная скорость
                canvases[i].Children.Add(horses[i]);

                positions[i] = new VT4Horse.UserControlPosition();
                canvases[i].Children.Add(positions[i]);
                Canvas.SetLeft(positions[i], 50); // большая цифра места — у левого края дорожки
            }
            timer.Start();
            timerUpdateSpeed.Start();
        }

        private void ButtonReset(object sender, RoutedEventArgs e)
        {
            Start();
        }
    }
}