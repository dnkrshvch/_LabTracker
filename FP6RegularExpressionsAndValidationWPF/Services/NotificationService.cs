using FP6RegularExpressionsAndValidationWPF.Views;
using System.Windows;

namespace FP6RegularExpressionsAndValidationWPF.Services
{
    public class NotificationService
    {
        public void ShowNotification(string title, string message)
        {
            var window = new NotificationWindow(title, message);

            window.WindowStartupLocation = WindowStartupLocation.Manual;

            window.Loaded += (_, __) =>
            {
                var workArea = SystemParameters.WorkArea;
                window.Left = workArea.Right - window.ActualWidth - 20;
                window.Top = workArea.Bottom - window.ActualHeight - 20;

            };

            window.Show();
            AutoClose(window);
        }

        private async void AutoClose(Window window)
        {
            await Task.Delay(3000);
            window.Close();
        }
    }
}
