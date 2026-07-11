using System.ComponentModel;
using System.Windows;
using System.Windows.Threading;

namespace VT6Multithreading
{
    public partial class MainWindow : Window
    {
        Integral integral;
        BackgroundWorker backgroundWorker;
        public MainWindow()
        {
            InitializeComponent();
            backgroundWorker = (BackgroundWorker)this.Resources["worker"];
        }

        private void BtnParams_Click(object sender, RoutedEventArgs e)
        {
            ParamWindow paramWindow = new ParamWindow();
            if (paramWindow.ShowDialog() == false) return;
            integral = paramWindow.GetIntegral();
            //MessageBox.Show(integral.ToString());
        }

        private void BtnD_Click(object sender, RoutedEventArgs e)
        {
            if (integral == null) return;
            Thread thread = new Thread(Calculate);
            thread.Start();
        }

        private void Calculate()
        {
            if (integral == null) return;
            int n = integral.N;
            double h = (integral.B - integral.A) / n;
            double S = 0.0;
            double step = n / 100.0;
            for (int i = 0; i <= n; i++)
            {
                double x = integral.A + h * i;
                S += integral.func(x) * h;
                Dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(() =>
                listBox.Items.Add(String.Format($"x = {x:0.00} S = {S:0.000000}"))));
                if (i % step == 0)
                {
                    Dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(() => Bar.Value = i / step));
                }
                Thread.Sleep(10);
            }
        }

        private void BtnW_Click(object sender, RoutedEventArgs e)
        {
            BtnD.IsEnabled = true;
            BtnW.IsEnabled = true;
            backgroundWorker.RunWorkerAsync();
        }

        private async void BtnA_Click(object sender, RoutedEventArgs e)
        {
            listBox.Items.Clear();

            if (integral == null)
                return;

            var data = integral.GetDoublesAsync();

            await foreach (var trio in data)
            {
                listBox.Items.Add($"{trio.Item1:0.00} S = {trio.Item2:0.000000}");
                Bar.Value = trio.Item3 * 100;
            }
        }
        private void BackgroundWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            if (integral == null) return;
            int n = integral.N;
            double h = (integral.B - integral.A) / n;
            double S = 0.0;
            double step = n / 100;

            for (int i = 0; i <= n; i++)
            {
                double x = integral.A + h * i;
                S += integral.func(x) * h;

                Dispatcher.BeginInvoke(
                    DispatcherPriority.Normal,
                    new Action(() =>
                        listBox.Items.Add(String.Format($"x = {x:0.00} S = {S:0.00000}")))
                );

                if (i % step == 0)
                {
                    if (backgroundWorker != null && backgroundWorker.WorkerReportsProgress)
                        backgroundWorker.ReportProgress((int)(i / step));
                }

                Thread.Sleep(10);
            }

            MessageBox.Show($"S = {S:0.00000}");
        }
        private void BackgroundWorker_RunWorkerCompleted(object sender, System.ComponentModel.RunWorkerCompletedEventArgs e)
        {
            BtnD.IsEnabled = true;
            BtnW.IsEnabled = true;
        }

        private void BackgroundWorker_ProgressChanged(object sender, System.ComponentModel.ProgressChangedEventArgs e)
        {
            Bar.Value = e.ProgressPercentage;
        }
    }
}