using System.Windows;

namespace _LabTracker.View
{
    public partial class MessageView : Window
    {
        /// <summary>
        /// Инициализирует окно сообщения и устанавливает текст.
        /// </summary>
        /// <param name="text">Текст сообщения для отображения.</param>
        public MessageView(string text)
        {
            InitializeComponent();
            MessageText.Text = text;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
